using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// Diario de missoes. Acessivel pelo Menu do Mundo (botao "Missoes").
/// Mostra as ativas em cima, as concluidas embaixo, e o detalhe da
/// selecionada com objetivos marcados, recompensas e -- quando ja concluida
/// -- a curiosidade liberada.
///
/// Segue EXATAMENTE o mesmo contrato dos paineis que ja existem
/// (TelaDeStatusManager/BagUIManager/LojaUIManager): painel raiz desativado
/// em Start, callback AoFechar, botao Voltar, e
/// LayoutRebuilder.ForceRebuildLayoutImmediate com o container ja ativo
/// antes de popular -- a mesma correcao de "painel ligado mas invisivel"
/// documentada no BagUIManager.
/// </summary>
public class QuestUIManager : MonoBehaviour
{
    [Header("Painel raiz")]
    public GameObject painel;

    [Header("Lista de missões")]
    [Tooltip("Container com Vertical Layout Group + Content Size Fitter.")]
    public Transform painelListaDeQuests;
    [Tooltip("Prefab de botão com TextMeshProUGUI filho. Pode reusar o da Bag/Loja.")]
    public Button prefabBotaoQuest;
    public Button botaoVoltar;

    [Header("Detalhe da missão selecionada")]
    public TextMeshProUGUI textoTitulo;
    public TextMeshProUGUI textoResumo;
    public TextMeshProUGUI textoObjetivos;
    public TextMeshProUGUI textoRecompensas;
    [Tooltip("Curiosidade/lore, só aparece depois de concluir a missão.")]
    public TextMeshProUGUI textoCuriosidade;

    public System.Action AoFechar;
    public string ContextoDoPuzzle;
    public string ApoioDoTerminal;

    private string _selecionada;
    private bool orientacaoSelecionada;
    public TextMeshProUGUI textoApollo;
    public Button botaoConversar;

    public void Conversar()
    {
        var quest = CatalogoDeQuests.Obter(_selecionada);
        int dicasAnteriores = PedidosDeAjudaApollo.Consultados(quest);
        int pedido = PedidosDeAjudaApollo.Proximo(quest);
        PedidosDeAjudaApollo.Confirmar(quest, pedido);
        AtualizarFala(quest, repetida: pedido == 3 && dicasAnteriores == 3);
        var rolagem = textoApollo != null ? textoApollo.GetComponentInParent<ScrollRect>() : null;
        if (rolagem != null)
        {
            Canvas.ForceUpdateCanvases();
            rolagem.verticalNormalizedPosition = 0f;
        }
    }

    void AtualizarFala(DefinicaoDeQuest quest, bool repetida = false)
    {
        if (textoApollo == null) return;
        int nivel = PedidosDeAjudaApollo.Consultados(quest);
        var falas = new System.Text.StringBuilder();
        for (int i = 1; i <= nivel; i++)
        {
            string aviso = repetida && i == 3 ? " · Dica repetida" : "";
            falas.AppendLine($"<b>Apollo · {i}/3{aviso}</b>   {GuiaApollo.Falar(quest, i)}");
        }
        textoApollo.text = falas.ToString().TrimEnd();
    }

    void Start()
    {
        if (botaoVoltar != null) botaoVoltar.onClick.AddListener(Fechar);
        if (painel != null && painel != gameObject) painel.SetActive(false);
    }

    void OnEnable()
    {
        GerenciadorDeQuests.AoMudarQuests += AtualizarSeAberto;
    }

    void OnDisable()
    {
        GerenciadorDeQuests.AoMudarQuests -= AtualizarSeAberto;
    }

    void AtualizarSeAberto()
    {
        if (painel != null && painel.activeSelf) AtualizarTudo();
    }

    public void Mostrar()
    {
        // Ativar ANTES de popular -- senão o ContentSizeFitter trava em 0x0
        // (o Unity só recalcula layout em objetos ativos). Mesma correção
        // documentada em BagUIManager.Mostrar.
        if (painel != null) painel.SetActive(true);
        if (botaoConversar != null) botaoConversar.Select();

        GerenciadorDeQuests.AtualizarQuestsAutomaticas();
        AtualizarTudo();
    }

    public void Fechar()
    {
        if (painel != null) painel.SetActive(false);
        AoFechar?.Invoke();
    }

    void AtualizarTudo()
    {
        AtualizarLista();
        AtualizarDetalhe();

        if (painelListaDeQuests != null)
        {
            LayoutRebuilder.ForceRebuildLayoutImmediate(painelListaDeQuests.GetComponent<RectTransform>());
        }
        if (painel != null)
        {
            var rect = painel.GetComponent<RectTransform>();
            if (rect != null) LayoutRebuilder.ForceRebuildLayoutImmediate(rect);
        }
    }

    void AtualizarLista()
    {
        if (painelListaDeQuests == null || prefabBotaoQuest == null)
        {
            Debug.LogWarning("QuestUIManager: painelListaDeQuests/prefabBotaoQuest não configurados no Inspector.");
            return;
        }

        foreach (Transform filho in painelListaDeQuests)
        {
            filho.gameObject.SetActive(false);
            Destroy(filho.gameObject);
        }

        var guia = Instantiate(prefabBotaoQuest, painelListaDeQuests);
        guia.gameObject.SetActive(true);
        guia.GetComponentInChildren<TextMeshProUGUI>().text = "Orientação de Apollo";
        guia.onClick.AddListener(() =>
        {
            orientacaoSelecionada = true;
            _selecionada = null;
            AtualizarDetalhe();
        });

        List<DefinicaoDeQuest> ativas = GerenciadorDeQuests.Ativas();
        List<DefinicaoDeQuest> concluidas = GerenciadorDeQuests.Concluidas();

        if (ativas.Count == 0 && concluidas.Count == 0)
        {
            _selecionada = null;
            CriarCabecalho("Nenhuma missão ainda. Converse com as pessoas.");
            return;
        }

        // Ordem: principal, guilda, secundária. O jogador perdido precisa
        // achar o fio da história no topo, não no meio da lista.
        if (ativas.Count > 0)
        {
            CriarCabecalho("— EM ANDAMENTO —");
            foreach (DefinicaoDeQuest q in Ordenar(ativas)) CriarBotao(q, ativa: true);
        }

        if (concluidas.Count > 0)
        {
            CriarCabecalho("— CONCLUÍDAS —");
            foreach (DefinicaoDeQuest q in Ordenar(concluidas)) CriarBotao(q, ativa: false);
        }

        if (!orientacaoSelecionada && !ativas.Exists(q => q.Id == _selecionada) &&
            !concluidas.Exists(q => q.Id == _selecionada))
        {
            _selecionada = Ordenar(ativas.Count > 0 ? ativas : concluidas)[0].Id;
        }
    }

    List<DefinicaoDeQuest> Ordenar(List<DefinicaoDeQuest> lista)
    {
        var ordenada = new List<DefinicaoDeQuest>();
        foreach (DefinicaoDeQuest q in lista) { if (q.EhPrincipal) ordenada.Add(q); }
        foreach (DefinicaoDeQuest q in lista) { if (q.EhDeGuilda) ordenada.Add(q); }
        foreach (DefinicaoDeQuest q in lista) { if (!q.EhPrincipal && !q.EhDeGuilda) ordenada.Add(q); }
        return ordenada;
    }

    void CriarCabecalho(string texto)
    {
        Button botao = Instantiate(prefabBotaoQuest, painelListaDeQuests);
        botao.gameObject.SetActive(true);
        botao.interactable = false;

        var tmp = botao.GetComponentInChildren<TextMeshProUGUI>();
        if (tmp != null) tmp.text = texto;
    }

    void CriarBotao(DefinicaoDeQuest q, bool ativa)
    {
        Button botao = Instantiate(prefabBotaoQuest, painelListaDeQuests);
        botao.gameObject.SetActive(true);

        string estado = ativa
            ? (GerenciadorDeQuests.PodeEntregar(q.Id) ? "  (pronta para entregar)" : "")
            : "  (concluída)";

        var tmp = botao.GetComponentInChildren<TextMeshProUGUI>();
        if (tmp != null) tmp.text = $"{q.Titulo}{estado}";

        string idCapturado = q.Id;
        botao.onClick.AddListener(() =>
        {
            orientacaoSelecionada = false;
            _selecionada = idCapturado;
            AtualizarDetalhe();
        });
    }

    void AtualizarDetalhe()
    {
        DefinicaoDeQuest q = CatalogoDeQuests.Obter(_selecionada);

        AtualizarFala(q);
        var rolagem = textoApollo != null ? textoApollo.GetComponentInParent<ScrollRect>() : null;
        if (rolagem != null) rolagem.verticalNormalizedPosition = 1f;
        if (q == null)
        {
            var puzzle = CatalogoDePuzzles.Obter(ContextoDoPuzzle);
            DefinirTexto(textoTitulo, puzzle?.Titulo ?? "Orientação de Apollo");
            DefinirTexto(textoResumo, string.IsNullOrWhiteSpace(ApoioDoTerminal)
                ? "Peça uma dica ao Apollo para descobrir o próximo passo." : ApoioDoTerminal);
            DefinirTexto(textoObjetivos, "");
            DefinirTexto(textoRecompensas, "");
            DefinirTexto(textoCuriosidade, "");
            if (textoCuriosidade != null) textoCuriosidade.gameObject.SetActive(false);
            return;
        }

        DefinirTexto(textoTitulo, q.Titulo);

        string quem = CatalogoDeNpcs.NomeDe(q.NpcQueOferece);
        DefinirTexto(textoResumo, $"{q.Resumo}\n\n<i>Pedido por: {quem}</i>");

        var objetivos = new System.Text.StringBuilder();
        for (int i = 0; i < q.Objetivos.Count; i++)
        {
            objetivos.AppendLine(GerenciadorDeQuests.DescreverObjetivo(q, i));
        }
        DefinirTexto(textoObjetivos, objetivos.ToString());

        DefinirTexto(textoRecompensas, "Recompensa: " + GerenciadorDeQuests.DescreverRecompensas(q));

        // Curiosidade é recompensa de informação: só depois de concluir.
        bool concluida = GerenciadorDeQuests.EstaConcluida(q.Id);
        bool temCuriosidade = concluida && !string.IsNullOrWhiteSpace(q.Curiosidade);

        if (textoCuriosidade != null)
        {
            textoCuriosidade.gameObject.SetActive(temCuriosidade);
            if (temCuriosidade) textoCuriosidade.text = $"<i>{q.Curiosidade}</i>";
        }
    }

    static void DefinirTexto(TextMeshProUGUI campo, string valor)
    {
        if (campo != null) campo.text = valor;
    }
}
