using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class PedidosDeAjudaApollo
{
    private static readonly Dictionary<string, (string etapa, int nivel)> pedidos =
        new Dictionary<string, (string, int)>();
    private static Scene cena;

    public static int Proximo(DefinicaoDeQuest quest)
    {
        return Mathf.Min(3, Consultados(quest) + 1);
    }

    public static int Consultados(DefinicaoDeQuest quest)
    {
        Scene visita = SceneManager.GetActiveScene();
        if (cena != visita)
        {
            pedidos.Clear();
            cena = visita;
        }
        if (pedidos.TryGetValue(quest?.Id ?? "", out var anterior) && anterior.etapa == GuiaApollo.Etapa(quest))
            return anterior.nivel;
        return 0;
    }

    public static void Confirmar(DefinicaoDeQuest quest, int pedido)
    {
        pedidos[quest?.Id ?? ""] = (GuiaApollo.Etapa(quest), pedido);
    }
}
