using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using DroidsCode.Exploracao;

internal static class Program
{
    private static int quantidade;
    private static readonly AchadoDeExploracao Achado = CatalogoDeAchados.Todos[0];

    private static void Main()
    {
        Testar("concessão explícita única e replay sem novo save", () =>
        {
            var estado = new EstadoFalso();
            var servico = new RecompensaDeExploracao();
            Igual(ResultadoDaColeta.Coletado, servico.Recolher(Achado, estado));
            Igual(4, estado.Itens[Achado.IdItem]);
            Igual(true, estado.Flags[Achado.FlagDeColeta]);
            Igual(ResultadoDaColeta.JaColetado, servico.Recolher(Achado, estado));
            Igual(4, estado.Itens[Achado.IdItem]); Igual(1, estado.Gravacoes);
            Igual(23, estado.Gold); Igual(false, estado.Flags["ato1_puzzle_energia"]);
            Igual(true, estado.Flags["quest_q_nilce_quarto_ativa"]);
        });
        Testar("reentrada após persistência em arquivo isolado não duplica prêmio", () =>
        {
            var estado = new EstadoFalso { Arquivo = Path.Combine(AppContext.BaseDirectory, "save-fixture.json") };
            try
            {
                Igual(ResultadoDaColeta.Coletado, new RecompensaDeExploracao().Recolher(Achado, estado));
                var dto = JsonSerializer.Deserialize<Dto>(File.ReadAllText(estado.Arquivo));
                var novaSessao = new EstadoFalso { Flags = dto.Flags, Itens = dto.Itens, Gold = dto.Gold };
                Igual(ResultadoDaColeta.JaColetado, new RecompensaDeExploracao().Recolher(Achado, novaSessao));
                Igual(4, novaSessao.Itens[Achado.IdItem]); Igual(0, novaSessao.Gravacoes);
            }
            finally { if (File.Exists(estado.Arquivo)) File.Delete(estado.Arquivo); }
        });
        Testar("erro ao gravar restaura ausência de flag, inventário inteiro e gold", () =>
        {
            var estado = new EstadoFalso { Falhar = true };
            string antes = estado.Canonico();
            Igual(ResultadoDaColeta.FalhaAoSalvar, new RecompensaDeExploracao().Recolher(Achado, estado));
            Igual(antes, estado.Canonico());
            estado.Falhar = false;
            Igual(ResultadoDaColeta.Coletado, new RecompensaDeExploracao().Recolher(Achado, estado));
        });
        Testar("erro preserva flag de coleta previamente falsa, sem convertê-la em ausência", () =>
        {
            var estado = new EstadoFalso { Falhar = true };
            estado.Flags[Achado.FlagDeColeta] = false;
            string antes = estado.Canonico();
            Igual(ResultadoDaColeta.FalhaAoSalvar, new RecompensaDeExploracao().Recolher(Achado, estado));
            Igual(antes, estado.Canonico());
        });
        Testar("ID estranho, quantidade inválida e item de quest recusados sem mutação", () =>
        {
            var estado = new EstadoFalso(); string antes = estado.Canonico();
            foreach (var item in new[] { Criar("ato1_casa_resolvida", "pocao_pequena", 1),
                Criar("expl_a", "fio_de_cobre", 1), Criar("expl_a", "desconhecido", 1),
                Criar("expl_a", "pocao_pequena", 0), Criar("expl_a", "pocao_pequena", -1),
                Criar("expl_A", "pocao_pequena", 1) })
                Igual(ResultadoDaColeta.Invalido, new RecompensaDeExploracao().Recolher(item, estado));
            Igual(antes, estado.Canonico()); Igual(0, estado.Gravacoes);
        });
        Testar("overflow de estoque aborta antes da concessão ou gravação", () =>
        {
            var estado = new EstadoFalso(); estado.Itens[Achado.IdItem] = int.MaxValue;
            string antes = estado.Canonico();
            Igual(ResultadoDaColeta.Invalido, new RecompensaDeExploracao().Recolher(Achado, estado));
            Igual(antes, estado.Canonico()); Igual(0, estado.Gravacoes);
        });
        Testar("reentrância durante gravação bloqueada, concessão continua única", () =>
        {
            var estado = new EstadoFalso(); var servico = new RecompensaDeExploracao();
            estado.AoSalvar = () => Igual(ResultadoDaColeta.Ocupado, servico.Recolher(Achado, estado));
            Igual(ResultadoDaColeta.Coletado, servico.Recolher(Achado, estado));
            Igual(4, estado.Itens[Achado.IdItem]); Igual(1, estado.Gravacoes);
        });
        Testar("catálogo executável contém quatro âncoras permanentes com caminhos inequívocos", () =>
        {
            Igual(4, CatalogoDeAchados.Todos.Count);
            Igual("Interior_E08_Superior", Achado.Cena);
            Igual("QuartoTresReservado", Achado.CaminhoDaAncora);
            Igual("exp_coletado_expl_estalagem_quarto_tres", Achado.FlagDeColeta);
            Igual("pocao_pequena", Achado.IdItem); Igual(1, Achado.Quantidade);
            Igual(false, Achado.ExaminarPelaBorda);
            var ids = new HashSet<string>();
            foreach (var ponto in CatalogoDeAchados.Todos)
            {
                Igual(true, ids.Add(ponto.Id));
                Igual("pocao_pequena", ponto.IdItem); Igual(1, ponto.Quantidade);
                if (ponto.ExaminarPelaBorda)
                    Igual(true, ponto.CaminhoDaAncora.StartsWith(ponto.Cena.Substring("Interior_".Length) + "/Colisoes/Obstaculo_"));
            }
        });
        Testar("borda sólida alcançável sem exigir andar até o centro do móvel", () =>
        {
            // Exemplo geométrico da estante: largura4.7, centro0. O corpo está
            // próximo da extremidade2.35; distância ao centro é irrelevante.
            double raio = .1;
            double centroJogador = 2.5;
            double superficie = 2.35;
            Igual(true, AlcanceDeExploracao.AlcancaSuperficie(Math.Pow(centroJogador - superficie, 2), raio));
            Igual(false, AlcanceDeExploracao.AlcancaSuperficie(centroJogador * centroJogador, raio));
            Igual(true, AlcanceDeExploracao.AlcancaSuperficie(0, raio));
        });
        Testar("limite da borda acompanha corpo e recusa distância excessiva/inválida", () =>
        {
            Igual(true, AlcanceDeExploracao.AlcancaSuperficie(.25, .25));
            Igual(false, AlcanceDeExploracao.AlcancaSuperficie(.250001, .25));
            Igual(true, AlcanceDeExploracao.AlcancaSuperficie(1, .5));
            Igual(false, AlcanceDeExploracao.AlcancaSuperficie(1, .25));
            Igual(false, AlcanceDeExploracao.AlcancaSuperficie(-1, .25));
            Igual(false, AlcanceDeExploracao.AlcancaSuperficie(double.NaN, .25));
            Igual(false, AlcanceDeExploracao.AlcancaSuperficie(0, 0));
            Igual(false, AlcanceDeExploracao.AlcancaSuperficie(0, double.PositiveInfinity));
        });
        Testar("quatro descobertas persistem separadamente sem repetir prêmios", () =>
        {
            var estado = new EstadoFalso(); var servico = new RecompensaDeExploracao();
            foreach (var ponto in CatalogoDeAchados.Todos)
                Igual(ResultadoDaColeta.Coletado, servico.Recolher(ponto, estado));
            Igual(7, estado.Itens[Achado.IdItem]); Igual(4, estado.Gravacoes);
            foreach (var ponto in CatalogoDeAchados.Todos)
                Igual(ResultadoDaColeta.JaColetado, servico.Recolher(ponto, estado));
            Igual(7, estado.Itens[Achado.IdItem]); Igual(4, estado.Gravacoes);
        });
        Console.WriteLine("PASS: " + quantidade + " testes; sem Unity, input real ou save do usuário.");
    }

    private static AchadoDeExploracao Criar(string id, string item, int qtd) =>
        new AchadoDeExploracao(id, "Teste", "City", "Alvo", "", "Texto", item, qtd);
    private static void Testar(string nome, Action acao)
    { acao(); quantidade++; Console.WriteLine("PASS: " + nome); }
    private static void Igual<T>(T esperado, T atual)
    { if (!EqualityComparer<T>.Default.Equals(esperado, atual)) throw new Exception("Esperado " + esperado + "; atual " + atual); }

    private sealed class EstadoFalso : IEstadoDaExploracao
    {
        public Dictionary<string, bool> Flags = new Dictionary<string, bool>
        { ["ato1_puzzle_energia"] = false, ["quest_q_nilce_quarto_ativa"] = true };
        public Dictionary<string, int> Itens = new Dictionary<string, int>
        { ["pocao_pequena"] = 3, ["fio_de_cobre"] = 2 };
        public int Gold = 23, Gravacoes;
        public bool Falhar;
        public Action AoSalvar;
        public string Arquivo;
        public bool ItemPermitido(string id) => id == "pocao_pequena";
        public EstadoAnteriorDaExploracao Capturar() => new EstadoAnteriorDaExploracao(Flags, Itens, Gold);
        public void Aplicar(AchadoDeExploracao achado)
        {
            int atual; Itens.TryGetValue(achado.IdItem, out atual);
            Itens[achado.IdItem] = atual + achado.Quantidade; Flags[achado.FlagDeColeta] = true;
        }
        public void Restaurar(EstadoAnteriorDaExploracao antes)
        { Flags = new Dictionary<string, bool>(antes.Flags); Itens = new Dictionary<string, int>(antes.Inventario); Gold = antes.Gold; }
        public void Salvar()
        {
            AoSalvar?.Invoke();
            if (Falhar) { Gold = 999; throw new IOException("Falha simulada, antes de gravar."); }
            if (Arquivo != null) File.WriteAllText(Arquivo, Canonico());
            Gravacoes++;
        }
        public string Canonico() => JsonSerializer.Serialize(new Dto { Flags = Flags, Itens = Itens, Gold = Gold });
    }
    public sealed class Dto
    {
        public Dictionary<string, bool> Flags { get; set; }
        public Dictionary<string, int> Itens { get; set; }
        public int Gold { get; set; }
    }
}
