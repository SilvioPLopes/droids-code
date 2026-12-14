namespace DroidsCode.Exploracao
{
    /// <summary>Descoberta opcional; sua flag nunca pertence a história ou a quests.</summary>
    public sealed class AchadoDeExploracao
    {
        public string Id { get; }
        public string Titulo { get; }
        public string Cena { get; }
        public string CaminhoDaAncora { get; }
        public string Falante { get; }
        public string Relato { get; }
        public string IdItem { get; }
        public int Quantidade { get; }
        public bool ExaminarPelaBorda { get; }
        public string FlagDeColeta => "exp_coletado_" + Id;

        public AchadoDeExploracao(string id, string titulo, string cena, string caminhoDaAncora,
            string falante, string relato, string idItem, int quantidade, bool examinarPelaBorda = false)
        {
            Id = id; Titulo = titulo; Cena = cena; CaminhoDaAncora = caminhoDaAncora;
            Falante = falante; Relato = relato; IdItem = idItem; Quantidade = quantidade;
            ExaminarPelaBorda = examinarPelaBorda;
        }
    }

    public static class AlcanceDeExploracao
    {
        /// <summary>Um raio corporal de folga além do próprio corpo, sem raio mundial fixo.</summary>
        public static bool AlcancaSuperficie(double distanciaQuadrada, double raioCorporal)
        {
            if (double.IsNaN(distanciaQuadrada) || double.IsInfinity(distanciaQuadrada) ||
                double.IsNaN(raioCorporal) || double.IsInfinity(raioCorporal) ||
                distanciaQuadrada < 0 || raioCorporal <= 0) return false;
            double alcance = raioCorporal + raioCorporal;
            return distanciaQuadrada <= alcance * alcance;
        }
    }
}
