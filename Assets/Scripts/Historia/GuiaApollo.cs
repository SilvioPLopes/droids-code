using System.Collections.Generic;
using DroidsCode.Casa;
using DroidsCode.DroidCore;
using DroidsCode.Combat;
using UnityEngine;
using UnityEngine.SceneManagement;

public static partial class GuiaApollo
{
    private static readonly Dictionary<string, Dictionary<string, string>> Objetivos =
        new Dictionary<string, Dictionary<string, string>>
    {
        [CatalogoDeQuests.IdPrincipalDescobrirAgua] = new Dictionary<string, string>
        {
            [CatalogoDeNpcs.IdDara] = "ato1_falou_dara",
            [CatalogoDeNpcs.IdHomemDaFila] = "ato1_falou_fila",
            [CatalogoDeNpcs.IdTacio] = "ato1_falou_tacio",
        },
        [CatalogoDeQuests.IdPrincipalAEstacao] = new Dictionary<string, string>
        {
            ["ato1_faccao_escolhida"] = "ato1_faccao_escolhida",
            [CatalogoDePuzzles.IdPainelDeEnergia] = "ato1_puzzle_energia",
            [CatalogoDeInimigos.IdDroidDoIvo] = "ato1_sessao6",
        },
        [CatalogoDeQuests.IdPrincipalONomeNaLista] = new Dictionary<string, string>
        {
            ["ato1_agua_voltou"] = "ato1_agua_voltou",
            [CatalogoDeNpcs.IdNadir] = "ato1_ouviu_nadir",
            ["ato1_cidade_respondeu"] = "ato1_cidade_respondeu",
            ["ato1_concluido"] = "ato1_concluido",
        },
        [CatalogoDeQuests.IdAguaParaDara] = new Dictionary<string, string>
        {
            [CatalogoDeItens.IdFiltroDeAgua] = "filtro_bancada",
        },
        [CatalogoDeQuests.IdATerceiraParte] = new Dictionary<string, string>
        {
            [CatalogoDeItens.IdSucataLimpa] = "sucata4",
            [CatalogoDeNpcs.IdDara] = "dara_terco",
        },
        [CatalogoDeQuests.IdCobreDoTacio] = new Dictionary<string, string>
        {
            [CatalogoDeItens.IdFioDeCobre] = "cobre5",
        },
        [CatalogoDeQuests.IdDezoitoQuilometros] = new Dictionary<string, string>
        {
            [CatalogoDeItens.IdFioDeCobre] = "cobre10",
            [CatalogoDePuzzles.IdContadorDeSucata] = "rolo",
        },
        [CatalogoDeQuests.IdAPernaDoApollo] = new Dictionary<string, string>
        {
            [CatalogoDeItens.IdPecaDaPernaDoApollo] = "servo",
            [CatalogoDeItens.IdSucataLimpa] = "sucata3",
            [CatalogoDeNpcs.IdFerreiro] = "quirino",
        },
        [CatalogoDeQuests.IdLimpezaDaBorda] = new Dictionary<string, string>
        {
            [CatalogoDeInimigos.IdSucataDeCaptura] = "borda3",
        },
        [CatalogoDeQuests.IdAPecaDoPipo] = new Dictionary<string, string>
        {
            [CatalogoDeNpcs.IdCriancaDaRua] = "pipo",
        },
        [CatalogoDeQuests.IdOQueTinhaAntes] = new Dictionary<string, string>
        {
            ["ato1_cratera_verdade"] = "ato1_cratera_verdade",
        },
        [CatalogoDeQuests.IdOQuartoVago] = new Dictionary<string, string>
        {
            [CatalogoDePuzzles.IdBombaDeReserva] = "bomba",
        },
        [CatalogoDeQuests.IdTodaTerca] = new Dictionary<string, string>
        {
            [CatalogoDePuzzles.IdCalibragemDoBraco] = "calibrar",
        },
        [CatalogoDeQuests.IdOQueASulaVendeu] = new Dictionary<string, string>
        {
            [CatalogoDeNpcs.IdVendedoraDePecas] = "sula",
        },
        [CatalogoDeQuests.IdGuildaIniciacao] = new Dictionary<string, string>
        {
            [CatalogoDeItens.IdSucataLimpa] = "sucata5",
        },
        [CatalogoDeQuests.IdGuildaCacada] = new Dictionary<string, string>
        {
            [CatalogoDeInimigos.IdDroidSelvagem] = "selvagem5",
            [CatalogoDeItens.IdFioDeCobre] = "cobre3",
        },
        [CatalogoDeQuests.IdGuildaOAlfa] = new Dictionary<string, string>
        {
            [CatalogoDeInimigos.IdDroidSelvagemAlfa] = "alfa",
            [CatalogoDeItens.IdSensorOptico] = "sensor",
        },
        [CatalogoDeQuests.IdGuildaOQueAGuildaSabe] = new Dictionary<string, string>
        {
            [CatalogoDeNpcs.IdMestraDaGuilda] = "bruna",
        },
    };

    private static readonly Dictionary<string, string> Puzzles = new Dictionary<string, string>
    {
        ["casa_codigo"] = CatalogoDePuzzles.IdAguaDaCasa,
        ["ato1_puzzle_energia"] = CatalogoDePuzzles.IdPainelDeEnergia,
        ["filtro_bancada"] = CatalogoDePuzzles.IdFiltroDeAgua,
        ["rolo"] = CatalogoDePuzzles.IdContadorDeSucata,
        ["bomba"] = CatalogoDePuzzles.IdBombaDeReserva,
        ["calibrar"] = CatalogoDePuzzles.IdCalibragemDoBraco,
    };

    public static string Etapa(DefinicaoDeQuest quest)
    {
        return (quest == null ? "historia" : quest.Id) + "/" + Chave(quest);
    }

    public static string Falar(DefinicaoDeQuest quest, int pedido)
    {
        string chave = Chave(quest);
        int nivel = Mathf.Clamp(pedido, 1, 3);
        string fala = Falas[chave][nivel - 1];
        if (quest != null)
            fala = string.Format(fala, CatalogoDeNpcs.NomeDe(quest.NpcQueOferece), quest.Titulo);
        if (nivel == 3 && Puzzles.TryGetValue(chave, out string puzzle))
            fala += "\n" + CatalogoDePuzzles.Obter(puzzle).Solucao;
        return fala;
    }

    private static bool Flag(string chave) => GerenciadorDeEstado.Instancia.ObterFlag(chave);

    private static string Chave(DefinicaoDeQuest quest)
    {
        if (quest == null)
        {
            if (SceneManager.GetActiveScene().name != "CasaLip") return Historia();
            if (Flag("ato1_casa_resolvida")) return "casa_saida";
            if (!Flag("ato1_falou_apollo_casa")) return "casa_intro";
            return InteragirComTerminalCasa.GeradorVisitado ? "casa_codigo" : "casa_busca";
        }
        if (!GerenciadorDeQuests.EstaAtiva(quest.Id))
        {
            if (GerenciadorDeQuests.EstaConcluida(quest.Id))
                return quest.Repetivel && GerenciadorDeQuests.PodeSerOferecida(quest.Id) ? "repetir" : "concluida";
            if (!GerenciadorDeQuests.PodeSerOferecida(quest.Id)) return "bloqueada";
            return quest.AceitaAutomaticamente ? "automatica" : "oferta";
        }
        for (int i = 0; i < quest.Objetivos.Count; i++)
        {
            if (GerenciadorDeQuests.ObjetivoCompleto(quest, i)) continue;
            if (!Objetivos.TryGetValue(quest.Id, out var mapa) ||
                !mapa.TryGetValue(quest.Objetivos[i].Alvo, out var chave)) return "objetivo";
            if (chave == "ato1_cratera_verdade") return PrimeiraPendente(Marcas) ?? chave;
            if (chave == "filtro_bancada" && Flag("ato1_filtro_recolhido")) return "filtro_ausente";
            if (chave == "filtro_bancada" && Flag("ato1_filtro_pronto")) return "filtro_recolher";
            if (chave == "calibrar" && Flag("ato1_calibragem_feita")) return "calibragem_registro";
            if (chave == "ato1_faccao_escolhida") return PrimeiraPendente(Portao) ?? chave;
            if (chave == "ato1_puzzle_energia" && !Flag("ato1_modulo_recebido")) return RotaDaFaccao();
            if (chave == "ato1_puzzle_energia" && !Flag("ato1_leu_painel")) return "ato1_leu_painel";
            if (chave == "ato1_sessao6") return PrimeiraPendente(Estacao) ?? chave;
            if (chave == "ato1_agua_voltou") return PrimeiraPendente(Retorno) ?? chave;
            if (chave == "ato1_ouviu_nadir" || chave == "ato1_cidade_respondeu" || chave == "ato1_concluido")
                return PrimeiraPendente(Partida) ?? chave;
            return chave;
        }
        return "entrega";
    }

    private static readonly string[] Investigacao = { "ato1_falou_dara", "ato1_falou_fila", "ato1_falou_tacio" };
    private static readonly string[] Portao = { "ato1_apollo_conclusao", "ato1_sino", "ato1_apollo_recusou",
        "ato1_apollo_explicou", "ato1_sessao3", "ato1_segunda_sucata_vencida", "ato1_apos_primeiro_combate",
        "ato1_faccao_escolhida" };
    private static readonly string[] Estacao = { "ato1_leu_painel", "ato1_puzzle_energia", "ato1_viu_unidade",
        "ato1_examinou_unidade", "ato1_ivo_reconheceu", "ato1_ivo_celia", "ato1_ivo_confessou", "ato1_sessao6" };
    private static readonly string[] Retorno = { "ato1_preco_pago", "ato1_ivo_resolvido", "ato1_caderno_2060", "ato1_agua_voltou" };
    private static readonly string[] Partida = { "ato1_perna_reparada", "ato1_nadir", "ato1_ouviu_nadir", "ato1_assembleia",
        "ato1_dara_falou_assembleia", "ato1_cidade_respondeu", "ato1_conversa_noturna", "ato1_mochila_pronta",
        "ato1_cantil_recebido", "ato1_concluido" };
    private static readonly string[] Marcas = { "ato1_marca_placa", "ato1_marca_degrau", "ato1_cratera_verdade" };

    private static string PrimeiraPendente(string[] flags)
    {
        foreach (string chave in flags)
            if (!Flag(chave)) return chave;
        return null;
    }

    private static string Historia()
    {
        if (Flag("ato1_concluido"))
            return GerenciadorDeQuests.PodeEntregar(CatalogoDeQuests.IdPrincipalONomeNaLista) ? "partida_entrega" : "fim";
        if (Flag("ato1_agua_voltou"))
        {
            if (GerenciadorDeQuests.PodeEntregar(CatalogoDeQuests.IdPrincipalAEstacao)) return "estacao_entrega";
            return PrimeiraPendente(Partida) ?? "fim";
        }
        if (Flag("ato1_sessao6")) return PrimeiraPendente(Retorno) ?? "ato1_agua_voltou";
        if (Flag("ato1_modulo_recebido")) return PrimeiraPendente(Estacao) ?? "ato1_sessao6";
        if (Flag("ato1_faccao_escolhida")) return RotaDaFaccao();
        if (GerenciadorDeQuests.PodeEntregar(CatalogoDeQuests.IdPrincipalDescobrirAgua)) return "investigar_entrega";
        if (!GerenciadorDeQuests.EstaConcluida(CatalogoDeQuests.IdPrincipalDescobrirAgua))
        {
            string testemunha = PrimeiraPendente(Investigacao);
            if (testemunha != null) return testemunha;
        }
        return PrimeiraPendente(Portao) ?? "ato1_faccao_escolhida";
    }

    private static string RotaDaFaccao()
    {
        if (!Flag("ato1_chegou_cratera")) return "ato1_chegou_cratera";
        if (Flag("ato1_faccao_ferro"))
        {
            if (!Flag("ato1_prova_rasha_vencida")) return "ato1_prova_rasha_vencida";
            if (!Flag("ato1_continuou_luta")) return "ato1_continuou_luta";
            return "modulo_ferro";
        }
        if (Flag("ato1_faccao_lotus")) return "modulo_lotus";
        return Flag("ato1_faccao_desgarrado") ? "modulo_livre" : "ato1_faccao_escolhida";
    }
}
