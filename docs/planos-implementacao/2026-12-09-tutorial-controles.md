# Tutorial de controles na CasaLip

Escopo autorizado: novo componente TutorialControlesCasa em Assets/Scripts/Scripting, imagens em Assets/Resources/TutorialControles e respectivos metadados. Antes da alteração, a cena utiliza seus próprios Canvas, incluindo referência 1920 × 1080. Não há componente TutorialControlesCasa. A resolução renderizada e o zoom atuais da Game View não foram aferidos. Referência desejada: cartão legível no canto superior direito durante a exploração e dica menor durante falas, sem interceptar cliques. Conferir em 960 × 540 e 1280 × 720.

Depende de PlayerMovement, GatilhoDeDialogo, DialogoUIManager e GerenciadorDeEstado. Aceite: indicar movimento, interação, avanço de fala e caminho ao diário, ocultar nas escolhas e menus e permitir dispensar sem mexer no save. Reversão: remover somente os novos arquivos e seus metadados.

Implementado com dois cartões PNG. Inspeção das imagens confirmou legendas de movimento, interação, diário, avanço de diálogo e ocultação. Aguardando comparação na Game View nas resoluções acima.

Revisão visual: substituir somente Exploracao.png e Dialogo.png. Os cartões anteriores usavam listas de texto. Manter os GUIDs e o comportamento do tutorial. Aceite: reconhecer a posição de WASD, a alternativa das setas, a sequência Esc e J e o avanço da conversa. Reversão: recuperar os dois PNG do commit a7aa9c2.

Transparência dos cartões: antes, o componente desenhava as texturas opacas com GUI.DrawTexture. Aplicar 55% de opacidade ao azul escuro apenas durante a exibição, mantendo o desenho original. Escopo: TutorialControlesCasa e um shader dedicado em Resources/TutorialControles. Reversão: restaurar a chamada de desenho anterior e remover o shader e seu meta. A composição real na CasaLip permanece pendente de validação visual.
