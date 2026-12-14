using DroidsCode.DroidCore;
using UnityEngine;

namespace DroidsCode.Exploracao
{
    public sealed class EstadoDeExploracaoUnity : IEstadoDaExploracao
    {
        private readonly GerenciadorDeEstado estado;
        private readonly SalvamentoJson salvamento;
        private readonly string cena;
        private readonly Vector3 posicao;

        public EstadoDeExploracaoUnity(GerenciadorDeEstado estado, string cena, Vector3 posicao,
            SalvamentoJson salvamento = null)
        {
            this.estado = estado; this.cena = cena; this.posicao = posicao;
            this.salvamento = salvamento ?? new SalvamentoJson();
        }

        public bool ItemPermitido(string idItem)
        {
            var item = CatalogoDeItens.Obter(idItem);
            return item != null && item.VendavelNaLoja &&
                (item.Tipo == TipoDeItem.Cura || item.Tipo == TipoDeItem.Buff || item.Tipo == TipoDeItem.Debuff);
        }

        public EstadoAnteriorDaExploracao Capturar() =>
            new EstadoAnteriorDaExploracao(estado.TodasAsFlags, estado.Inventario, estado.Gold);

        public void Aplicar(AchadoDeExploracao achado)
        {
            estado.AdicionarItem(achado.IdItem, achado.Quantidade);
            estado.DefinirFlag(achado.FlagDeColeta, true);
        }

        public void Restaurar(EstadoAnteriorDaExploracao anterior)
        {
            estado.CarregarFlags(anterior.Flags);
            estado.CarregarInventario(anterior.Inventario);
            estado.CarregarGold(anterior.Gold);
        }

        public void Salvar() => salvamento.SalvarCheckpoint(estado, cena, posicao);
    }
}
