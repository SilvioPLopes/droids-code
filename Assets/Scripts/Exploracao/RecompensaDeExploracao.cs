using System;
using System.Collections.Generic;

namespace DroidsCode.Exploracao
{
    public sealed class EstadoAnteriorDaExploracao
    {
        public readonly Dictionary<string, bool> Flags;
        public readonly Dictionary<string, int> Inventario;
        public readonly int Gold;

        public EstadoAnteriorDaExploracao(IEnumerable<KeyValuePair<string, bool>> flags,
            IEnumerable<KeyValuePair<string, int>> inventario, int gold)
        {
            Flags = new Dictionary<string, bool>(StringComparer.Ordinal);
            Inventario = new Dictionary<string, int>(StringComparer.Ordinal);
            foreach (var par in flags) Flags.Add(par.Key, par.Value);
            foreach (var par in inventario) Inventario.Add(par.Key, par.Value);
            Gold = gold;
        }
    }

    public interface IEstadoDaExploracao
    {
        bool ItemPermitido(string idItem);
        EstadoAnteriorDaExploracao Capturar();
        void Aplicar(AchadoDeExploracao achado);
        void Restaurar(EstadoAnteriorDaExploracao anterior);
        void Salvar();
    }

    public enum ResultadoDaColeta { Coletado, JaColetado, Invalido, Ocupado, FalhaAoSalvar }

    /// <summary>Transação síncrona; só confirma o prêmio depois da gravação.</summary>
    public sealed class RecompensaDeExploracao
    {
        private bool emAndamento;

        public ResultadoDaColeta Recolher(AchadoDeExploracao achado, IEstadoDaExploracao estado)
        {
            if (emAndamento) return ResultadoDaColeta.Ocupado;
            if (estado == null || achado == null || !IdValido(achado.Id) ||
                string.IsNullOrWhiteSpace(achado.IdItem) || achado.Quantidade <= 0)
                return ResultadoDaColeta.Invalido;

            emAndamento = true;
            try
            {
                var anterior = estado.Capturar();
                bool coletado;
                if (anterior.Flags.TryGetValue(achado.FlagDeColeta, out coletado) && coletado)
                    return ResultadoDaColeta.JaColetado;
                int quantidadeAtual;
                anterior.Inventario.TryGetValue(achado.IdItem, out quantidadeAtual);
                if (!estado.ItemPermitido(achado.IdItem) || quantidadeAtual < 0 ||
                    quantidadeAtual > int.MaxValue - achado.Quantidade)
                    return ResultadoDaColeta.Invalido;
                try
                {
                    estado.Aplicar(achado);
                    estado.Salvar();
                    return ResultadoDaColeta.Coletado;
                }
                catch (Exception)
                {
                    // Snapshot inclui ausência da flag, saldo e todos os outros itens.
                    estado.Restaurar(anterior);
                    return ResultadoDaColeta.FalhaAoSalvar;
                }
            }
            finally { emAndamento = false; }
        }

        private static bool IdValido(string id)
        {
            if (string.IsNullOrEmpty(id) || !id.StartsWith("expl_", StringComparison.Ordinal) || id.Length <= 5)
                return false;
            foreach (char c in id)
                if ((c < 'a' || c > 'z') && (c < '0' || c > '9') && c != '_') return false;
            return true;
        }
    }
}
