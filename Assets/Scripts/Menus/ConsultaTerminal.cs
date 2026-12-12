using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using DroidsCode.Scripting;

/// <summary>Composição local do terminal. Alternar consultas conserva o campo de entrada e a VM.</summary>
public sealed class ConsultaTerminal : MonoBehaviour
{
    public enum Painel { Nenhum, Saida, Variaveis, Historico }
    public Painel Atual { get; private set; }
    private TerminalUIManager terminal;
    private RectTransform editor;
    private Image arte;
    private Sprite focoIlustrado;
    private Sprite consultaIlustrada;
    private Image luzEstado;
    private Sprite setaAberta, setaFechada;
    private readonly Dictionary<Painel, Image> indicadores = new Dictionary<Painel, Image>();
    private TMP_FontAsset fonteCodigo;
    private Sprite botaoIlustrado;
    private RectTransform lateral;
    private ScrollRect rolagem;
    private RectTransform conteudo;
    private TextMeshProUGUI titulo;
    private TextMeshProUGUI contexto;
    private TextMeshProUGUI estado;
    private Button botaoDiario;
    private readonly Dictionary<Painel, Button> abas = new Dictionary<Painel, Button>();
    private QuestUIManager diario;
    private CanvasGroup grupo;
    private TentativaDoTerminal expandida;
    private TentativaDoTerminal ultimaExibida;
    private bool pronta;
    private int selecaoInicio, selecaoFim;
    private Vector2 posicaoTexto;
    private static readonly Color Verde = new Color(.64f, .88f, .65f);

    public static void Montar(ApresentacaoTerminalIlustrado apresentacao)
    {
        if (apresentacao.GetComponent<ConsultaTerminal>() != null) return;
        var sprite = Resources.Load<Sprite>("Terminal/FocoIlustrado");
        if (sprite == null || apresentacao.terminal == null) return;
        var consulta = apresentacao.gameObject.AddComponent<ConsultaTerminal>();
        consulta.Construir(apresentacao, sprite);
    }

    private void Construir(ApresentacaoTerminalIlustrado apresentacao, Sprite sprite)
    {
        terminal = apresentacao.terminal;
        var raiz = (RectTransform)transform;
        foreach (Transform filho in transform)
            if (filho != apresentacao.fundoFoco) filho.gameObject.SetActive(false);
        focoIlustrado = sprite;
        consultaIlustrada = Resources.Load<Sprite>("Terminal/ConsultaIlustrada") ?? sprite;
        fonteCodigo = Resources.Load<TMP_FontAsset>("Terminal/Codigo");
        var texturaBotao = Resources.Load<Texture2D>("Terminal/BotaoIlustrado");
        if (texturaBotao != null)
            botaoIlustrado = Sprite.Create(texturaBotao,
                new Rect(0, texturaBotao.height * .18f, texturaBotao.width, texturaBotao.height * .65f),
                Vector2.one * .5f, 100, 0, SpriteMeshType.FullRect, new Vector4(90, 45, 90, 45));
        arte = Area("Composição ilustrada", raiz, 0, 0, 1, 1).gameObject.AddComponent<Image>();
        setaFechada = RecortarSeta(focoIlustrado);
        setaAberta = RecortarSeta(consultaIlustrada);
        arte.sprite = sprite;
        arte.raycastTarget = false;
        apresentacao.referencia = new Vector2(1600, 1000);
        apresentacao.corteSuperior = apresentacao.corteInferior = 0;

        contexto = Texto(Area("Contexto", raiz, .355f, .888f, .625f, .952f), "", 34);
        Mover(terminal.textoPontos.rectTransform, raiz, .685f, .888f, .80f, .952f);
        terminal.textoPontos.fontSize = 32;
        terminal.textoPontos.alignment = TextAlignmentOptions.MidlineLeft;
        terminal.textoPontos.enableAutoSizing = true;
        terminal.textoPontos.fontSizeMin = 24;
        terminal.textoPontos.fontSizeMax = 32;
        estado = Texto(Area("Estado", raiz, .883f, .888f, .957f, .952f), "Pronto", 32);

        contexto.alignment = estado.alignment = TextAlignmentOptions.MidlineLeft;
        contexto.enableAutoSizing = estado.enableAutoSizing = true;
        contexto.fontSizeMin = estado.fontSizeMin = 22;
        contexto.fontSizeMax = 34;
        estado.fontSizeMax = 32;
        contexto.textWrappingMode = estado.textWrappingMode = TextWrappingModes.NoWrap;
        luzEstado = Area("Luz de estado", raiz, .866f, .912f, .878f, .934f).gameObject.AddComponent<Image>();
        luzEstado.sprite = apresentacao.luzPronto.sprite;
        luzEstado.color = new Color(.2f, 1, .25f);
        luzEstado.raycastTarget = false;
        editor = Area("Editor expansível", raiz, .05f, .292f, .95f, .795f);
        editor.gameObject.AddComponent<RectMask2D>();
        var campo = terminal.campoDeCodigo;
        Mover(campo.GetComponent<RectTransform>(), editor, 0, 0, 1, 1);
        var imagemCampo = campo.GetComponent<Image>();
        if (imagemCampo != null) imagemCampo.color = Color.clear;
        Ajustar(campo.textViewport, .060f, 0, 1, 1);
        campo.resetOnDeActivation = false;
        campo.onFocusSelectAll = false;
        campo.lineType = TMP_InputField.LineType.MultiLineNewline;
        var validacaoAnterior = campo.onValidateInput;
        campo.onValidateInput = (texto, indiceTexto, caractere) =>
        {
            if ((caractere == '\n' || caractere == '\r') &&
                (Input.GetKey(KeyCode.LeftControl) || Input.GetKey(KeyCode.RightControl)) &&
                (Input.GetKey(KeyCode.Return) || Input.GetKey(KeyCode.KeypadEnter))) return '\0';
            return validacaoAnterior == null ? caractere : validacaoAnterior(texto, indiceTexto, caractere);
        };
        campo.textComponent.fontSize = 36;
        if (fonteCodigo != null) campo.textComponent.font = fonteCodigo;
        campo.textComponent.enableAutoSizing = false;
        campo.textComponent.lineSpacing = 12;
        campo.textComponent.richText = false;
        campo.textComponent.textWrappingMode = TextWrappingModes.NoWrap;
        campo.textComponent.color = new Color(.88f, .91f, .78f);
        if (campo.placeholder is TextMeshProUGUI exemplo)
        {
            exemplo.fontSize = 30;
            exemplo.text = "Escreva seu código aqui…";
        }
        Mover(apresentacao.numerosDeLinha.rectTransform, campo.transform, 0, 0, .05f, 1);
        apresentacao.numerosDeLinha.fontSize = 36;
        if (fonteCodigo != null) apresentacao.numerosDeLinha.font = fonteCodigo;
        apresentacao.numerosDeLinha.lineSpacing = 12;

        lateral = Area("Consulta", raiz, .642f, .212f, .967f, .872f);
        titulo = Texto(Area("Título consulta", lateral, .04f, .90f, .82f, .99f), "", 36);
        Botao(Area("Fechar consulta", lateral, .86f, .91f, .97f, .98f), "").onClick.AddListener(() => Mostrar(Painel.Nenhum));
        rolagem = Rolagem(Area("Rolagem", lateral, .035f, .025f, .97f, .88f));
        conteudo = rolagem.content;

        int indice = 0;
        float[] minAbas = { .049f, .159f, .287f };
        float[] maxAbas = { .137f, .266f, .394f };
        float[] inicioSetas = { .060f, .168f, .296f };
        foreach (var painel in new[] { Painel.Saida, Painel.Variaveis, Painel.Historico })
        {
            var valor = painel;
            string rotulo = painel == Painel.Saida ? "Saída" : painel == Painel.Variaveis ? "Variáveis" : "Histórico";
            var aba = Botao(Area(rotulo, raiz, minAbas[indice], .222f, maxAbas[indice], .266f), "");
            aba.onClick.AddListener(() => Mostrar(Atual == valor ? Painel.Nenhum : valor));
            abas.Add(valor, aba);
            var indicador = Area("Indicador " + rotulo, raiz, inicioSetas[indice], .2323f,
                inicioSetas[indice] + .0152f, .2565f).gameObject.AddComponent<Image>();
            indicador.raycastTarget = false;
            indicador.sprite = setaFechada;
            indicadores.Add(valor, indicador);
            indice++;
        }
        Mover(terminal.botaoExecutar.GetComponent<RectTransform>(), raiz, .046f, .092f, .297f, .183f);
        EstilizarBotao(terminal.botaoExecutar, "EXECUTAR", true);
        Mover(terminal.botaoLimpar.GetComponent<RectTransform>(), raiz, .313f, .092f, .504f, .183f);
        EstilizarBotao(terminal.botaoLimpar, "LIMPAR");
        botaoDiario = Botao(Area("Diário", raiz, .538f, .092f, .74f, .183f), "");
        botaoDiario.onClick.AddListener(AbrirDiario);
        Mover(terminal.botaoFechar.GetComponent<RectTransform>(), raiz, .768f, .092f, .957f, .183f);
        EstilizarBotao(terminal.botaoFechar, "FECHAR");
        pronta = true;
        terminal.AoAtualizarTentativa += AtualizarResultado;
        Mostrar(Painel.Nenhum);
    }

    private void Update()
    {
        if (!pronta) return;
        var puzzle = CatalogoDePuzzles.Obter(terminal.IdDoContextoPuzzle);
        string nome = puzzle?.Titulo ?? "Terminal livre";
        if (contexto.text != nome) contexto.text = nome;
        var tentativa = terminal.UltimaTentativa;
        string situacao = terminal.EstadoVisual == TerminalUIManager.EstadoDoTerminal.Executando ? "Executando" :
            terminal.EstadoVisual == TerminalUIManager.EstadoDoTerminal.Erro ? "Erro" : "Pronto";
        if (estado.text != situacao) estado.text = situacao;
        luzEstado.color = situacao == "Erro" ? new Color(1, .2f, .1f) :
            situacao == "Executando" ? new Color(1, .65f, .1f) : new Color(.2f, 1, .25f);
        botaoDiario.interactable = terminal.Runner == null || terminal.Runner.EstadoAtual != EstadoExecucao.Executando;
        if (tentativa != ultimaExibida) AtualizarResultado();
    }

    public void Mostrar(Painel painel)
    {
        if (!pronta) return;
        var campo = terminal.campoDeCodigo;
        int inicio = campo.selectionStringAnchorPosition;
        int fim = campo.selectionStringFocusPosition;
        var deslocamento = campo.textComponent.rectTransform.anchoredPosition;
        Atual = painel;
        editor.anchorMax = new Vector2(painel == Painel.Nenhum ? .95f : .624f, .795f);
        arte.sprite = painel == Painel.Nenhum ? focoIlustrado : consultaIlustrada;
        lateral.gameObject.SetActive(painel != Painel.Nenhum);
        foreach (var aba in abas)
        {
            var cores = aba.Value.colors;
            cores.normalColor = aba.Key == Atual ? new Color(.3f, .8f, .3f, .12f) : Color.clear;
            aba.Value.colors = cores;
        }
        foreach (var indicador in indicadores)
            indicador.Value.sprite = indicador.Key == Atual ? setaAberta : setaFechada;
        Preencher();
        Canvas.ForceUpdateCanvases();
        campo.ForceLabelUpdate();
        campo.selectionStringAnchorPosition = inicio;
        campo.selectionStringFocusPosition = fim;
        campo.textComponent.rectTransform.anchoredPosition = deslocamento;
    }

    private void AtualizarResultado()
    {
        if (!pronta) return;
        var tentativa = terminal.UltimaTentativa;
        bool nova = ultimaExibida != tentativa;
        ultimaExibida = tentativa;
        if (nova && tentativa != null && tentativa.ExibirSaida && !terminal.DiarioVisivel) Mostrar(Painel.Saida);
        else Preencher();
    }

    private void Preencher()
    {
        if (!pronta || Atual == Painel.Nenhum) return;
        foreach (Transform filho in conteudo)
        {
            filho.gameObject.SetActive(false);
            Destroy(filho.gameObject);
        }
        var tentativa = terminal.UltimaTentativa;
        titulo.text = Atual == Painel.Saida ? "SAÍDA" : Atual == Painel.Variaveis ? "VARIÁVEIS" : "HISTÓRICO";
        if (tentativa == null)
        {
            Linha("Execute um programa para consultar a tentativa.");
            return;
        }
        if (Atual == Painel.Saida)
        {
            Linha(tentativa.Estado, 25);
            terminal.textoSaida = Linha(string.IsNullOrEmpty(tentativa.Saida) ? "Sem saída produzida." : tentativa.Saida, !string.IsNullOrEmpty(tentativa.Saida) && tentativa.Saida.Length < 24 ? 52 : 30);
            terminal.scrollRectSaida = rolagem;
        }
        else if (Atual == Painel.Variaveis)
        {
            Linha(tentativa.Variaveis);
            if (!string.IsNullOrWhiteSpace(tentativa.Diagnostico))
            {
                Linha("Verificação", 26);
                Linha(tentativa.Diagnostico.Trim());
            }
        }
        else
        {
            if (terminal.TemRascunho)
                Acao("Restaurar rascunho", () => { terminal.RestaurarRascunho(); Preencher(); });
            for (int i = terminal.Tentativas.Count - 1; i >= 0; i--)
            {
                var item = terminal.Tentativas[i];
                var puzzle = CatalogoDePuzzles.Obter(item.Contexto);
                Acao("#" + item.Numero + " · " + (puzzle?.Titulo ?? "Terminal livre") + "\n" + item.Estado,
                    () => { expandida = expandida == item ? null : item; Preencher(); });
                if (expandida != item) continue;
                var codigo = Linha(item.Codigo);
                if (fonteCodigo != null) codigo.font = fonteCodigo;
                Linha(item.Saida);
                Acao("Carregar código", () => { terminal.CarregarTentativa(item); Preencher(); });
            }
        }
        Canvas.ForceUpdateCanvases();
        LayoutRebuilder.ForceRebuildLayoutImmediate(conteudo);
        rolagem.verticalNormalizedPosition = 1;
    }

    private TextMeshProUGUI Linha(string texto, int tamanho = 28)
    {
        return Texto(Area("Texto", conteudo), texto, tamanho);
    }

    private void Acao(string texto, UnityEngine.Events.UnityAction callback)
    {
        var area = Area("Tentativa", conteudo);
        var b = Botao(area, texto);
        area.gameObject.AddComponent<LayoutElement>().preferredHeight = 100;
        b.onClick.AddListener(callback);
    }

    private void AbrirDiario()
    {
        if (!botaoDiario.interactable || terminal.DiarioVisivel) return;
        if (diario == null)
        {
            diario = DiarioDoMundo.Montar(GetComponentInParent<Canvas>().transform);
            diario.AoFechar += RetornarDoDiario;
        }
        grupo = GetComponent<CanvasGroup>();
        if (grupo == null) grupo = gameObject.AddComponent<CanvasGroup>();
        selecaoInicio = terminal.campoDeCodigo.selectionStringAnchorPosition;
        selecaoFim = terminal.campoDeCodigo.selectionStringFocusPosition;
        posicaoTexto = terminal.campoDeCodigo.textComponent.rectTransform.anchoredPosition;
        terminal.DiarioVisivel = true;
        grupo.alpha = 0;
        grupo.interactable = grupo.blocksRaycasts = false;
        diario.ContextoDoPuzzle = terminal.IdDoContextoPuzzle;
        diario.ApoioDoTerminal = terminal.textoAjuda != null ? terminal.textoAjuda.text : "";
        diario.Mostrar();
    }

    public bool FecharDiario()
    {
        if (!pronta || !terminal.DiarioVisivel) return false;
        diario.Fechar();
        return true;
    }

    private void RetornarDoDiario()
    {
        terminal.DiarioVisivel = false;
        grupo.alpha = 1;
        grupo.interactable = grupo.blocksRaycasts = true;
        terminal.campoDeCodigo.Select();
        terminal.campoDeCodigo.ActivateInputField();
        StartCoroutine(RestaurarSelecao());
    }

    private System.Collections.IEnumerator RestaurarSelecao()
    {
        yield return null;
        var campo = terminal.campoDeCodigo;
        campo.selectionStringAnchorPosition = selecaoInicio;
        campo.selectionStringFocusPosition = selecaoFim;
        campo.textComponent.rectTransform.anchoredPosition = posicaoTexto;
        campo.ForceLabelUpdate();
    }

    private void OnDestroy()
    {
        if (setaAberta != null) Destroy(setaAberta);
        if (setaFechada != null) Destroy(setaFechada);
        if (botaoIlustrado != null) Destroy(botaoIlustrado);
        if (terminal != null) terminal.AoAtualizarTentativa -= AtualizarResultado;
        if (diario != null)
        {
            diario.AoFechar -= RetornarDoDiario;
            Destroy(diario.gameObject);
        }
    }

    private static Sprite RecortarSeta(Sprite origem)
    {
        var r = origem.rect;
        return Sprite.Create(origem.texture,
            new Rect(r.x + r.width * .0599f, r.y + r.height * .2323f,
                r.width * .0152f, r.height * .0242f), Vector2.one * .5f);
    }

    private static void Mover(RectTransform alvo, Transform pai, float x, float y, float maxX, float maxY)
    {
        alvo.SetParent(pai, false);
        alvo.SetAsLastSibling();
        Ajustar(alvo, x, y, maxX, maxY);
        alvo.gameObject.SetActive(true);
    }

    private static void Ajustar(RectTransform alvo, float x, float y, float maxX, float maxY)
    {
        alvo.anchorMin = new Vector2(x, y);
        alvo.anchorMax = new Vector2(maxX, maxY);
        alvo.pivot = new Vector2(.5f, .5f);
        alvo.localScale = Vector3.one;
        alvo.offsetMin = alvo.offsetMax = Vector2.zero;
    }

    private static RectTransform Area(string nome, Transform pai, float x = 0, float y = 0, float maxX = 1, float maxY = 1)
    {
        var r = (RectTransform)new GameObject(nome, typeof(RectTransform)).transform;
        r.SetParent(pai, false);
        Ajustar(r, x, y, maxX, maxY);
        return r;
    }

    private static TextMeshProUGUI Texto(RectTransform area, string texto, int tamanho)
    {
        var t = area.gameObject.AddComponent<TextMeshProUGUI>();
        t.text = texto;
        t.fontSize = tamanho;
        t.color = Verde;
        t.raycastTarget = false;
        t.richText = false;
        t.textWrappingMode = TextWrappingModes.Normal;
        t.margin = new Vector4(8, 6, 8, 6);
        t.lineSpacing = 8;
        return t;
    }

    private Button Botao(RectTransform area, string legenda)
    {
        var b = area.gameObject.AddComponent<Button>();
        EstilizarBotao(b, legenda);
        return b;
    }

    private void EstilizarBotao(Button b, string legenda, bool principal = false)
    {
        var imagem = b.GetComponent<Image>();
        if (imagem == null) imagem = b.gameObject.AddComponent<Image>();
        imagem.sprite = null;
        imagem.color = Color.white;
        b.targetGraphic = imagem;
        var cores = ColorBlock.defaultColorBlock;
        cores.normalColor = Color.clear;
        cores.highlightedColor = new Color(1, .85f, .5f, .14f);
        cores.selectedColor = new Color(1, .85f, .5f, .10f);
        cores.pressedColor = new Color(1, .85f, .5f, .24f);
        b.colors = cores;
        var t = b.GetComponentInChildren<TextMeshProUGUI>(true);
        if (t != null) t.gameObject.SetActive(false);
        // Os rótulos fixos dos controles estão na composição ilustrada.
        // Ações do histórico precisam de rótulo próprio.
        if (!string.IsNullOrEmpty(legenda) &&
            legenda != "EXECUTAR" && legenda != "LIMPAR" && legenda != "FECHAR")
        {
            imagem.sprite = botaoIlustrado;
            imagem.type = Image.Type.Sliced;
            imagem.pixelsPerUnitMultiplier = 5;
            var coresHistorico = ColorBlock.defaultColorBlock;
            coresHistorico.normalColor = Color.white;
            b.colors = coresHistorico;
            var rotulo = Texto(Area("Legenda", b.transform), legenda, 30);
            rotulo.alignment = TextAlignmentOptions.Center;
            rotulo.enableAutoSizing = true;
            rotulo.fontSizeMin = 24;
            rotulo.fontSizeMax = 30;
        }
    }

    private static ScrollRect Rolagem(RectTransform area)
    {
        area.gameObject.AddComponent<Image>().color = Color.clear;
        area.gameObject.AddComponent<RectMask2D>();
        var scroll = area.gameObject.AddComponent<ScrollRect>();
        var content = Area("Conteúdo", area, 0, 1, 1, 1);
        content.pivot = new Vector2(.5f, 1);
        var layout = content.gameObject.AddComponent<VerticalLayoutGroup>();
        layout.childControlWidth = layout.childControlHeight = true;
        layout.childForceExpandHeight = false;
        layout.padding = new RectOffset(8, 8, 8, 8);
        layout.spacing = 16;
        var ajuste = content.gameObject.AddComponent<ContentSizeFitter>();
        ajuste.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
        scroll.content = content;
        scroll.viewport = area;
        scroll.horizontal = false;
        scroll.scrollSensitivity = 35;
        scroll.movementType = ScrollRect.MovementType.Clamped;
        return scroll;
    }
}
