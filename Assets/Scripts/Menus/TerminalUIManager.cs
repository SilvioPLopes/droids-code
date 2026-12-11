using System.Collections.Generic;
using System.Text;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using DroidsCode.Scripting;
using DroidsCode.DroidCore;

/// <summary>
/// UI do terminal de código — Modo Configuração (fora de batalha).
/// Conecta o campo de texto onde o jogador digita Lua ao DroidScriptRunner.
/// Não roda Lua em combate (ver CORRECAO_ARQUITETURA_TERMINAL_MENU.md).
///
/// CORRECAO (13/09/2026 — exclusividade de painéis): ganhou o callback
/// opcional AoFechar, invocado dentro do "if" de Fechar() (ou seja, só
/// quando o painel de fato estava aberto e foi fechado agora). O
/// MenuMundoManager usa isso pra saber quando reexibir o painel do Menu do
/// Mundo depois que o Terminal é fechado.
/// </summary>
public class TerminalUIManager : MonoBehaviour
{
    [Header("Painel raiz")]
    public GameObject painelTerminal;

    [Header("Referências de UI (arraste da Hierarchy)")]
    public TMP_InputField campoDeCodigo;
    public Button botaoExecutar;
    public Button botaoFechar;
    public Button botaoLimpar;
    public TextMeshProUGUI textoSaida;
    public ScrollRect scrollRectSaida;
    public TextMeshProUGUI textoPontos;
    public TextMeshProUGUI textoAjuda;

    [Header("Texto de exemplo (pré-preenche o campo ao abrir pela 1ª vez)")]
    [TextArea(3, 6)]
    public string codigoDeExemplo =
        "-- Escreva seu código aqui e clique Executar (ou Ctrl+Enter)\n" +
        "droid.subirAtributo(\"For\", 1)\n";

    [Header("Configuração")]
    [Tooltip("Quantas linhas de log manter visíveis antes de descartar as mais antigas.")]
    public int maximoDeLinhasDeLog = 40;

    // NOVO (15/09/2026 — Apollo Dica): quando marcado, todo erro de execução
    // ganha, além da mensagem crua do MoonSharp, uma explicação conceitual na
    // voz do Apollo (ver ApolloDica.cs). Deixe LIGADO — é o pilar pedagógico
    // do projeto. O campo existe pra poder desligar em teste de balanceamento
    // ou gravação de vídeo, não pro uso normal.
    [Tooltip("Mostra a explicação do Apollo junto de cada erro do terminal. Manter ligado.")]
    public bool mostrarDicasDoApollo = true;

    public enum EstadoDoTerminal { Pronto, Executando, Erro }
    public EstadoDoTerminal EstadoVisual { get; private set; }
    [Tooltip("Inclui início e resultado técnico da execução no log, sem alterar o código Lua.")]
    public bool depuracaoAtiva;

    // NOVO (13/09/2026): callback opcional, atribuído externamente (ver
    // MenuMundoManager.Start()). Invocado dentro de Fechar().
    public System.Action AoFechar;

    // NOVO (14/09/2026 — puzzle da casa/Sessão 1): exposto pra permitir que
    // um script de puzzle específico de uma cena (ex: PuzzleAguaCasaChecker)
    // leia o estado do Lua depois de cada execução, sem duplicar toda essa
    // UI de novo (foi isso que o TerminalCasaManager fazia errado). Só
    // leitura -- ninguém de fora deveria trocar o runner do terminal.
    public DroidScriptRunner Runner => runner;
    public bool EstaAberto => aberto;

    // Invocado somente ao concluir com sucesso, sem variáveis parciais de puzzle.
    // O terminal geral não sabe nem precisa saber o que os ouvintes fazem
    // com isso -- ex.: checar se uma variável Lua chegou num valor-alvo.
    public System.Action AoExecutarCodigo;

    private DroidScriptRunner runner;
    private TerminalDroidApi api;
    private Droid droid;
    private bool inicializado;
    private bool aberto;
    private string idDoContextoPuzzle;
    public string IdDoContextoPuzzle => idDoContextoPuzzle;
    private string codigoEmExecucao;
    private readonly HashSet<string> contextosApresentados = new HashSet<string>();

    private readonly List<string> historicoDeComandos = new List<string>();
    // indiceHistorico == historicoDeComandos.Count representa a posicao
    // "livre" (campo vazio, depois do ultimo comando) -- igual um terminal
    // de verdade (bash). Comeca aqui, nao em -1.
    private int indiceHistorico = 0;
    // O que o campo deveria conter, segundo a navegacao do historico. Se o
    // jogador editar o texto manualmente (sem usar seta), isso diverge do
    // campoDeCodigo.text real -- e usamos essa divergencia pra bloquear a
    // proxima navegacao em vez de apagar a edicao dele (mesma logica
    // protetora que o ↑ ja tinha, so que generalizada pros dois lados).
    private string textoEsperadoPeloHistorico = "";

    private readonly List<string> linhasDeLog = new List<string>();

    private static readonly string TextoAjudaPadrao =
        "COMANDOS DISPONÍVEIS:\n" +
        "  droid.subirAtributo(\"For\"|\"Agi\"|\"Vit\"|\"Int\"|\"Dex\"|\"Luk\", quantidade)\n" +
        "  droid.aprenderTecnica(\"nome\", nivelDeDano)\n" +
        "  droid.aprenderTecnicaComVeneno(\"nome\", nivelDeDano, danoPorTurno, duracaoEmTurnos)\n" +
        "  droid.aprenderTecnicaComStun(\"nome\", nivelDeDano, duracaoEmTurnos)\n" +
        "  droid.melhorarTecnica(\"nome\", nivelDeDanoAdicional) -- upgrade, cobra só a diferença\n" +
        "  droid.esquecerTecnica(\"nome\")\n" +
        "  droid.obterAtributo(\"nome\")        -- retorna número\n" +
        "  droid.listarTecnicas()              -- retorna texto\n" +
        "  droid.obterPontosDisponiveis()       -- retorna número\n" +
        "  droid.testeAdicionarPontos(quantidade) -- [TESTE] ignora XP/nível";

    void Start()
    {
        Inicializar();
    }

    void Inicializar()
    {
        if (inicializado) return;
        inicializado = true;

        if (painelTerminal != null) painelTerminal.SetActive(false);

        if (botaoExecutar != null) botaoExecutar.onClick.AddListener(AoClicarExecutar);
        if (botaoFechar != null) botaoFechar.onClick.AddListener(Fechar);
        if (botaoLimpar != null) botaoLimpar.onClick.AddListener(AoClicarLimpar);

        AtualizarAjuda();
    }

    void Update()
    {
        if (!aberto) return;
        if (painelTerminal == null || !painelTerminal.activeInHierarchy)
        {
            Fechar();
            return;
        }
        if (runner != null && runner.EstadoAtual == EstadoExecucao.Executando)
        {
            // Uma única retomada por frame, mesmo sem foco no campo de entrada.
            if (runner.AvancarExecucao() != EstadoExecucao.Executando) ApresentarResultado();
        }
        if (campoDeCodigo == null || !campoDeCodigo.isFocused) return;

        bool ctrlSegurado = Input.GetKey(KeyCode.LeftControl) || Input.GetKey(KeyCode.RightControl);
        if (ctrlSegurado && Input.GetKeyDown(KeyCode.Return))
        {
            AoClicarExecutar();
        }

        // CORRECAO (12/09/2026): ↑ e ↓ agora usam a MESMA regra protetora --
        // so navegam se o texto atual do campo bate com o que o historico
        // "acha" que colocou la (ou seja, o jogador nao editou manualmente
        // desde a ultima navegacao). Antes o ↑ so checava campo vazio (o que
        // por acaso protegia a digitacao inicial, mas nao uma edicao em cima
        // de um item de historico ja carregado) e o ↓ nao checava nada.
        bool textoNaoFoiEditadoManualmente = campoDeCodigo.text == textoEsperadoPeloHistorico;

        if (Input.GetKeyDown(KeyCode.UpArrow) && textoNaoFoiEditadoManualmente)
        {
            NavegarHistorico(-1);
        }
        else if (Input.GetKeyDown(KeyCode.DownArrow) && textoNaoFoiEditadoManualmente)
        {
            NavegarHistorico(1);
        }
        else if (!textoNaoFoiEditadoManualmente)
        {
            // O jogador editou o texto manualmente (fora de uma navegacao
            // de seta) -- essa edicao vira o novo baseline. Isso e o que
            // permite digitar livremente depois de uma edicao, em vez de
            // ficar bloqueado contra o texto antigo do historico pra
            // sempre; a protecao so precisa valer pro PROXIMO toque de
            // seta, nao pra digitacao normal.
            textoEsperadoPeloHistorico = campoDeCodigo.text;
        }
    }

    public void Abrir()
    {
        Inicializar();
        if (aberto || painelTerminal == null) return;

        droid = GerenciadorDeEstado.Instancia.DroidDoJogador;

        api = new TerminalDroidApi(droid, GerenciadorDeEstado.Instancia);
        runner = new DroidScriptRunner(api);

        string contexto = idDoContextoPuzzle ?? "";
        if (!contextosApresentados.Contains(contexto) && campoDeCodigo != null)
        {
            if (string.IsNullOrEmpty(campoDeCodigo.text))
            {
                DefinicaoDePuzzle puzzle = CatalogoDePuzzles.Obter(idDoContextoPuzzle);
                if (puzzle != null || historicoDeComandos.Count == 0)
                {
                    campoDeCodigo.text = puzzle != null ? puzzle.CodigoInicial : codigoDeExemplo;
                }
            }
            contextosApresentados.Add(contexto);
        }

        // Sincroniza o baseline com o que de fato esta no campo ao abrir
        // (vazio ou o exemplo pre-preenchido), senao a primeira seta
        // pressionada seria bloqueada por uma falsa "edicao manual".
        indiceHistorico = historicoDeComandos.Count;
        textoEsperadoPeloHistorico = campoDeCodigo != null ? campoDeCodigo.text : "";

        AtualizarPontos();
        aberto = true;
        painelTerminal.SetActive(true);
        GerenciadorDeEstado.Instancia.RegistrarMenuAberto();
        AdicionarLinhaDeLog("=== Terminal aberto. Digite um comando e clique Executar. ===");

        if (campoDeCodigo != null)
        {
            campoDeCodigo.Select();
            campoDeCodigo.ActivateInputField();
        }
    }

    public void Fechar()
    {
        if (!aberto) return;

        CancelarExecucaoAtual();
        aberto = false;
        if (painelTerminal != null) painelTerminal.SetActive(false);
        if (GerenciadorDeEstado.Instancia != null) GerenciadorDeEstado.Instancia.RegistrarMenuFechado();
        AoFechar?.Invoke();
    }

    public void DefinirContextoPuzzle(string idDoPuzzle)
    {
        if (CatalogoDePuzzles.Obter(idDoPuzzle) == null || idDoContextoPuzzle == idDoPuzzle) return;

        ReiniciarContextoDeExecucao();
        idDoContextoPuzzle = idDoPuzzle;
        Inicializar();
        AtualizarAjuda();
    }

    public void LimparContextoPuzzle(string idDoPuzzle)
    {
        if (idDoContextoPuzzle != idDoPuzzle) return;

        ReiniciarContextoDeExecucao();
        idDoContextoPuzzle = null;
        AtualizarAjuda();
    }

    void AtualizarAjuda()
    {
        if (textoAjuda == null) return;

        DefinicaoDePuzzle puzzle = CatalogoDePuzzles.Obter(idDoContextoPuzzle);
        textoAjuda.text = puzzle != null
            ? $"{puzzle.Titulo}\n{puzzle.Enunciado}"
            : TextoAjudaPadrao;
        textoAjuda.text += "\n\nLua: variáveis, funções, tabelas, if, while, for, print, pairs/ipairs, math e bit32. " +
            "Sem bibliotecas string/table/coroutine, metatables, pcall/xpcall, load/require, io/os/debug. " +
            "Código e saída têm limites. Fechar cancela a execução. " +
            "Interromper reinicia variáveis; alterações em atributos, pontos e técnicas podem permanecer.";
    }

    void AoClicarExecutar()
    {
        if (!aberto || runner == null || campoDeCodigo == null || runner.EstadoAtual == EstadoExecucao.Executando) return;
        string codigo = campoDeCodigo.text;
        if (string.IsNullOrWhiteSpace(codigo)) return;
        // Echo limitado; o código original fica disponível no campo para correção.
        string resumo = codigo.Length <= 512 ? codigo : codigo.Substring(0, 512) + "…";
        AdicionarLinhaDeLog($"> {resumo.Replace("\n", " / ")}");
        codigoEmExecucao = codigo;
        EstadoVisual = EstadoDoTerminal.Executando;
        if (botaoExecutar != null) botaoExecutar.interactable = false;
        if (depuracaoAtiva) AdicionarLinhaDeLog("[Depuração] Iniciando execução.");
        bool avaliarPuzzle = CatalogoDePuzzles.Obter(idDoContextoPuzzle) != null;
        if (!avaliarPuzzle && AoExecutarCodigo != null)
            foreach (var inscrito in AoExecutarCodigo.GetInvocationList())
                if (inscrito.Target is VerificadorDePuzzle v && !v.Resolvido && CatalogoDePuzzles.Obter(v.idDoPuzzle) != null)
                { avaliarPuzzle = true; break; }
        var limites = new LimitesDeExecucao();
        if (avaliarPuzzle) runner.IniciarExecucaoDePuzzle(codigo, limites, novaTentativa: !string.IsNullOrEmpty(idDoContextoPuzzle));
        else runner.IniciarExecucao(codigo, limites);
        // Parsing/validação podem encerrar sem nenhuma retomada.
        if (runner.EstadoAtual != EstadoExecucao.Executando) ApresentarResultado();
    }

    void ApresentarResultado()
    {
        ResultadoExecucao resultado = runner.UltimoResultado;
        if (resultado == null) return;
        EstadoVisual = resultado.Sucesso || resultado.Estado == EstadoExecucao.Cancelada
            ? EstadoDoTerminal.Pronto : EstadoDoTerminal.Erro;
        if (botaoExecutar != null) botaoExecutar.interactable = true;
        foreach (string linha in api.ObterLogDaSessao()) AdicionarLinhaDeLog(linha);
        if (resultado.Sucesso)
        {
            if (api.ObterLogDaSessao().Count == 0) AdicionarLinhaDeLog("(código executado, nenhuma saída)");
        }
        else
        {
            AdicionarLinhaDeLog(resultado.ErroDeLua ? $"ERRO: {resultado.MensagemErro}" : resultado.MensagemErro);
            if (mostrarDicasDoApollo && resultado.ErroDeLua)
            {
                string linhaDoErro = ApolloDica.ExtrairLinha(resultado.MensagemErro);
                string dica = ApolloDica.Traduzir(resultado.MensagemErro);
                AdicionarLinhaDeLog(string.IsNullOrEmpty(linhaDoErro) ? dica : $"{dica} {linhaDoErro}");
            }
        }
        if (depuracaoAtiva) AdicionarLinhaDeLog("[Depuração] Resultado: " + resultado.Estado);
        if (codigoEmExecucao != null)
        {
            AdicionarAoHistorico(codigoEmExecucao);
            codigoEmExecucao = null;
        }
        AtualizarPontos();
        if (resultado.Sucesso) AoExecutarCodigo?.Invoke();
    }

    void CancelarExecucaoAtual()
    {
        if (runner == null || runner.EstadoAtual != EstadoExecucao.Executando) return;
        runner.CancelarExecucao();
        ApresentarResultado();
    }

    void ReiniciarContextoDeExecucao()
    {
        CancelarExecucaoAtual();
        // Um novo puzzle não herda globais de uma sessão anterior bem sucedida.
        if (api != null) runner = new DroidScriptRunner(api);
    }

    void OnDisable()
    {
        // Inclui fechamento externo/desativação da montagem.
        if (aberto) Fechar();
        else CancelarExecucaoAtual();
    }

    void AoClicarLimpar()
    {
        if (campoDeCodigo != null) campoDeCodigo.text = "";
    }

    void AdicionarAoHistorico(string codigo)
    {
        historicoDeComandos.Add(codigo);
        indiceHistorico = historicoDeComandos.Count; // volta pra posicao "livre"
        textoEsperadoPeloHistorico = campoDeCodigo != null ? campoDeCodigo.text : "";
    }

    // CORRECAO (12/09/2026): duas mudancas em relacao a versao antiga:
    // 1) o range de Clamp agora vai ate historicoDeComandos.Count (nao
    //    Count - 1) -- essa posicao extra representa o campo vazio "depois
    //    do ultimo comando", entao dando ↓ repetidas vezes o jogador chega
    //    de volta nele, em vez de travar no ultimo item pra sempre.
    // 2) depois de mover o indice, guardamos o texto resultante em
    //    textoEsperadoPeloHistorico -- e essa variavel que o Update() usa
    //    pra saber se o jogador editou manualmente antes da proxima seta.
    void NavegarHistorico(int direcao)
    {
        if (historicoDeComandos.Count == 0) return;

        indiceHistorico = Mathf.Clamp(indiceHistorico + direcao, 0, historicoDeComandos.Count);

        string novoTexto = indiceHistorico < historicoDeComandos.Count
            ? historicoDeComandos[indiceHistorico]
            : ""; // posicao "livre": campo vazio, igual um terminal de verdade

        campoDeCodigo.text = novoTexto;
        campoDeCodigo.caretPosition = campoDeCodigo.text.Length;
        textoEsperadoPeloHistorico = novoTexto;
    }

    void AtualizarPontos()
    {
        if (textoPontos == null || droid == null) return;
        textoPontos.text = $"Pontos disponíveis: {droid.Pontos.PontosDisponiveis}";
    }

    // NOVO: ponto de entrada publico pra scripts de FORA do terminal (ex:
    // VerificadorDePuzzle, que usa isso como fallback quando nao ha TMP de
    // fala do Apollo configurado no Inspector) escreverem uma linha no log
    // sem duplicar a logica de buffer/scroll. So repassa pro metodo interno
    // -- faltava exatamente este metodo, causava o CS1061.
    public void EscreverNoLog(string linha) => AdicionarLinhaDeLog(linha);

    void AdicionarLinhaDeLog(string linha)
    {
        Debug.Log($"[Terminal] {linha}"); // TEMPORARIO — remover depois que a UI estiver legivel

        linhasDeLog.Add(linha);

        while (linhasDeLog.Count > maximoDeLinhasDeLog)
        {
            linhasDeLog.RemoveAt(0);
        }

        if (textoSaida != null)
        {
            var sb = new StringBuilder();
            foreach (string l in linhasDeLog)
            {
                sb.AppendLine(l);
            }
            textoSaida.text = sb.ToString();
        }

        // CORRECAO (12/09/2026): scrollRectSaida.verticalNormalizedPosition = 0f
        // direto aqui ia pro fim de um tamanho de conteudo DESATUALIZADO --
        // o Unity so recalcula a altura real do texto (Content) um frame
        // depois da mudanca, entao a régua do scroll mirava no fim antigo, nao
        // no fim de verdade. Sintoma: precisar arrastar manualmente pra achar
        // a mensagem nova. Corrigido rodando a rolagem numa coroutine que
        // espera o fim do frame antes de mover o scroll (ver
        // RolarParaFimNoProximoFrame abaixo).
        if (scrollRectSaida != null && isActiveAndEnabled)
        {
            StartCoroutine(RolarParaFimNoProximoFrame());
        }
    }

    private System.Collections.IEnumerator RolarParaFimNoProximoFrame()
    {
        // Espera o layout (tamanho real do Content) ser recalculado antes de
        // mover o scroll -- e' esse atraso de um frame que causava o "vai pro
        // fim errado" quando a rolagem era feita na mesma chamada que mudava
        // o texto.
        Canvas.ForceUpdateCanvases();
        yield return new WaitForEndOfFrame();
        Canvas.ForceUpdateCanvases();
        scrollRectSaida.verticalNormalizedPosition = 0f;
    }
}
