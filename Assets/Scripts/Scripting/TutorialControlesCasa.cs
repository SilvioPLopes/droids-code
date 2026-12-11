using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>Apresenta os controles na primeira casa, sem capturar input da interface.</summary>
public sealed class TutorialControlesCasa : MonoBehaviour
{
    private Texture2D exploracao;
    private Texture2D conversa;
    private Material materialCartao;
    private static bool dispensado;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Preparar()
    {
        dispensado = false;
        SceneManager.sceneLoaded -= AoCarregarCena;
        SceneManager.sceneLoaded += AoCarregarCena;
    }

    private static void AoCarregarCena(Scene cena, LoadSceneMode modo)
    {
        if (cena.name != "CasaLip")
            return;

        var tutorial = new GameObject("Tutorial de controles");
        SceneManager.MoveGameObjectToScene(tutorial, cena);
        tutorial.AddComponent<TutorialControlesCasa>();
    }

    private void Awake()
    {
        var shader = Resources.Load<Shader>("TutorialControles/FundoTranslucido");
        if (shader != null && shader.isSupported) materialCartao = new Material(shader);
        exploracao = Resources.Load<Texture2D>("TutorialControles/Exploracao");
        conversa = Resources.Load<Texture2D>("TutorialControles/Dialogo");
    }

    private void OnDestroy()
    {
        if (materialCartao != null) Destroy(materialCartao);
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.H) && CartaoAtual() != null)
            dispensado = !dispensado;
    }

    private Texture2D CartaoAtual()
    {
        var estado = GerenciadorDeEstado.Instancia;
        if (estado == null || estado.ObterFlag("ato1_casa_resolvida"))
            return null;

        var dialogo = DialogoUIManager.Instancia;
        if (dialogo != null && dialogo.EstaAberto)
        {
            bool escolhendo = dialogo.painelDeEscolhas != null &&
                              dialogo.painelDeEscolhas.gameObject.activeInHierarchy;
            return escolhendo ? null : conversa;
        }

        return estado.MenuAberto ? null : exploracao;
    }

    private void OnGUI()
    {
        if (dispensado || Event.current.type != EventType.Repaint)
            return;
        var cartao = CartaoAtual();
        if (cartao == null)
            return;

        float largura = Mathf.Min(410f, Screen.width * 0.46f);
        float altura = largura * cartao.height / cartao.width;
        var area = new Rect(Screen.width - largura - 10f, 10f, largura, altura);
        if (materialCartao != null) Graphics.DrawTexture(area, cartao, materialCartao);
        else GUI.DrawTexture(area, cartao);
    }
}
