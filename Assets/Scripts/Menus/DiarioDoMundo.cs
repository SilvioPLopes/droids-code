using TMPro;
using UnityEngine;
using UnityEngine.UI;

// O diário acompanha o Canvas persistente que já controla o foco da exploração.
internal static class DiarioDoMundo
{
    public static void RotularEntrada(Button entrada)
    {
        var texto = entrada.GetComponentInChildren<TextMeshProUGUI>(true);
        if (texto != null) texto.text = "Diário";
    }

    public static QuestUIManager Montar(Transform canvas)
    {
        var raiz = Area("Diário de missões", canvas, 0f, 0f, 1f, 1f);
        raiz.gameObject.SetActive(false);
        raiz.gameObject.AddComponent<Image>().color = new Color(.055f, .10f, .09f, 1);
        var diario = raiz.gameObject.AddComponent<QuestUIManager>();
        diario.painel = raiz.gameObject;
        var superficie = Area("Moldura", raiz);
        var sprite = Resources.Load<Sprite>("Diario/Fundo");
        if (sprite != null)
        {
            var proporcao = superficie.gameObject.AddComponent<AspectRatioFitter>();
            proporcao.aspectMode = AspectRatioFitter.AspectMode.FitInParent;
            proporcao.aspectRatio = sprite.rect.width / sprite.rect.height;
            var arte = superficie.gameObject.AddComponent<Image>();
            arte.sprite = sprite;
            arte.raycastTarget = false;
        }
        var titulo = Texto(Area("Cabeçalho", superficie, .29f, .92f, .71f, .98f), 42);
        titulo.alignment = TextAlignmentOptions.Center;
        titulo.enableAutoSizing = true;
        titulo.fontSizeMin = 24;
        titulo.fontSizeMax = 42;
        titulo.text = "Diário de missões";
        var lista = ColunaComRolagem(superficie, "Missões", .04f, .28f);
        var detalhe = ColunaComRolagem(superficie, "Detalhes", .31f, .96f);
        diario.painelListaDeQuests = lista;
        diario.prefabBotaoQuest = Botao(Area("Modelo de missão", superficie), "");
        diario.prefabBotaoQuest.gameObject.SetActive(false);
        diario.textoTitulo = Texto(Area("Título", detalhe), 36);
        diario.textoResumo = Texto(Area("Resumo", detalhe), 28);
        diario.textoObjetivos = Texto(Area("Objetivos", detalhe), 28);
        diario.textoRecompensas = Texto(Area("Recompensas", detalhe), 26);
        diario.textoCuriosidade = Texto(Area("Curiosidade", detalhe), 26);
        diario.textoApollo = Texto(Area("Dicas consultadas", detalhe), 28);
        diario.botaoVoltar = Botao(Area("Voltar", superficie, .045f, .05f, .187f, .13f), "Voltar", sobreArte: true);
        diario.botaoConversar = Botao(Area("Chamar Apollo", superficie, .595f, .04f, .955f, .13f), "Pedir dica ao Apollo", sobreArte: true);
        diario.botaoConversar.onClick.AddListener(diario.Conversar);
        return diario;
    }

    static RectTransform ColunaComRolagem(Transform pai, string nome, float inicio, float fim)
    {
        var janela = Area(nome, pai, inicio, .19f, fim, .88f);
        janela.gameObject.AddComponent<Image>().color = Color.clear;
        janela.gameObject.AddComponent<RectMask2D>();
        var rolagem = janela.gameObject.AddComponent<ScrollRect>();
        var conteudo = Area("Conteúdo", janela, 0, 1, 1, 1);
        conteudo.pivot = new Vector2(.5f, 1);
        var layout = conteudo.gameObject.AddComponent<VerticalLayoutGroup>();
        layout.padding = new RectOffset(12, 12, 12, 16);
        layout.spacing = 14;
        layout.childControlHeight = true;
        layout.childControlWidth = true;
        layout.childForceExpandHeight = false;
        layout.childForceExpandWidth = true;
        var ajuste = conteudo.gameObject.AddComponent<ContentSizeFitter>();
        ajuste.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
        rolagem.horizontal = false;
        rolagem.movementType = ScrollRect.MovementType.Clamped;
        rolagem.scrollSensitivity = 32;
        rolagem.viewport = janela;
        rolagem.content = conteudo;
        return conteudo;
    }

    static RectTransform Area(string nome, Transform pai, float x = 0, float y = 0, float largura = 1, float altura = 1)
    {
        var area = (RectTransform)new GameObject(nome, typeof(RectTransform)).transform;
        area.SetParent(pai, false);
        area.anchorMin = new Vector2(x, y);
        area.anchorMax = new Vector2(largura, altura);
        area.offsetMin = area.offsetMax = Vector2.zero;
        return area;
    }

    static TextMeshProUGUI Texto(RectTransform area, int tamanho)
    {
        var texto = area.gameObject.AddComponent<TextMeshProUGUI>();
        texto.fontSize = tamanho;
        texto.color = new Color(.96f, .92f, .79f);
        texto.raycastTarget = false;
        texto.margin = new Vector4(4, 4, 4, 4);
        texto.textWrappingMode = TextWrappingModes.Normal;
        return texto;
    }

    static Button Botao(RectTransform area, string legenda, bool sobreArte = false)
    {
        var fundo = area.gameObject.AddComponent<Image>();
        fundo.color = new Color(.16f, .29f, .24f, .18f);
        var botao = area.gameObject.AddComponent<Button>();
        botao.targetGraphic = fundo;
        if (sobreArte)
        {
            fundo.color = Color.white;
            var cores = botao.colors;
            cores.normalColor = Color.clear;
            cores.highlightedColor = new Color(1f, .8f, .4f, .12f);
            cores.selectedColor = new Color(1f, .8f, .4f, .12f);
            cores.pressedColor = new Color(1f, .8f, .4f, .22f);
            botao.colors = cores;
        }
        area.gameObject.AddComponent<LayoutElement>().preferredHeight = 112;
        var texto = Texto(Area("Legenda", area), 28);
        texto.enableAutoSizing = true;
        texto.fontSizeMin = 22;
        texto.fontSizeMax = 28;
        texto.overflowMode = TextOverflowModes.Ellipsis;
        texto.margin = new Vector4(5, 2, 5, 2);
        texto.text = legenda;
        texto.alignment = TextAlignmentOptions.Center;
        return botao;
    }
}
