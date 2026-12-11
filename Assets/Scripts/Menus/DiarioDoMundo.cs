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
        var titulo = Texto(Area("Cabeçalho", raiz, .04f, .86f, .68f, .98f), 32);
        titulo.text = "Diário de missões";
        var lista = ColunaComRolagem(raiz, "Missões", .04f, .38f);
        var detalhe = ColunaComRolagem(raiz, "Detalhes", .42f, .96f);
        diario.painelListaDeQuests = lista;
        diario.prefabBotaoQuest = Botao(Area("Modelo de missão", raiz), "");
        diario.prefabBotaoQuest.gameObject.SetActive(false);
        diario.textoTitulo = Texto(Area("Título", detalhe), 24);
        diario.textoResumo = Texto(Area("Resumo", detalhe), 18);
        diario.textoObjetivos = Texto(Area("Objetivos", detalhe), 18);
        diario.textoRecompensas = Texto(Area("Recompensas", detalhe), 16);
        diario.textoCuriosidade = Texto(Area("Curiosidade", detalhe), 16);
        diario.textoApollo = Texto(Area("Dicas consultadas", detalhe), 19);
        diario.botaoVoltar = Botao(Area("Voltar", raiz, .04f, .025f, .32f, .13f), "Voltar");
        diario.botaoConversar = Botao(Area("Chamar Apollo", raiz, .42f, .025f, .96f, .13f), "Conversar com Apollo");
        diario.botaoConversar.onClick.AddListener(diario.Conversar);
        return diario;
    }

    static RectTransform ColunaComRolagem(Transform pai, string nome, float inicio, float fim)
    {
        var janela = Area(nome, pai, inicio, .16f, fim, .85f);
        janela.gameObject.AddComponent<Image>().color = new Color(.08f, .15f, .13f);
        janela.gameObject.AddComponent<RectMask2D>();
        var rolagem = janela.gameObject.AddComponent<ScrollRect>();
        var conteudo = Area("Conteúdo", janela, 0, 1, 1, 1);
        conteudo.pivot = new Vector2(.5f, 1);
        var layout = conteudo.gameObject.AddComponent<VerticalLayoutGroup>();
        layout.padding = new RectOffset(10, 10, 8, 12);
        layout.spacing = 8;
        layout.childControlHeight = true;
        layout.childControlWidth = true;
        layout.childForceExpandHeight = false;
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
        return texto;
    }

    static Button Botao(RectTransform area, string legenda)
    {
        var fundo = area.gameObject.AddComponent<Image>();
        fundo.color = new Color(.16f, .29f, .24f);
        var botao = area.gameObject.AddComponent<Button>();
        botao.targetGraphic = fundo;
        area.gameObject.AddComponent<LayoutElement>().preferredHeight = 58;
        var texto = Texto(Area("Legenda", area), 19);
        texto.enableAutoSizing = true;
        texto.fontSizeMin = 12;
        texto.fontSizeMax = 19;
        texto.margin = new Vector4(5, 2, 5, 2);
        texto.text = legenda;
        texto.alignment = TextAlignmentOptions.Center;
        return botao;
    }
}
