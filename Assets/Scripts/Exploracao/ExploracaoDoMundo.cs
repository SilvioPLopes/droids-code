using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace DroidsCode.Exploracao
{
    /// <summary>Inspeção opcional em F; não escreve na cena nem participa da tecla E.</summary>
    [DisallowMultipleComponent]
    public sealed class ExploracaoDoMundo : MonoBehaviour
    {
        private sealed class Vinculo
        {
            public AchadoDeExploracao Achado;
            public Collider2D AreaExistente;
        }

        private readonly List<Vinculo> pontos = new List<Vinculo>();
        private readonly RecompensaDeExploracao recompensa = new RecompensaDeExploracao();
        private CircleCollider2D jogador;
        private Vinculo proximo;
        private GUIStyle estilo;
        private int frameDoFechamento = -1;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void Preparar()
        {
            SceneManager.sceneLoaded -= AoCarregarCena;
            SceneManager.sceneLoaded += AoCarregarCena;
        }

        private static void AoCarregarCena(Scene cena, LoadSceneMode modo)
        {
            bool possuiPonto = false;
            foreach (var achado in CatalogoDeAchados.Todos)
                if (achado.Cena == cena.name) { possuiPonto = true; break; }
            if (!possuiPonto) return;
            foreach (var raiz in cena.GetRootGameObjects())
                if (raiz.GetComponent<ExploracaoDoMundo>() != null) return;
            var objeto = new GameObject("Exploração opcional");
            SceneManager.MoveGameObjectToScene(objeto, cena);
            objeto.AddComponent<ExploracaoDoMundo>();
        }

        private void Awake()
        {
            foreach (var achado in CatalogoDeAchados.Todos)
            {
                if (achado.Cena != gameObject.scene.name) continue;
                var alvo = ResolverAncora(gameObject.scene, achado.CaminhoDaAncora);
                var area = alvo != null ? alvo.GetComponent<Collider2D>() : null;
                if (achado.ExaminarPelaBorda && (!(area is BoxCollider2D) || area.isTrigger)) area = null;
                if (!achado.ExaminarPelaBorda && !(area is CircleCollider2D)) area = null;
                if (area != null) pontos.Add(new Vinculo { Achado = achado, AreaExistente = area });
                else Debug.LogWarning("Exploração: âncora única com área existente indisponível: " + achado.Id);
            }
        }

        private static Transform ResolverAncora(Scene cena, string caminho)
        {
            Transform encontrado = null;
            string[] partes = caminho.Split(new[] { '/' }, 2);
            foreach (var raiz in cena.GetRootGameObjects())
            {
                if (raiz.name != partes[0]) continue;
                var candidato = partes.Length == 1 ? raiz.transform : raiz.transform.Find(partes[1]);
                if (candidato == null) continue;
                if (encontrado != null) return null; // Ambiguidade não escolhe alvo arbitrário.
                encontrado = candidato;
            }
            return encontrado;
        }

        private bool PodeExaminar()
        {
            var dialogo = DialogoUIManager.Instancia;
            return SceneManager.GetActiveScene() == gameObject.scene &&
                !GerenciadorDeEstado.Instancia.MenuAberto && dialogo != null &&
                !dialogo.EstaAberto && dialogo.painel != null && dialogo.textoFala != null;
        }

        private void LateUpdate()
        {
            AtualizarProximo();
            // Todos os Update de diálogo/terminal/NPC já tiveram prioridade.
            if (proximo != null && Input.GetKeyDown(KeyCode.F)) TentarExaminar(proximo.Achado.Id);
        }

        private void AtualizarProximo()
        {
            proximo = null;
            if (!PodeExaminar() || frameDoFechamento == Time.frameCount) return;
            if (jogador == null)
                jogador = GameObject.FindGameObjectWithTag("Player")?.GetComponent<CircleCollider2D>();
            if (jogador == null || !jogador.enabled || jogador.gameObject.scene != gameObject.scene) return;
            float menor = float.PositiveInfinity;
            foreach (var ponto in pontos)
            {
                var area = ponto.AreaExistente;
                if (area == null || !area.enabled || !area.gameObject.activeInHierarchy) continue;
                Vector2 corpo = jogador.transform.TransformPoint(jogador.offset);
                float distancia;
                bool perto;
                if (ponto.Achado.ExaminarPelaBorda)
                {
                    // O móvel já é sólido: mede sua superfície sem mudar forma ou posição.
                    Vector2 superficie = area.ClosestPoint(corpo);
                    distancia = (superficie - corpo).sqrMagnitude;
                    perto = AlcanceDeExploracao.AlcancaSuperficie(distancia, RaioNoMundo(jogador));
                }
                else
                {
                    var circulo = (CircleCollider2D)area;
                    Vector2 centro = circulo.transform.TransformPoint(circulo.offset);
                    distancia = (centro - corpo).sqrMagnitude;
                    float alcance = RaioNoMundo(circulo) + RaioNoMundo(jogador);
                    perto = distancia <= alcance * alcance;
                }
                if (perto && distancia < menor)
                { proximo = ponto; menor = distancia; }
            }
        }

        /// <summary>Mesmo caminho do input F; abre exame, sem conceder ou gravar automaticamente.</summary>
        public bool TentarExaminar(string idAchado)
        {
            AtualizarProximo();
            return proximo != null && proximo.Achado.Id == idAchado && Examinar(proximo.Achado);
        }

        private static float RaioNoMundo(CircleCollider2D area)
        {
            var escala = area.transform.lossyScale;
            return area.radius * Mathf.Max(Mathf.Abs(escala.x), Mathf.Abs(escala.y));
        }

        private bool Examinar(AchadoDeExploracao achado)
        {
            var painel = DialogoUIManager.Instancia;
            var relato = new[] { new FalaDeDialogo { falante = achado.Falante, texto = achado.Relato } };
            if (GerenciadorDeEstado.Instancia.ObterFlag(achado.FlagDeColeta))
            {
                return painel.Mostrar(relato, () => { if (this != null) frameDoFechamento = Time.frameCount; });
            }
            // Sem infraestrutura de escolhas, não oferecer uma coleta impossível de confirmar.
            if (painel.painelDeEscolhas == null || painel.prefabBotaoEscolha == null) return false;
            var recolher = new EscolhaDeDialogo { texto = "Recolher achado: Poção Pequena ×1" };
            var observar = new EscolhaDeDialogo { texto = "Só observar" };
            return painel.Mostrar(relato, new[] { recolher, observar }, escolha =>
            {
                if (this == null) return;
                frameDoFechamento = Time.frameCount;
                if (!ReferenceEquals(escolha, recolher) || jogador == null ||
                    SceneManager.GetActiveScene() != gameObject.scene) return;
                var contexto = new EstadoDeExploracaoUnity(GerenciadorDeEstado.Instancia,
                    gameObject.scene.name, jogador.transform.position);
                var resultado = recompensa.Recolher(achado, contexto);
                string mensagem = resultado == ResultadoDaColeta.Coletado
                    ? "Poção Pequena ×1 guardada na Bag. Descoberta salva."
                    : resultado == ResultadoDaColeta.JaColetado
                        ? "Este achado já foi recolhido."
                        : "Não foi possível guardar o achado. Seu inventário foi preservado; tente novamente.";
                painel.Mostrar(new[] { new FalaDeDialogo { falante = "", texto = mensagem } },
                    () => { if (this != null) frameDoFechamento = Time.frameCount; });
            });
        }

        private void OnGUI()
        {
            if (proximo == null || !PodeExaminar()) return;
            if (estilo == null)
                estilo = new GUIStyle(GUI.skin.label)
                { alignment = TextAnchor.MiddleCenter, fontSize = 22, fontStyle = FontStyle.Bold };
            string verbo = GerenciadorDeEstado.Instancia.ObterFlag(proximo.Achado.FlagDeColeta) ? "Reler" : "Examinar";
            string texto = "F — " + verbo + ": " + proximo.Achado.Titulo;
            float largura = Mathf.Min(680, Screen.width - 24);
            var area = new Rect((Screen.width - largura) / 2, Screen.height - 92, largura, 64);
            estilo.normal.textColor = Color.black;
            GUI.Label(new Rect(area.x + 1, area.y + 1, area.width, area.height), texto, estilo);
            estilo.normal.textColor = new Color(.98f, .94f, .78f);
            GUI.Label(area, texto, estilo);
        }
    }
}
