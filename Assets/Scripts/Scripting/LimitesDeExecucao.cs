using System;

namespace DroidsCode.Scripting
{
    public enum EstadoExecucao { Executando, Concluida, Falhou, Cancelada, LimiteExcedido }

    // Orçamentos iniciais; não são uma medição de performance nem instruções úteis exatas.
    public sealed class LimitesDeExecucao
    {
        public int MaximoDeCaracteres { get; set; } = 16384;
        public int InstrucoesPorRetomada { get; set; } = 1000;
        public int MaximoDeRetomadas { get; set; } = 200;
        public int MaximoDeLinhasDeSaida { get; set; } = 100;
        public int MaximoDeCaracteresPorLinha { get; set; } = 512;
        public int MaximoDeCaracteresPorString { get; set; } = 65536;
        public int MaximoDeBytesDeTextoPorSessao { get; set; } = 4 * 1024 * 1024;
        public int MaximoDeTabelasPorSessao { get; set; } = 1024;
        public int MaximoDeEntradasPorSessao { get; set; } = 16384;

        internal LimitesDeExecucao CopiarValidado()
        {
            if (MaximoDeCaracteres <= 0 || InstrucoesPorRetomada <= 0 || MaximoDeRetomadas <= 0 ||
                MaximoDeLinhasDeSaida <= 0 || MaximoDeCaracteresPorLinha <= 0 ||
                MaximoDeCaracteresPorString <= 0 || MaximoDeBytesDeTextoPorSessao <= 0 ||
                MaximoDeTabelasPorSessao <= 0 || MaximoDeEntradasPorSessao <= 0)
                throw new ArgumentOutOfRangeException(nameof(LimitesDeExecucao), "Todos os limites devem ser positivos.");
            return (LimitesDeExecucao)MemberwiseClone();
        }
    }
}
