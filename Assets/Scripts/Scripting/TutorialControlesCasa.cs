using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>Janela de consulta dos controles, independente do Canvas das missões.</summary>
public sealed class TutorialControlesCasa : MonoBehaviour
{
    private Texture2D controles;
    private bool aberta;
    private bool fecharPendente;
    private static bool apresentada;
    private GUIStyle titulo;
    private GUIStyle botao;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Preparar()
    {
        apresentada = false;
        SceneManager.sceneLoaded -= AoCarregarCena;
        SceneManager.sceneLoaded += AoCarregarCena;
    }

    private static void AoCarregarCena(Scene cena, LoadSceneMode modo)
    {
        if (cena.name != "CasaLip") return;
        var objeto = new GameObject("Tutorial de controles");
        SceneManager.MoveGameObjectToScene(objeto, cena);
        objeto.AddComponent<TutorialControlesCasa>();
    }

    private void Awake()
    {
        controles = Resources.Load<Texture2D>("TutorialControles/JanelaControles");
    }

    private bool PodeAbrir()
    {
        return !GerenciadorDeEstado.Instancia.MenuAberto &&
            (DialogoUIManager.Instancia == null || !DialogoUIManager.Instancia.EstaAberto);
    }

    private void Update()
    {
        if (aberta)
        {
            if (Input.GetKeyDown(KeyCode.H) || Input.GetKeyDown(KeyCode.Escape))
                fecharPendente = true;
            return;
        }
        if (!PodeAbrir()) return;
        if ((!apresentada && !GerenciadorDeEstado.Instancia.ObterFlag("ato1_casa_resolvida")) ||
            Input.GetKeyDown(KeyCode.H))
            Abrir();
    }

    private void Abrir()
    {
        if (aberta || controles == null) return;
        apresentada = true;
        aberta = true;
        GerenciadorDeEstado.Instancia.RegistrarMenuAberto();
    }

    private void LateUpdate()
    {
        // Libera o bloqueio depois de todos os Update, evitando reutilizar Esc no menu do mundo.
        if (!fecharPendente) return;
        Fechar();
    }

    private void Fechar()
    {
        fecharPendente = false;
        if (!aberta) return;
        aberta = false;
        GerenciadorDeEstado.Instancia.RegistrarMenuFechado();
    }

    private void OnDisable() { Fechar(); }

    private void PrepararEstilos()
    {
        if (titulo != null) return;
        titulo = new GUIStyle(GUI.skin.label)
        {
            fontSize = 30,
            alignment = TextAnchor.MiddleLeft,
            fontStyle = FontStyle.Bold
        };
        titulo.normal.textColor = new Color(.90f, .85f, .71f);
        botao = new GUIStyle(GUI.skin.button)
        {
            fontSize = 20,
            alignment = TextAnchor.MiddleCenter
        };
        botao.normal.textColor = new Color(.90f, .85f, .71f);
    }

    private void OnGUI()
    {
        PrepararEstilos();
        if (!aberta)
        {
            if (!PodeAbrir()) return;
            var acesso = new Rect(Screen.width - 190, 10, 180, 34);
            if (GUI.Button(acesso, "Controles [H]", botao)) Abrir();
            return;
        }

        var matrizAnterior = GUI.matrix;
        float escala = Mathf.Min(Screen.width / 1280f, Screen.height / 720f);
        var deslocamento = new Vector3((Screen.width - 1280 * escala) / 2,
            (Screen.height - 720 * escala) / 2, 0);
        GUI.matrix = Matrix4x4.TRS(deslocamento, Quaternion.identity, Vector3.one * escala);
        var corAnterior = GUI.color;
        GUI.color = new Color(0, 0, 0, .45f);
        GUI.DrawTexture(new Rect(-deslocamento.x / escala, -deslocamento.y / escala,
            Screen.width / escala, Screen.height / escala), Texture2D.whiteTexture);
        GUI.color = new Color(.45f, .38f, .23f);
        GUI.DrawTexture(new Rect(192, 84, 896, 552), Texture2D.whiteTexture);
        GUI.color = Color.black;
        GUI.DrawTexture(new Rect(194, 86, 892, 548), Texture2D.whiteTexture);
        GUI.color = corAnterior;
        GUI.Label(new Rect(216, 99, 700, 42), "Controles", titulo);
        GUI.DrawTexture(new Rect(216, 153, 848, 424), controles, ScaleMode.ScaleToFit, true);
        if (GUI.Button(new Rect(1038, 99, 32, 32), "X", botao) ||
            GUI.Button(new Rect(520, 588, 240, 34), "Voltar ao jogo", botao))
            fecharPendente = true;
        GUI.matrix = matrizAnterior;
        GUI.color = corAnterior;
    }
}
