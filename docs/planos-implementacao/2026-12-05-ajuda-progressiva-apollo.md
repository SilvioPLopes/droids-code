# Ajuda progressiva do Apollo — piloto na casa de Lip

## Integração autorizada em 09/12

Branch `feature/diario-ajuda-apollo`. Para a interação física, alterar somente `GatilhoDeDialogo.cs` no gatilho repetível `CasaApolloConversa` de CasaLip e `InteragirComTerminalCasa.cs` na abertura do gerador. Antes, o gatilho devolvia a fala fixa do catálogo e o terminal não guardava abertura por visita. Os demais gatilhos usam o mesmo componente. Aceite: abertura de diálogo confirmada antes de avançar, níveis 1–3 por etapa e retorno ao estágio da porta após conclusão. Reversão por diff restrito a esses dois comportamentos. Diário, falas por missão e imagens ficam nos respectivos planos de 09/12. O estado de visita é transitório. Não gravar save ao pedir uma dica.

**Instrução para o agente que vai implementar.** Faça com que Lip possa voltar ao Apollo e pedir ajuda com **E**, pela interação que já existe na CasaLip. Cada pedido deliberado revela uma fala. A primeira aponta o que observar, a segunda explica a relação que importa e a terceira dá uma ação executável. Lip pode sair da conversa e tentar sozinho entre os pedidos. O piloto termina na saída para Ferrovale.

**Escopo e reversão.** Esta entrega cria apenas este documento. Na implementação, partir da interação de Apollo na CasaLip e do catálogo de diálogos. Antes de editar, registrar neste plano os componentes, arquivos, consumidores e valores anteriores efetivamente encontrados e como restaurá-los. Conservar introdução, puzzle, porta, recompensas e conversas de sucesso. Usar a UI de diálogo existente. Implementar e validar a casa antes de abrir outra quest.

## Matriz das falas que já existem

| Quando | Fonte atual | Como aproveitar |
|---|---|---|
| Primeira conversa | `CasaIntroApollo`: “Você mandou somar uma vez. Ele obedeceu uma vez.” Lip chega à ideia de repetir enquanto o valor for menor que cem. | Manter a apresentação e sua flag ao terminar. Ela já ensina o conceito e não consome pedido de ajuda. |
| Lip volta a falar com Apollo | O gatilho repetível `casa_apollo_conversa` diz “Por que não vamos lá fora?” depois da introdução. | Este é o ponto do piloto. A frase atual faz sentido com a porta liberada, mas antes disso pode mandar Lip para uma saída trancada. |
| Ajuda de programação | O catálogo contém `CasaPuzzleDica`, com três falas sobre começar em zero, usar `do/end` e ler erros. O terminal do gerador também possui enunciado, código inicial e dica sobre repetição. | Reaproveitar o vocabulário. Conferir os consumidores antes de mudar o catálogo. Três páginas seguidas em uma conversa contam como um único pedido. |
| Erro de Lua | `ApolloDica.Traduzir` explica erros no log do terminal. | Preservar a explicação específica. Exibir um erro ou executar código não consome uma chamada a Apollo. |
| Primeira resolução | `casa_porta_apollo`: “Foi. As duas coisas cabem.” Depois, Apollo lembra Lip do terminal de exploração. | A conversa automática de vitória tem prioridade. Na revisita, consultar a conclusão já gravada e evitar repetir a vitória. |

Fontes: [catálogo de diálogos](../../Assets/Scripts/Catalogos/CatalogoDeDialogos.cs), [catálogo de puzzles](../../Assets/Scripts/Catalogos/CatalogoDePuzzles.cs), [tradutor de erros](../../Assets/Scripts/Historia/ApolloDica.cs) e [contrato da CasaLip](../contextos/cenas/casalip.md).

## Teia de estados e falas propostas

Avaliar o estado **a cada nova interação**. A conclusão `ato1_casa_resolvida` prevalece, inclusive ao carregar um save anterior. Com a casa pendente e a flag `ato1_falou_apollo_casa` ausente, seguir a introdução original. Depois dela, usar a linha A até Lip abrir o terminal **do gerador**. A partir dessa abertura, usar B. A abertura é um sinal local proposto para este piloto; confirmar onde observá-lo. Abrir o menu geral com Esc não identifica o gerador.

| Estado do jogador | 1º pedido · observar | 2º pedido · direcionar | 3º pedido · fazer |
|---|---|---|---|
| **A · Procura onde agir.** Introdução concluída, gerador ainda não aberto nesta sessão. | “A porta pode esperar, Lip. Lembra qual máquina precisava de água?” | “Vamos até o gerador. O painel ao lado dele é onde você pode mudar o programa.” | “Chegue perto do terminal do gerador e aperte E. Procure a linha que começa com `nivel_agua`.” |
| **B · Já encontrou o gerador.** Puzzle pendente, incluindo tentativa parcial, erro ou retorno sem executar. | “Se você mandar somar dez uma vez, quantas vezes o gerador vai somar?” | “Comece no zero. Enquanto o nível estiver abaixo de cem, some dez. Em Lua, quem repete esse passo é o `while`.” | “No terminal do gerador, deixe o programa assim e clique em Executar.” Mostrar o código abaixo, preservando as quebras de linha. |
| **C · Casa resolvida.** Inclui revisita e conclusão por qualquer solução aceita. | “Por que não vamos lá fora?” | “O gerador já fez a parte dele, Lip. A porta da casa está liberada.” | “Ande até a saída da casa e atravesse a porta. Ela leva a Ferrovale.” |

Código que acompanha a terceira fala de B, igual à solução educativa do catálogo:

```lua
nivel_agua = 0
while nivel_agua < 100 do
  nivel_agua = nivel_agua + 10
end
```

**Contagem.** Cada linha começa no nível 1. Avançar somente quando a primeira página da dica realmente abrir. Fechar a caixa, avançar o texto, manter E pressionado ou tentar conversar com menu ocupado não avança o nível. O quarto pedido repete a terceira dica. Mudar de A para B ou de B para C reinicia a sequência. Uma execução com erro mantém B e o nível já alcançado. Não afirmar que o jogador chegou a dez: o valor depende do código que ele escreveu. Para o piloto, manter contadores locais à visita; ao iniciar ou carregar uma partida, zerá-los e recalcular o estado pelas flags disponíveis. Sem mudança de formato de save.

## Aceite do piloto

- [ ] Começar uma nova partida, terminar a introdução e pedir ajuda quatro vezes junto ao Apollo. Observar A1, A2, A3 e A3 em quatro conversas distintas.
- [ ] Abrir o gerador entre dois pedidos, voltar ao Apollo e receber B1. Executar um código parcial ou com erro; o próximo pedido continua a sequência de B. Confirmar que o log do terminal ainda explica o erro.
- [ ] Seguir B3 no terminal até a porta abrir. Conferir legibilidade do código, conversa de sucesso única e C1 na próxima interação. Resolver sem pedir ajuda também deve liberar a porta.
- [ ] Reentrar com a casa resolvida, inclusive via save de teste protegido: Apollo orienta a saída, sem reabrir o puzzle nem premiar de novo. Registrar versão, sequência testada e resultado. Reservar avaliação de clareza para uma partida real.

## Molde para as próximas quests

Após validar a casa, partir de [Missões da wiki](../wiki/Missoes.md). Para cada etapa, copiar **uma linha por decisão diferente do jogador**. Preencher: quest e objetivo → cena/NPC → flag real e evento que a altera → fala atual e consumidor → três dicas → ação que demonstra avanço → estado seguinte. Incluir caminho por erro ou desistência, conclusão antecipada e revisita. Se duas etapas puderem estar ativas ao mesmo tempo, declarar qual objetivo Apollo está ajudando antes de escrever as falas. Vincular cada linha ao código ou à cena que sustenta a condição.

**Próximo passo:** o agente implementador deve localizar no prefab ou na cena os dois gatilhos de Apollo e o evento de abertura do gerador, registrar os alvos e executar o piloto A–C. A etapa atual entregou especificação e falas propostas; a funcionalidade e o teste em jogo ficam com a implementação.

## Resultado da integração em 10/12

A interação repetível da casa e a conversa do diário consultam o mesmo contador por etapa e visita. O diário reaproveita a entrada provisória de Opções. Ver [matriz de falas](2026-12-09-matriz-falas-apollo.md), [diário](2026-12-09-diario-apollo.md) e [tutorial](2026-12-09-tutorial-controles.md).

A compilação C# com as referências do Editor passou. Uma leitura da montagem compilada confirmou 18 missões, 31 objetivos com entradas e 80 conjuntos de três falas. Um teste isolado do contador confirmou 1, 2, 3, 3 e reinício por mudança de etapa ou cena. A inspeção do prefab confirmou o botão de Opções e o gatilho de conversa repetível foi localizado na CasaLip. Os cartões foram inspecionados como PNG. A validação em Play e no navegador, incluindo foco, legibilidade e sobreposição, segue pendente. O Editor estava fechado durante essas verificações. Nenhum save foi usado e nenhum backup de save foi necessário.
