using System.Collections.Generic;

namespace DroidsCode.Exploracao
{
    public static class CatalogoDeAchados
    {
        // Âncoras existentes, ativas e estáveis. Posição e superfície vêm dos
        // objetos; móveis sólidos são examinados pela borda, nunca pelo centro.
        private static readonly IReadOnlyList<AchadoDeExploracao> todos =
            new List<AchadoDeExploracao>
            {
                new AchadoDeExploracao("expl_estalagem_quarto_tres", "Um lugar guardado",
                    "Interior_E08_Superior", "QuartoTresReservado", "Lip",
                    "Um quarto vazio também pode estar guardado para alguém.", "pocao_pequena", 1),
                new AchadoDeExploracao("expl_guilda_mesa_maleta", "Bagagem de quem fica",
                    "Interior_E09_Superior", "E09_Superior/Colisoes/Obstaculo_2", "Lip",
                    "Uma maleta na mesa. Ficar também dá trabalho.", "pocao_pequena", 1, true),
                new AchadoDeExploracao("expl_porao_estante_fundo", "Guardado para depois",
                    "Interior_E14_Porao", "E14_Porao/Colisoes/Obstaculo_2", "Lip",
                    "Separaram por tamanho. Até o que ainda não serve ganhou lugar.", "pocao_pequena", 1, true),
                new AchadoDeExploracao("expl_civico_mesa_circular", "Lugar para discordar",
                    "Interior_E16_Civico", "E16_Civico/Colisoes/Obstaculo_1", "Lip",
                    "Quatro cadeiras em volta da mesa. Nenhuma fica na cabeceira.", "pocao_pequena", 1, true)
            }.AsReadOnly();

        public static IReadOnlyList<AchadoDeExploracao> Todos => todos;
    }
}
