# Matriz de ajuda do Apollo

Escopo autorizado: catálogo novo `Assets/Scripts/Historia/GuiaApollo*.cs`, respectivos metadados e este plano. Antes: falas do piloto especificadas, sem catálogo integrado de ajuda por objetivo. Reversão: remover apenas estes acréscimos junto da integração correspondente. Dependências de leitura: GerenciadorDeQuests, GerenciadorDeEstado, catálogo de puzzles e indicador de abertura do gerador da casa. Nenhum save será gravado pelo guia.

Aceite: três falas por decisão, com observação, direção e ação, progressão sem revelar estados bloqueados, cobertura das 18 missões incluindo repetíveis, campanha e objetivos registrados no catálogo. Validação mínima: confronto de identificadores, quantidades e ordem com a wiki local, roteiro 100% e catálogo executável. Teste visual e interação real são verificações separadas.

## Condições das missões

A ordem dos objetivos acompanha o catálogo. Apollo escolhe o primeiro objetivo incompleto da missão selecionada. Coletas leem o inventário, objetivos de história leem a flag e os demais leem o contador. Antes do aceite, o pré-requisito decide entre bloqueada e oferta. Depois dos objetivos vem a entrega, seguida por conclusão ou nova oferta nas repetíveis Cobre é moeda e Limpeza da borda. A ação de entregar grava a chave de missão concluída mesmo quando não há flag adicional.

| Missão | Flag da oferta | Alvo, quantidade e linha das falas | Flag adicional de entrega |
|---|---|---|---|
| A cota cortada | `ato1_casa_resolvida` | Conversar CatalogoDeNpcs.IdDara x1 → ato1_falou_dara<br>Conversar CatalogoDeNpcs.IdHomemDaFila x1 → ato1_falou_fila<br>Conversar CatalogoDeNpcs.IdTacio x1 → ato1_falou_tacio | ato1_sessao2 |
| A estação de captação | `ato1_sessao3` | AlcancarFlag ato1_faccao_escolhida x1 → ato1_faccao_escolhida<br>ResolverPuzzle CatalogoDePuzzles.IdPainelDeEnergia x1 → ato1_puzzle_energia<br>Derrotar CatalogoDeInimigos.IdDroidDoIvo x1 → ato1_sessao6 | ato1_sessao6 |
| O nome na lista | `ato1_sessao6` | AlcancarFlag ato1_agua_voltou x1 → ato1_agua_voltou<br>Conversar CatalogoDeNpcs.IdNadir x1 → ato1_ouviu_nadir<br>AlcancarFlag ato1_cidade_respondeu x1 → ato1_cidade_respondeu<br>AlcancarFlag ato1_concluido x1 → ato1_concluido | — |
| Um filtro para a Dara | `ato1_falou_dara` | Coletar CatalogoDeItens.IdFiltroDeAgua x1 → filtro_bancada | quest_dara_filtro_ok |
| A terceira parte | `quest_dara_filtro_ok` | Coletar CatalogoDeItens.IdSucataLimpa x4 → sucata4<br>Conversar CatalogoDeNpcs.IdDara x1 → dara_terco | quest_dara_terceira_ok |
| Cobre é moeda | `ato1_falou_tacio` | Coletar CatalogoDeItens.IdFioDeCobre x5 → cobre5 | quest_tacio_cobre_ok |
| Dezoito quilômetros | `quest_tacio_cobre_ok` | Coletar CatalogoDeItens.IdFioDeCobre x10 → cobre10<br>ResolverPuzzle CatalogoDePuzzles.IdContadorDeSucata x1 → rolo | quest_tacio_linha_ok |
| A perna do Apollo | `ato1_agua_voltou` | Coletar CatalogoDeItens.IdPecaDaPernaDoApollo x1 → servo<br>Coletar CatalogoDeItens.IdSucataLimpa x3 → sucata3<br>Conversar CatalogoDeNpcs.IdFerreiro x1 → quirino | quest_apollo_perna_ok |
| Limpeza da borda | `ato1_sessao3` | Derrotar CatalogoDeInimigos.IdSucataDeCaptura x3 → borda3 | quest_limpeza_borda_ok |
| A peça que o Pipo viu | `ato1_sessao2` | Conversar CatalogoDeNpcs.IdCriancaDaRua x1 → pipo | quest_pipo_ok |
| O que tinha antes da Cratera | `ato1_faccao_escolhida` | AlcancarFlag ato1_cratera_verdade x1 → ato1_cratera_verdade | quest_onofre_ok |
| O quarto que não está quebrado | `ato1_sessao3` | ResolverPuzzle CatalogoDePuzzles.IdBombaDeReserva x1 → bomba | quest_nilce_ok |
| Toda terça | `ato1_sessao6` | ResolverPuzzle CatalogoDePuzzles.IdCalibragemDoBraco x1 → calibrar | quest_ivo_terca_ok |
| O que a Sula vendeu | `ato1_nadir` | Conversar CatalogoDeNpcs.IdVendedoraDePecas x1 → sula | quest_sula_ok |
| Guilda I — Ferro velho e gente velha | `ato1_sessao2` | Coletar CatalogoDeItens.IdSucataLimpa x5 → sucata5 | guilda_membro |
| Guilda II — O que anda na Cratera | `guilda_membro` | Derrotar CatalogoDeInimigos.IdDroidSelvagem x5 → selvagem5<br>Coletar CatalogoDeItens.IdFioDeCobre x3 → cobre3 | guilda_cacada_ok |
| Guilda III — O Alfa | `guilda_cacada_ok` | Derrotar CatalogoDeInimigos.IdDroidSelvagemAlfa x1 → alfa<br>Coletar CatalogoDeItens.IdSensorOptico x1 → sensor | guilda_alfa_ok |
| Guilda IV — O que a Guilda sabe | `guilda_alfa_ok` | Conversar CatalogoDeNpcs.IdMestraDaGuilda x1 → bruna | guilda_verdade_ok |

## Três falas por etapa

As chaves ato1 indicam a próxima flag a obter. Em CasaLip a introdução leva à procura do gerador, a abertura do terminal muda a orientação para o programa e a resolução libera a saída. Na Cratera, a escolha da facção seleciona apenas a própria variante de módulo. Em cada terminal, a terceira fala inclui também a solução atual de CatalogoDePuzzles. Nas falas comuns, {0} representa o NPC do catálogo e {1} o título da missão.

| Estado | Primeiro pedido | Segundo pedido | Terceiro pedido |
|---|---|---|---|
| `automatica` | Esse assunto já chegou até nós. | Ele entra no diário ao avançar a história. | Confira as missões principais no diário depois de concluir a conversa. |
| `filtro_ausente` | Já pegamos o filtro na oficina. | Confira a mochila antes de voltar à Dara. | A entrega exige um Filtro de Água na mochila. A retirada com Quirino acontece uma vez. |
| `calibragem_registro` | A bomba já está calibrada. | Veja se o diário registrou o serviço. | Compare Toda terça no diário com o terminal da bomba dois. Se o objetivo continua pendente, a calibração já foi registrada no cenário. |
| `ato1_examinou_unidade` | Essa unidade ainda guarda alguma coisa. | Veja o painel da própria unidade de manutenção. | Interaja de novo com a Unidade de manutenção para ler o painel. |
| `casa_intro` | Ainda estou aqui, Lip. | Chegue perto de mim para conversarmos. | Fique ao meu lado e aperte E. Termine a conversa. |
| `casa_busca` | A porta pode esperar, Lip. Lembra qual máquina precisava de água? | O painel ao lado do gerador deixa você mudar o programa. | Chegue perto do terminal do gerador e aperte E. Procure nivel_agua. |
| `casa_codigo` | Somar dez uma vez dá conta de encher o tanque? | Comece em zero. Enquanto o nível estiver abaixo de cem, some dez usando while. | No terminal do gerador, execute: |
| `casa_saida` | Por que não vamos lá fora? | O gerador já fez a parte dele, Lip. A porta está liberada. | Ande até a porta da casa e atravesse para Ferrovale. |
| `ato1_falou_dara` | Olhe o tamanho daquela fila, Lip. | A moça junto ao poço pode contar o que mudou. | Fale com Dara na fila do poço e termine a conversa. |
| `ato1_falou_fila` | Será que todo mundo na fila viu a mesma coisa? | Tem outra pessoa esperando junto ao poço. | Aperte E perto do Homem da fila e ouça a versão dele. |
| `ato1_falou_tacio` | Quem negocia peças costuma ouvir a cidade inteira. | Tácio tem outra versão dessa história. | Procure o Senhor Tácio e termine a conversa sobre a água. |
| `ato1_apollo_conclusao` | Temos três versões. Vamos juntá-las? | Eu te espero no portão da cidade. | Fale comigo no portão sobre a investigação. |
| `ato1_sino` | Escute a praça por mais um instante. | Ainda temos assunto no portão. | Interaja de novo comigo no portão e conclua a conversa do sino. |
| `ato1_apollo_recusou` | Esse sino mexeu comigo, Lip. | Ainda tenho uma coisa a te dizer antes da viagem. | Fale outra vez comigo no portão até concluir a recusa. |
| `ato1_apollo_explicou` | Vamos conferir como nos defender? | Atravesse o portão. Estou na entrada do vale. | Aproxime-se de mim no vale e conclua a conversa sobre golpes. |
| `ato1_sessao3` | Ouvi metal se mexendo por perto. | Uma sucata está entre nós e o caminho. | Aproxime-se da Sucata de Captura na entrada do vale e vença o combate. |
| `ato1_segunda_sucata_vencida` | Ainda escuto passos de metal. | Desta vez o barulho vem da borda. | Aproxime-se da Sucata da borda para iniciar a segunda luta e vença. |
| `ato1_apos_primeiro_combate` | Precisamos recuperar o fôlego juntos. | Volte até a entrada do vale. | Fale comigo na entrada depois da segunda vitória. |
| `ato1_faccao_escolhida` | Tem gente esperando nossa resposta. | Ouça Rasha e Teodoro antes de decidir. | Converse com os dois e escolha a resposta que você quer seguir. |
| `ato1_chegou_cratera` | Conhecer quem mora aqui foi só o começo. | Ainda há uma explicação sobre a Cratera esperando por nós. | Fale outra vez com o grupo na entrada da Cratera. |
| `ato1_prova_rasha_vencida` | Rasha quer saber se aguentamos o tranco. | A prova dela envolve outra sucata. | Enfrente a sucata da prova de Rasha e volte até ela. |
| `ato1_continuou_luta` | Rasha espera a sua resposta. | Volte até ela depois da vitória na prova. | Fale com Rasha e escolha Continuar a luta. |
| `modulo_ferro` | Ainda falta receber algo da Rasha. | Encerre a conversa da prova e chame Rasha de novo. | Escolha Receber o Núcleo de Sobrecarga e termine a conversa. |
| `modulo_lotus` | Teodoro ainda tem algo a perguntar. | Procure o representante da Lótus e ouça o dilema. | Responda ao dilema de Teodoro e termine a conversa do Módulo de Ressonância. |
| `modulo_livre` | Seguir sozinho também tem um preço, Lip. | Volte ao ponto onde discutimos os módulos. | Interaja outra vez no ponto vazio até encerrar a conversa da rota sem facção. |
| `ato1_leu_painel` | A estação está escura. Por onde entra a energia? | Procure o painel de energia na Cratera. | Interaja comigo junto ao painel de energia e leia o enunciado. |
| `ato1_puzzle_energia` | O que acontece quando a carga chega ao limite? | Some dez por vez até alcançar cinquenta. Só então abra a porta. | No painel, execute: |
| `ato1_viu_unidade` | Com a energia ligada dá para olhar mais de perto. | Há uma unidade de manutenção perto da estação. | Aproxime-se da Unidade de manutenção e interaja até terminar a primeira fala. |
| `ato1_ivo_reconheceu` | Acho que ele me reconheceu. | Procure o homem que está junto da unidade. | Converse com Ivo na estação e termine a primeira conversa. |
| `ato1_ivo_celia` | A primeira resposta de Ivo deixou pontas soltas. | Volte a perguntar a ele, aqui na estação. | Fale com Ivo de novo até concluir a conversa sobre Célia. |
| `ato1_ivo_confessou` | Essa história ainda tem um pedaço faltando. | Ivo tem uma proposta. Escute antes de se preparar. | Interaja novamente com Ivo e termine a conversa sobre a proposta e o escâner. |
| `ato1_sessao6` | Antes de responder, veja se estamos inteiros. | Confira vida, energia e curas. Ivo está esperando. | Quando estiver pronto, pressione E em Ivo. No combate, leia a próxima ação anunciada. |
| `ato1_preco_pago` | Ganhar a luta não respondeu tudo. | Ivo ainda está aqui. | Conclua a conversa após a vitória. Se ela não abriu, pressione E perto de Ivo. |
| `ato1_ivo_resolvido` | Falta acertar o que a nossa escolha significa aqui. | Volte a falar com Ivo depois da conversa da memória. | Aperte E em Ivo e conclua o diálogo da sua rota. |
| `ato1_caderno_2060` | A captação ainda precisa de alguém na estação. | Ivo guardou algo para mostrar. | Fale outra vez com Ivo até concluir a conversa do caderno. |
| `ato1_agua_voltou` | Vamos ver o que mudou para quem ficou em casa? | O portão dá para a praça de Ferrovale. | Volte à cidade e fale comigo no portão sobre a água. |
| `ato1_perna_reparada` | Minha perna ainda precisa de uma olhada. | Quirino sabe fazer o reparo. Veja a missão da oficina. | Entregue A perna do Apollo a Quirino e converse com ele mais uma vez. |
| `ato1_nadir` | Vamos descobrir quem chegou à cidade? | A notícia correu até o portão. | Depois do reparo, fale comigo no portão até concluir a chegada de Nadir. |
| `ato1_ouviu_nadir` | A mulher da caderneta está esperando. | Ela quer falar com você junto ao portão. | Aproxime-se de Nadir e ouça a proposta inteira. |
| `ato1_assembleia` | Uma proposta dessas merece ser ouvida por todos. | Acompanhe a conversa da assembleia. | Fale novamente com Nadir e termine o diálogo da assembleia. |
| `ato1_dara_falou_assembleia` | Quero ouvir quem ficou naquela fila. | A conversa da assembleia ainda não acabou. | Interaja de novo com Nadir até ouvir a fala de Dara. |
| `ato1_cidade_respondeu` | Que resposta a cidade vai dar? | Fique até o fim da reunião. | Fale com Nadir outra vez e acompanhe a resposta da sua rota. |
| `ato1_conversa_noturna` | Foi um dia longo, Lip. | Podemos conversar em particular no portão. | Volte a mim no portão e termine a conversa noturna. |
| `ato1_mochila_pronta` | Estamos esquecendo algo para a viagem? | Temos de preparar a mochila. | Interaja novamente comigo para arrumar a mochila. |
| `ato1_cantil_recebido` | Ainda dá tempo de uma despedida. | Dara guardou uma coisa para a viagem. | Depois de preparar a mochila, fale com Dara até receber o cantil. |
| `ato1_concluido` | Vamos decidir quando partir? | Eu espero no portão quando você quiser encerrar o ato. | Volte a mim, leia a partida e escolha Encerrar a demo quando estiver pronto. |
| `fim` | Que viagem, Lip. Conseguimos chegar até aqui. | Podemos conferir se alguém ainda precisa de ajuda. | Abra o diário e escolha uma missão que queira acompanhar. |
| `bloqueada` | Ainda não temos uma pista para esse pedido. | Vamos seguir uma missão que já conhecemos. | Escolha uma missão ativa no diário para eu orientar o próximo passo. |
| `oferta` | Acho que {0} tem algo para contar. | Procure {0} e escute a proposta. | Interaja com {0}, escolha a oferta de «{1}» e confirme o aceite. |
| `entrega` | Parece que já temos tudo, Lip. | Quem nos pediu ajuda foi {0}. | Volte a {0}, escolha Entregar: {1} e confirme Concluir entrega. |
| `concluida` | Essa história já ficou no diário. | «{1}» já foi entregue. | Abra as missões ativas e escolha quem vamos ajudar agora. |
| `repetir` | Já ajudamos aqui uma vez. | Se quiser repetir «{1}», procure {0}. | Converse com {0}, aceite a oferta de novo e acompanhe a nova contagem no diário. |
| `filtro_bancada` | O filtro da Dara rachou. Quem conserta peças por aqui? | Na oficina de Quirino há uma bancada de filtro. | Entre na oficina nº 5, abra a bancada do filtro e execute: |
| `filtro_recolher` | A bancada terminou, mas o filtro continua na oficina. | Quem entrega a peça é Quirino. | Fale com Quirino e escolha Levar o filtro para Dara. |
| `sucata4` | Uma cisterna precisa de material firme. | Dara pediu sucata limpa para o conserto. | Guarde quatro Sucatas Limpas na mochila antes de voltar a Dara. |
| `dara_terco` | Você reparou quanto de água ela separa? | Agora dá para perguntar sobre a divisão. | Volte a Dara e pergunte para quem é a terceira parte. |
| `cobre5` | Tácio reconhece cobre até no meio da sucata. | Droids da Cratera podem deixar fio depois da luta. | Guarde cinco Fios de Cobre na mochila para Tácio. |
| `cobre10` | Vamos precisar de um rolo maior desta vez. | Reserve o cobre que os droids da Cratera deixarem. | Junte dez Fios de Cobre e guarde-os até entregar a Tácio. |
| `rolo` | Quantas emendas será que esse rolo tem? | O terminal da casa nº 9 consegue contar de sete em sete. | Com a missão ativa, use RoloDeCobre na casa nº 9 e execute: |
| `servo` | Uma peça da estação serviria para minha perna. | O servo vem da vitória sobre o droid do Ivo. | Procure a peça da perna na mochila depois da vitória e guarde-a para Quirino. |
| `sucata3` | Para prender o servo precisamos de material. | Separe sucata limpa para o Quirino. | Guarde três Sucatas Limpas junto da peça da perna. |
| `quirino` | Já temos material. Quem sabe remontar uma perna? | Vamos voltar para a oficina. | Fale com Quirino na oficina nº 5 com as peças na mochila. |
| `borda3` | Tem metal demais se mexendo na borda. | Bruna conta as vitórias depois que você aceita a missão. | Vença três Sucatas da borda no vale. Afaste-se e aproxime-se para lutar de novo. |
| `pipo` | Pipo parece querer mostrar alguma coisa. | Ele espera na casa da Sula. | Na casa nº 7, fale de novo com Pipo e acompanhe a conversa da peça. |
| `ato1_marca_placa` | O chão guarda sinais da cidade antiga. | Procure primeiro algo com um nome de rua. | Na Cratera, aproxime-se da Placa da rua e aperte E. |
| `ato1_marca_degrau` | Uma placa sozinha não conta a história toda. | Agora procure um vestígio de entrada. | Examine o Degrau antigo da Cratera com E. |
| `ato1_cratera_verdade` | Por onde passava a água daquela rua? | O último vestígio é um cano. | Depois do degrau, examine a Canalização e termine a fala. |
| `bomba` | Escute a bomba da estalagem. Ela perdeu pressão. | No térreo, cada passo de pressão vale quinze. | Use BombaDeReserva no térreo da estalagem nº 8 e execute: |
| `calibrar` | A bomba dois precisa aprender a força do braço. | O terminal consegue ler For e calcular o dobro. | Abra Calibragem da bomba dois na Cratera e execute: |
| `sula` | A caderneta de Nadir lembra alguém daqui? | Sula pode explicar o negócio que fez. | Na casa nº 7, converse novamente com Sula sobre a venda. |
| `sucata5` | A Guilda quer ver o que você traz de volta. | Bruna pediu material limpo para a primeira entrega. | Leve cinco Sucatas Limpas na mochila até a Mestra Bruna. |
| `selvagem5` | Tem movimento diferente mais para dentro da Cratera. | Bruna quer uma contagem dos Droids Selvagens. | Com a missão ativa, vença cinco Droids Selvagens na Cratera. |
| `cobre3` | Sobrou algo aproveitável das caçadas? | Confira o cobre na mochila antes de voltar. | Guarde três Fios de Cobre dos droids para a entrega à Bruna. |
| `alfa` | Desta vez a Guilda procura um alvo específico. | O Selvagem Alfa fica na Cratera. Confira as curas. | Com o contrato ativo, aproxime-se do Selvagem Alfa e vença a batalha. |
| `sensor` | O que sobrou daquela máquina pode provar o encontro? | Procure o sensor entre as peças da vitória. | Guarde um Sensor Óptico na mochila para levar a Bruna. |
| `bruna` | A Mestra ainda tem uma história para contar. | Desta vez basta escutar a própria Bruna. | Converse novamente com a Mestra na Guilda e ouça a revelação até o fim. |
| `investigar_entrega` | Temos as três versões. Falta juntar o relato no diário. | Vamos prestar contas no portão. | Fale comigo no portão e entregue A cota cortada. |
| `estacao_entrega` | A água voltou. Vamos registrar a missão? | O relato da estação pode ser entregue no portão. | Fale comigo no portão e entregue A estação de captação. |
| `partida_entrega` | Nossa partida merece uma última entrada no diário. | Ficou uma missão para entregar no portão. | Fale comigo no portão e entregue O nome na lista. |
| `objetivo` | Vamos conferir o que ainda falta? | O diário mostra a tarefa em andamento. | Confira o objetivo destacado no diário e siga a descrição. |

## Evidência e continuidade

Confronto estático em 10/12/2026 entre o catálogo de quests, a tabela de alvos e as falas: 18 missões, 31 objetivos e 80 trios. A wiki Missões omite o quarto objetivo de O nome na lista. O catálogo e o roteiro 100% incluem a preparação e partida. A oficina de Quirino oferece A perna do Apollo no catálogo executável. O nome indicado pela ficha da wiki é Apollo. Em Guilda III, a vitória registra ato1_alfa_derrotado e o guia usa o contador da missão e a posse do sensor, os mesmos critérios da entrega. A flag ato1_sessao2 nasce da entrega de A cota cortada e libera ofertas. A leitura do painel da unidade é uma exploração entre duas conversas, com sua própria dica.

Nenhum save ou cena alterado pelo catálogo. Verificação ainda necessária em jogo: comparar a legibilidade da solução de cinco linhas, passar pela casa, alternar de missão e testar as três rotas de facção. A integração da interface e os testes do Unity são acompanhados pelo plano principal.

Fontes: [Roteiro 100%](../guias/roteiro-100-por-cento.md), [wiki local](../wiki/Missoes.md), [catálogo de quests](../../Assets/Scripts/Catalogos/CatalogoDeQuests.cs), [controle de progresso](../../Assets/Scripts/Historia/GerenciadorDeQuests.cs), [falas implementadas](../../Assets/Scripts/Historia/GuiaApolloFalas.cs).
