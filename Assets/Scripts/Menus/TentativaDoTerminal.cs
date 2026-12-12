public sealed class TentativaDoTerminal
{
    public int Numero { get; internal set; }
    public string Contexto { get; internal set; }
    public string Codigo { get; internal set; }
    public string Estado { get; internal set; }
    public string Saida { get; internal set; }
    public string Variaveis { get; internal set; }
    public string Diagnostico { get; internal set; } = "";
    public bool ExibirSaida { get; internal set; }
}
