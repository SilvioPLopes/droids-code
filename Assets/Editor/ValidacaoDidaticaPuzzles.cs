using System;
using System.Globalization;
using System.Text;
using DroidsCode.DroidCore;
using DroidsCode.Scripting;

// Teste finito do catálogo com o executor real, sem carregar cenas nem escrever saves.
public static class ValidacaoDidaticaPuzzles
{
    public static void Executar()
    {
        var runner = new DroidScriptRunner(new TerminalDroidApi(new Droid("Validação", 30)));
        foreach (var puzzle in CatalogoDePuzzles.Todos.Values)
        {
            ExecutarPrograma(runner, puzzle.Solucao);
            Exigir(runner.CumpriuEtapas(puzzle.Id), puzzle.Titulo);
            var constantes = new StringBuilder("-- while if then\nlocal legenda=[=[while do end]=]; ");
            foreach (var condicao in puzzle.Verificacoes)
            {
                var resultado = runner.ObterVariavelNumerica(condicao.Variavel);
                Exigir(resultado.HasValue && condicao.Satisfeita(resultado.Value), condicao.Descrever());
                constantes.Append(condicao.Variavel).Append('=')
                    .Append(resultado.Value.ToString(CultureInfo.InvariantCulture)).Append("; ");
            }
            ExecutarPrograma(runner, constantes.ToString());
            Exigir(!runner.CumpriuEtapas(puzzle.Id), puzzle.Titulo + ": aceitou constantes.");
        }

        string painel = CatalogoDePuzzles.Obter(CatalogoDePuzzles.IdPainelDeEnergia).Solucao;
        ExecutarPrograma(runner, painel.Replace("+ 10", "+ 5"));
        Exigir(runner.CumpriuEtapas(CatalogoDePuzzles.IdPainelDeEnergia), "Incremento alternativo do painel.");
        ExecutarPrograma(runner, "porta_aberta=1; porta_aberta=0; " + painel);
        Exigir(!runner.CumpriuEtapas(CatalogoDePuzzles.IdPainelDeEnergia), "Abertura antecipada.");
        ExecutarPrograma(runner, "codigo=1; etapas=0; for e=1,3 do codigo=2*codigo+3; etapas=e end");
        Exigir(runner.CumpriuEtapas(CatalogoDePuzzles.IdSequenciaDaPorta), "Três estágios com for.");
        ExecutarPrograma(runner, "nivel_agua=V");
        Exigir(runner.DiagnosticoNumerico("nivel_agua").Contains("sem valor"), "Variável indefinida.");
        ExecutarPrograma(runner, "nivel_agua='V'");
        Exigir(runner.DiagnosticoNumerico("nivel_agua").Contains("número"), "Variável textual.");
    }

    private static void ExecutarPrograma(DroidScriptRunner runner, string codigo)
    {
        Exigir(runner.IniciarExecucaoDePuzzle(codigo, new LimitesDeExecucao()), "Executor ocupado.");
        while (runner.EstadoAtual == EstadoExecucao.Executando) runner.AvancarExecucao();
        Exigir(runner.UltimoResultado.Sucesso, runner.UltimoResultado.MensagemErro);
    }

    private static void Exigir(bool valido, string detalhe)
    {
        if (!valido) throw new InvalidOperationException(detalhe);
    }
}
