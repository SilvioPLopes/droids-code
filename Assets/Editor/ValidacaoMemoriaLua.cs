using System;
using DroidsCode.DroidCore;
using DroidsCode.Scripting;

/// <summary>Regressões finitas e isoladas; não usa singleton, cenas ou saves.</summary>
public static class ValidacaoMemoriaLua
{
    private static int verificacoes;

    public static string ExecutarPontos()
    {
        verificacoes = 0;
        var droid = new Droid("API pública", 30);
        droid.Pontos.DefinirPontos(20);
        var runner = new DroidScriptRunner(new TerminalDroidApi(droid));
        foreach (var chamada in new[] { "droid.testeAdicionarPontos(1)", "droid.TesteAdicionarPontos(1)", "droid['testeAdicionarPontos'](1)" })
        {
            Exigir(!runner.ExecutarCodigo(chamada).Sucesso, "Comando de pontos exposto: " + chamada);
            Exigir(droid.Pontos.PontosDisponiveis == 20, "Comando recusado alterou os pontos.");
        }
        Exigir(runner.ExecutarCodigo("antes=droid.obterPontosDisponiveis(); droid.subirAtributo('For',1); depois=droid.obterPontosDisponiveis()").Sucesso,
            "Comandos legítimos indisponíveis.");
        Exigir(runner.ObterVariavelNumerica("antes") == 20 && runner.ObterVariavelNumerica("depois") < 20,
            "Progressão legítima não consumiu pontos.");
        return "PASS API pública: " + verificacoes + " verificações, sem saves.";
    }

    public static string ExecutarMemoria()
    {
        verificacoes = 0;
        var limites = Limites("MaximoDeCaracteresPorString", 16);
        var runner = Novo();
        Rodar(runner, "s='12345678'; s=s..s; tamanho=#s", limites, true);
        Exigir(runner.ObterVariavelNumerica("tamanho") == 16, "String no teto foi alterada.");
        Rodar(runner, "local s='x'; for i=1,5 do s=s..s end", limites, false);
        Exigir(runner.ObterVariavelNumerica("tamanho") == null, "Limite deixou VM parcial acessível.");
        Exigir(runner.ExecutarCodigo("recuperado=42").Sucesso && runner.ObterVariavelNumerica("recuperado") == 42,
            "Próxima tentativa não recuperou o executor.");
        Rodar(Novo(), "s='12345678901234567'", limites, false);
        Rodar(Novo(), "s='ab'..'cd'..'ef'; tamanho=#s", limites, true);
        Rodar(Novo(), "tamanho=#('Olá'..' 🌊')", limites, true);
        Rodar(Novo(), "s=[=[texto com .. e while]=]", Limites("MaximoDeCaracteresPorString", 30), true);
        Rodar(Novo(), "s='ab'; s=s..s", Limites("MaximoDeBytesDeTextoPorSessao", 12), true);
        Rodar(Novo(), "s='ab'; s=s..s", Limites("MaximoDeBytesDeTextoPorSessao", 11), false);
        var persistente = Novo();
        var cumulativo = Limites("MaximoDeBytesDeTextoPorSessao", 12);
        Rodar(persistente, "s='ab'", cumulativo, true);
        Rodar(persistente, "s=s..s", cumulativo, true);
        Rodar(persistente, "s=s..s", cumulativo, false);
        Rodar(Novo(), "t={}; t[1]={}", Limites("MaximoDeTabelasPorSessao", 2), true);
        Rodar(Novo(), "t={}; t[1]={}; t[2]={}", Limites("MaximoDeTabelasPorSessao", 2), false);
        Rodar(Novo(), "t={}; for i=1,4 do t[i]=i end", Limites("MaximoDeEntradasPorSessao", 5), true);
        Rodar(Novo(), "t={}; for i=1,4 do t[i]=i end", Limites("MaximoDeEntradasPorSessao", 4), false);
        Rodar(Novo(), "t={}; for i=1,50 do t[1]=i end", Limites("MaximoDeEntradasPorSessao", 2), true);
        Rodar(Novo(), "t={}; for i=1,10 do t[i]=i; t[i]=nil end", Limites("MaximoDeEntradasPorSessao", 4), false);
        Rodar(Novo(), "t={1,2,3,4}", Limites("MaximoDeEntradasPorSessao", 4), false);
        var puzzle = Novo();
        Exigir(puzzle.IniciarExecucaoDePuzzle("nivel_agua=0; while nivel_agua<100 do nivel_agua=nivel_agua+10 end; local s='x'; for i=1,5 do s=s..s end", limites), "Puzzle não iniciou.");
        for (int i=0; i<250 && puzzle.EstadoAtual==EstadoExecucao.Executando; i++) puzzle.AvancarExecucao();
        Exigir(puzzle.EstadoAtual==EstadoExecucao.LimiteExcedido && !puzzle.CumpriuEtapas(CatalogoDePuzzles.IdAguaDaCasa),
            "Limite de memória aprovou puzzle com resultado parcial.");
        Exigir(Novo().ExecutarCodigo("print('Olá'); nivel_agua=0; while nivel_agua<100 do nivel_agua=nivel_agua+10 end").Sucesso,
            "Lua normal foi bloqueado.");
        var invalido = Limites("MaximoDeCaracteresPorString", 0);
        try { Novo().IniciarExecucao("a=1", invalido); throw new Exception("Quota zero aceita."); }
        catch (ArgumentOutOfRangeException) { verificacoes++; }
        return "PASS memória Lua: " + verificacoes + " verificações finitas, sem saves.";
    }

    private static DroidScriptRunner Novo() => new DroidScriptRunner(new TerminalDroidApi(new Droid("Memória", 30)));

    public static string ExecutarRetornosApi()
    {
        verificacoes = 0;
        var droid = new Droid("Retornos", 30);
        droid.Pontos.DefinirPontos(1000);
        var api = new TerminalDroidApi(droid);
        Exigir(api.AprenderTecnica("12345678", 1) && api.AprenderTecnica("abcdefgh", 1), "Preparação de técnicas falhou.");
        int tamanho = api.ListarTecnicas().Length;
        var runner = new DroidScriptRunner(api);
        Rodar(runner, "nomes=droid.listarTecnicas(); tamanho=#nomes", Limites("MaximoDeCaracteresPorString", tamanho), true);
        Exigir(runner.ObterVariavelNumerica("tamanho") == tamanho, "Retorno normal foi alterado.");
        Rodar(runner, "nomes=droid.listarTecnicas()", Limites("MaximoDeCaracteresPorString", tamanho-1), false);
        Rodar(runner, "t={}; for i=1,3 do t[i]=droid.listarTecnicas() end", Limites("MaximoDeBytesDeTextoPorSessao", tamanho*4), false);
        var outro = new TerminalDroidApi(new Droid("Peças", 30));
        int tamanhoPecas = outro.ListarPecas().Length;
        Rodar(new DroidScriptRunner(outro), "pecas=droid.listarPecas()", Limites("MaximoDeBytesDeTextoPorSessao", tamanhoPecas*2-1), false);
        return "PASS retornos API: " + verificacoes + " verificações finitas, sem saves.";
    }

    private static LimitesDeExecucao Limites(string propriedade, int valor)
    {
        var limites = new LimitesDeExecucao();
        var p = typeof(LimitesDeExecucao).GetProperty(propriedade);
        Exigir(p != null, "RED: falta quota " + propriedade);
        p.SetValue(limites, valor);
        return limites;
    }

    private static void Rodar(DroidScriptRunner runner, string codigo, LimitesDeExecucao limites, bool sucesso)
    {
        Exigir(runner.IniciarExecucao(codigo, limites), "Execução recusada.");
        for (int i = 0; i < 250 && runner.EstadoAtual == EstadoExecucao.Executando; i++) runner.AvancarExecucao();
        Exigir(runner.EstadoAtual != EstadoExecucao.Executando, "Teste finito não terminou.");
        Exigir(runner.UltimoResultado.Sucesso == sucesso, "Resultado inesperado: " + codigo + " / " + runner.UltimoResultado.MensagemErro);
        if (!sucesso)
        {
            Exigir(runner.EstadoAtual == EstadoExecucao.LimiteExcedido, "Quota não classificada como limite.");
            Exigir(runner.UltimoResultado.MensagemErro.Contains("memória"), "Feedback de memória ausente.");
        }
    }

    private static void Exigir(bool condicao, string mensagem)
    {
        verificacoes++;
        if (!condicao) throw new InvalidOperationException(mensagem);
    }
}
