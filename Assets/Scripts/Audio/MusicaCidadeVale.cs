using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>Trilhas de menu, cidade/interiores, vale e batalha em uma única fonte.</summary>
[DisallowMultipleComponent]
[RequireComponent(typeof(AudioSource))]
public sealed class MusicaCidadeVale : MonoBehaviour
{
    private const string CaminhoDaCidade = "Audio/Cidade_LuzesDeFerrovale";
    private const string CaminhoDoVale = "Audio/Vale_EcosDeSucata";
    private const string CaminhoDaBatalha = "Audio/Batalha_PulsoDePerigo";
    private const string CaminhoDoMenu = "Audio/Menu_PrimeiraLuz";
    private static MusicaCidadeVale instancia;

    [SerializeField, Range(0f, 1f)] private float volumeDaMusica = 0.12f;
    [SerializeField, Min(0.01f)] private float duracaoDoFade = 1.2f;

    private AudioSource fonte;
    private AudioClip faixaDaCidade;
    private AudioClip faixaDoVale;
    private AudioClip faixaDaBatalha;
    private AudioClip faixaDoMenu;
    private AudioClip faixaDesejada;
    private bool inicioPendente;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Preparar()
    {
        if (instancia != null) return;
        new GameObject("Musica Cidade Vale").AddComponent<MusicaCidadeVale>();
    }

    private void Awake()
    {
        if (instancia != null && instancia != this)
        {
            Destroy(gameObject);
            return;
        }

        instancia = this;
        DontDestroyOnLoad(gameObject);
        fonte = GetComponent<AudioSource>();
        fonte.playOnAwake = false;
        fonte.loop = true;
        fonte.spatialBlend = 0f;
        fonte.volume = 0f;
        SceneManager.activeSceneChanged += AoMudarCena;
        SceneManager.sceneLoaded += AoCarregarCena;
    }

    private void Start()
    {
        AtualizarCena();
    }

    private void AoMudarCena(Scene anterior, Scene atual)
    {
        AtualizarCena();
    }

    private void AoCarregarCena(Scene cena, LoadSceneMode modo)
    {
        AtualizarCena();
    }

    private void AtualizarCena()
    {
        string nome = SceneManager.GetActiveScene().name;
        if (nome == "MainMenu")
            faixaDesejada = CarregarFaixa(ref faixaDoMenu, CaminhoDoMenu);
        else if (nome == "City" || nome == "CasaLip" || nome.StartsWith("Interior_", System.StringComparison.Ordinal))
            faixaDesejada = CarregarFaixa(ref faixaDaCidade, CaminhoDaCidade);
        else if (nome == "Game")
            faixaDesejada = CarregarFaixa(ref faixaDoVale, CaminhoDoVale);
        else if (nome == "Battle")
            faixaDesejada = CarregarFaixa(ref faixaDaBatalha, CaminhoDaBatalha);
        else
            faixaDesejada = null;
    }

    private AudioClip CarregarFaixa(ref AudioClip faixa, string caminho)
    {
        if (faixa == null)
        {
            faixa = Resources.Load<AudioClip>(caminho);
            if (faixa == null)
                Debug.LogWarning("Trilha não encontrada em Resources/" + caminho, this);
        }
        return faixa;
    }

    private void TentarIniciar()
    {
        if (!inicioPendente || AudioListener.pause) return;
        fonte.Play();
        inicioPendente = false;
    }

    private void Update()
    {
        if (AudioListener.pause) return;
        bool trocar = fonte.clip != faixaDesejada;
        float alvo = trocar || faixaDesejada == null ? 0f : volumeDaMusica;
        float passo = Time.unscaledDeltaTime * Mathf.Max(0.12f, volumeDaMusica) / Mathf.Max(0.01f, duracaoDoFade);
        fonte.volume = Mathf.MoveTowards(fonte.volume, alvo, passo);

        // Baixa antes de trocar; nunca toca as duas faixas ao mesmo tempo.
        if (trocar && fonte.volume == 0f)
        {
            fonte.Stop();
            fonte.clip = faixaDesejada;
            inicioPendente = faixaDesejada != null;
        }
        TentarIniciar();
    }

    private void OnDestroy()
    {
        if (instancia != this) return;
        SceneManager.activeSceneChanged -= AoMudarCena;
        SceneManager.sceneLoaded -= AoCarregarCena;
        instancia = null;
    }
}
