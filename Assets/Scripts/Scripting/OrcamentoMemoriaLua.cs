using MoonSharp.Interpreter;

namespace DroidsCode.Scripting
{
    /// <summary>Recursos cumulativos da VM; não representa o heap total do Unity.</summary>
    internal sealed class OrcamentoMemoriaLua
    {
        internal const string Mensagem = "Execução interrompida: limite de memória do terminal atingido. " +
            "Reduza o tamanho dos textos ou das tabelas. As variáveis desta sessão foram reiniciadas. Você pode editar e executar novamente.";

        private LimitesDeExecucao limites;
        private long bytesDeTexto;
        private int tabelas, entradas;
        internal bool Excedido { get; private set; }

        internal void DefinirLimites(LimitesDeExecucao novos)
        {
            limites = novos;
            Conferir(bytesDeTexto > limites.MaximoDeBytesDeTextoPorSessao ||
                tabelas > limites.MaximoDeTabelasPorSessao || entradas > limites.MaximoDeEntradasPorSessao);
        }

        internal void RegistrarTexto(long caracteres)
        {
            // Comparar em long antes de somar/multiplicar evita overflow.
            Conferir(caracteres < 0 || caracteres > limites.MaximoDeCaracteresPorString ||
                caracteres > (limites.MaximoDeBytesDeTextoPorSessao - bytesDeTexto) / 2);
            bytesDeTexto += caracteres * 2;
        }

        internal void RegistrarTabela()
        {
            Conferir(tabelas >= limites.MaximoDeTabelasPorSessao);
            tabelas++;
        }

        internal void RegistrarEntrada()
        {
            Conferir(entradas >= limites.MaximoDeEntradasPorSessao);
            entradas++;
        }

        private void Conferir(bool excedeu)
        {
            if (!excedeu) return;
            Excedido = true;
            throw new ScriptRuntimeException(Mensagem);
        }
    }
}
