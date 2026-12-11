using System.Collections.Generic;

public static partial class GuiaApollo
{
    private static readonly Dictionary<string, string[]> Falas = new Dictionary<string, string[]>
    {
        ["automatica"] = new[] { "Esse assunto já chegou até nós.", "Ele entra no diário ao avançar a história.", "Confira as missões principais no diário depois de concluir a conversa." },
        ["filtro_ausente"] = new[] { "Já pegamos o filtro na oficina.", "Confira a mochila antes de voltar à Dara.", "A entrega exige um Filtro de Água na mochila. A retirada com Quirino acontece uma vez." },
        ["calibragem_registro"] = new[] { "A bomba já está calibrada.", "Veja se o diário registrou o serviço.", "Compare Toda terça no diário com o terminal da bomba dois. Se o objetivo continua pendente, a calibração já foi registrada no cenário." },
        ["ato1_examinou_unidade"] = new[] { "Essa unidade ainda guarda alguma coisa.", "Veja o painel da própria unidade de manutenção.", "Interaja de novo com a Unidade de manutenção para ler o painel." },
        ["casa_intro"] = new[]
        {
            "Ainda estou aqui, Lip.",
            "Chegue perto de mim para conversarmos.",
            "Fique ao meu lado e aperte E. Termine a conversa.",
        },
        ["casa_busca"] = new[]
        {
            "A porta pode esperar, Lip. Lembra qual máquina precisava de água?",
            "O painel ao lado do gerador deixa você mudar o programa.",
            "Chegue perto do terminal do gerador e aperte E. Procure nivel_agua.",
        },
        ["casa_codigo"] = new[]
        {
            "Somar dez uma vez dá conta de encher o tanque?",
            "Comece em zero. Enquanto o nível estiver abaixo de cem, some dez usando while.",
            "No terminal do gerador, execute:",
        },
        ["casa_saida"] = new[]
        {
            "Por que não vamos lá fora?",
            "O gerador já fez a parte dele, Lip. A porta está liberada.",
            "Ande até a porta da casa e atravesse para Ferrovale.",
        },
        ["ato1_falou_dara"] = new[]
        {
            "Olhe o tamanho daquela fila, Lip.",
            "A moça junto ao poço pode contar o que mudou.",
            "Fale com Dara na fila do poço e termine a conversa.",
        },
        ["ato1_falou_fila"] = new[]
        {
            "Será que todo mundo na fila viu a mesma coisa?",
            "Tem outra pessoa esperando junto ao poço.",
            "Aperte E perto do Homem da fila e ouça a versão dele.",
        },
        ["ato1_falou_tacio"] = new[]
        {
            "Quem negocia peças costuma ouvir a cidade inteira.",
            "Tácio tem outra versão dessa história.",
            "Procure o Senhor Tácio e termine a conversa sobre a água.",
        },
        ["ato1_apollo_conclusao"] = new[]
        {
            "Temos três versões. Vamos juntá-las?",
            "Eu te espero no portão da cidade.",
            "Fale comigo no portão sobre a investigação.",
        },
        ["ato1_sino"] = new[]
        {
            "Escute a praça por mais um instante.",
            "Ainda temos assunto no portão.",
            "Interaja de novo comigo no portão e conclua a conversa do sino.",
        },
        ["ato1_apollo_recusou"] = new[]
        {
            "Esse sino mexeu comigo, Lip.",
            "Ainda tenho uma coisa a te dizer antes da viagem.",
            "Fale outra vez comigo no portão até concluir a recusa.",
        },
        ["ato1_apollo_explicou"] = new[]
        {
            "Vamos conferir como nos defender?",
            "Atravesse o portão. Estou na entrada do vale.",
            "Aproxime-se de mim no vale e conclua a conversa sobre golpes.",
        },
        ["ato1_sessao3"] = new[]
        {
            "Ouvi metal se mexendo por perto.",
            "Uma sucata está entre nós e o caminho.",
            "Aproxime-se da Sucata de Captura na entrada do vale e vença o combate.",
        },
        ["ato1_segunda_sucata_vencida"] = new[]
        {
            "Ainda escuto passos de metal.",
            "Desta vez o barulho vem da borda.",
            "Aproxime-se da Sucata da borda para iniciar a segunda luta e vença.",
        },
        ["ato1_apos_primeiro_combate"] = new[]
        {
            "Precisamos recuperar o fôlego juntos.",
            "Volte até a entrada do vale.",
            "Fale comigo na entrada depois da segunda vitória.",
        },
        ["ato1_faccao_escolhida"] = new[]
        {
            "Tem gente esperando nossa resposta.",
            "Ouça Rasha e Teodoro antes de decidir.",
            "Converse com os dois e escolha a resposta que você quer seguir.",
        },
        ["ato1_chegou_cratera"] = new[]
        {
            "Conhecer quem mora aqui foi só o começo.",
            "Ainda há uma explicação sobre a Cratera esperando por nós.",
            "Fale outra vez com o grupo na entrada da Cratera.",
        },
        ["ato1_prova_rasha_vencida"] = new[]
        {
            "Rasha quer saber se aguentamos o tranco.",
            "A prova dela envolve outra sucata.",
            "Enfrente a sucata da prova de Rasha e volte até ela.",
        },
        ["ato1_continuou_luta"] = new[]
        {
            "Rasha espera a sua resposta.",
            "Volte até ela depois da vitória na prova.",
            "Fale com Rasha e escolha Continuar a luta.",
        },
        ["modulo_ferro"] = new[]
        {
            "Ainda falta receber algo da Rasha.",
            "Encerre a conversa da prova e chame Rasha de novo.",
            "Escolha Receber o Núcleo de Sobrecarga e termine a conversa.",
        },
        ["modulo_lotus"] = new[]
        {
            "Teodoro ainda tem algo a perguntar.",
            "Procure o representante da Lótus e ouça o dilema.",
            "Responda ao dilema de Teodoro e termine a conversa do Módulo de Ressonância.",
        },
        ["modulo_livre"] = new[]
        {
            "Seguir sozinho também tem um preço, Lip.",
            "Volte ao ponto onde discutimos os módulos.",
            "Interaja outra vez no ponto vazio até encerrar a conversa da rota sem facção.",
        },
        ["ato1_leu_painel"] = new[]
        {
            "A estação está escura. Por onde entra a energia?",
            "Procure o painel de energia na Cratera.",
            "Interaja comigo junto ao painel de energia e leia o enunciado.",
        },
        ["ato1_puzzle_energia"] = new[]
        {
            "O que acontece quando a carga chega ao limite?",
            "Some dez por vez até alcançar cinquenta. Só então abra a porta.",
            "No painel, execute:",
        },
        ["ato1_viu_unidade"] = new[]
        {
            "Com a energia ligada dá para olhar mais de perto.",
            "Há uma unidade de manutenção perto da estação.",
            "Aproxime-se da Unidade de manutenção e interaja até terminar a primeira fala.",
        },
        ["ato1_ivo_reconheceu"] = new[]
        {
            "Acho que ele me reconheceu.",
            "Procure o homem que está junto da unidade.",
            "Converse com Ivo na estação e termine a primeira conversa.",
        },
        ["ato1_ivo_celia"] = new[]
        {
            "A primeira resposta de Ivo deixou pontas soltas.",
            "Volte a perguntar a ele, aqui na estação.",
            "Fale com Ivo de novo até concluir a conversa sobre Célia.",
        },
        ["ato1_ivo_confessou"] = new[]
        {
            "Essa história ainda tem um pedaço faltando.",
            "Ivo tem uma proposta. Escute antes de se preparar.",
            "Interaja novamente com Ivo e termine a conversa sobre a proposta e o escâner.",
        },
        ["ato1_sessao6"] = new[]
        {
            "Antes de responder, veja se estamos inteiros.",
            "Confira vida, energia e curas. Ivo está esperando.",
            "Quando estiver pronto, pressione E em Ivo. No combate, leia a próxima ação anunciada.",
        },
        ["ato1_preco_pago"] = new[]
        {
            "Ganhar a luta não respondeu tudo.",
            "Ivo ainda está aqui.",
            "Conclua a conversa após a vitória. Se ela não abriu, pressione E perto de Ivo.",
        },
        ["ato1_ivo_resolvido"] = new[]
        {
            "Falta acertar o que a nossa escolha significa aqui.",
            "Volte a falar com Ivo depois da conversa da memória.",
            "Aperte E em Ivo e conclua o diálogo da sua rota.",
        },
        ["ato1_caderno_2060"] = new[]
        {
            "A captação ainda precisa de alguém na estação.",
            "Ivo guardou algo para mostrar.",
            "Fale outra vez com Ivo até concluir a conversa do caderno.",
        },
        ["ato1_agua_voltou"] = new[]
        {
            "Vamos ver o que mudou para quem ficou em casa?",
            "O portão dá para a praça de Ferrovale.",
            "Volte à cidade e fale comigo no portão sobre a água.",
        },
        ["ato1_perna_reparada"] = new[]
        {
            "Minha perna ainda precisa de uma olhada.",
            "Quirino sabe fazer o reparo. Veja a missão da oficina.",
            "Entregue A perna do Apollo a Quirino e converse com ele mais uma vez.",
        },
        ["ato1_nadir"] = new[]
        {
            "Vamos descobrir quem chegou à cidade?",
            "A notícia correu até o portão.",
            "Depois do reparo, fale comigo no portão até concluir a chegada de Nadir.",
        },
        ["ato1_ouviu_nadir"] = new[]
        {
            "A mulher da caderneta está esperando.",
            "Ela quer falar com você junto ao portão.",
            "Aproxime-se de Nadir e ouça a proposta inteira.",
        },
        ["ato1_assembleia"] = new[]
        {
            "Uma proposta dessas merece ser ouvida por todos.",
            "Acompanhe a conversa da assembleia.",
            "Fale novamente com Nadir e termine o diálogo da assembleia.",
        },
        ["ato1_dara_falou_assembleia"] = new[]
        {
            "Quero ouvir quem ficou naquela fila.",
            "A conversa da assembleia ainda não acabou.",
            "Interaja de novo com Nadir até ouvir a fala de Dara.",
        },
        ["ato1_cidade_respondeu"] = new[]
        {
            "Que resposta a cidade vai dar?",
            "Fique até o fim da reunião.",
            "Fale com Nadir outra vez e acompanhe a resposta da sua rota.",
        },
        ["ato1_conversa_noturna"] = new[]
        {
            "Foi um dia longo, Lip.",
            "Podemos conversar em particular no portão.",
            "Volte a mim no portão e termine a conversa noturna.",
        },
        ["ato1_mochila_pronta"] = new[]
        {
            "Estamos esquecendo algo para a viagem?",
            "Temos de preparar a mochila.",
            "Interaja novamente comigo para arrumar a mochila.",
        },
        ["ato1_cantil_recebido"] = new[]
        {
            "Ainda dá tempo de uma despedida.",
            "Dara guardou uma coisa para a viagem.",
            "Depois de preparar a mochila, fale com Dara até receber o cantil.",
        },
        ["ato1_concluido"] = new[]
        {
            "Vamos decidir quando partir?",
            "Eu espero no portão quando você quiser encerrar o ato.",
            "Volte a mim, leia a partida e escolha Encerrar a demo quando estiver pronto.",
        },
        ["fim"] = new[]
        {
            "Que viagem, Lip. Conseguimos chegar até aqui.",
            "Podemos conferir se alguém ainda precisa de ajuda.",
            "Abra o diário e escolha uma missão que queira acompanhar.",
        },
        ["bloqueada"] = new[]
        {
            "Ainda não temos uma pista para esse pedido.",
            "Vamos seguir uma missão que já conhecemos.",
            "Escolha uma missão ativa no diário para eu orientar o próximo passo.",
        },
        ["oferta"] = new[]
        {
            "Acho que {0} tem algo para contar.",
            "Procure {0} e escute a proposta.",
            "Interaja com {0}, escolha a oferta de «{1}» e confirme o aceite.",
        },
        ["entrega"] = new[]
        {
            "Parece que já temos tudo, Lip.",
            "Quem nos pediu ajuda foi {0}.",
            "Volte a {0}, escolha Entregar: {1} e confirme Concluir entrega.",
        },
        ["concluida"] = new[]
        {
            "Essa história já ficou no diário.",
            "«{1}» já foi entregue.",
            "Abra as missões ativas e escolha quem vamos ajudar agora.",
        },
        ["repetir"] = new[]
        {
            "Já ajudamos aqui uma vez.",
            "Se quiser repetir «{1}», procure {0}.",
            "Converse com {0}, aceite a oferta de novo e acompanhe a nova contagem no diário.",
        },
        ["filtro_bancada"] = new[]
        {
            "O filtro da Dara rachou. Quem conserta peças por aqui?",
            "Na oficina de Quirino há uma bancada de filtro.",
            "Entre na oficina nº 5, abra a bancada do filtro e execute:",
        },
        ["filtro_recolher"] = new[]
        {
            "A bancada terminou, mas o filtro continua na oficina.",
            "Quem entrega a peça é Quirino.",
            "Fale com Quirino e escolha Levar o filtro para Dara.",
        },
        ["sucata4"] = new[]
        {
            "Uma cisterna precisa de material firme.",
            "Dara pediu sucata limpa para o conserto.",
            "Guarde quatro Sucatas Limpas na mochila antes de voltar a Dara.",
        },
        ["dara_terco"] = new[]
        {
            "Você reparou quanto de água ela separa?",
            "Agora dá para perguntar sobre a divisão.",
            "Volte a Dara e pergunte para quem é a terceira parte.",
        },
        ["cobre5"] = new[]
        {
            "Tácio reconhece cobre até no meio da sucata.",
            "Droids da Cratera podem deixar fio depois da luta.",
            "Guarde cinco Fios de Cobre na mochila para Tácio.",
        },
        ["cobre10"] = new[]
        {
            "Vamos precisar de um rolo maior desta vez.",
            "Reserve o cobre que os droids da Cratera deixarem.",
            "Junte dez Fios de Cobre e guarde-os até entregar a Tácio.",
        },
        ["rolo"] = new[]
        {
            "Quantas emendas será que esse rolo tem?",
            "O terminal da casa nº 9 consegue contar de sete em sete.",
            "Com a missão ativa, use RoloDeCobre na casa nº 9 e execute:",
        },
        ["servo"] = new[]
        {
            "Uma peça da estação serviria para minha perna.",
            "O servo vem da vitória sobre o droid do Ivo.",
            "Procure a peça da perna na mochila depois da vitória e guarde-a para Quirino.",
        },
        ["sucata3"] = new[]
        {
            "Para prender o servo precisamos de material.",
            "Separe sucata limpa para o Quirino.",
            "Guarde três Sucatas Limpas junto da peça da perna.",
        },
        ["quirino"] = new[]
        {
            "Já temos material. Quem sabe remontar uma perna?",
            "Vamos voltar para a oficina.",
            "Fale com Quirino na oficina nº 5 com as peças na mochila.",
        },
        ["borda3"] = new[]
        {
            "Tem metal demais se mexendo na borda.",
            "Bruna conta as vitórias depois que você aceita a missão.",
            "Vença três Sucatas da borda no vale. Afaste-se e aproxime-se para lutar de novo.",
        },
        ["pipo"] = new[]
        {
            "Pipo parece querer mostrar alguma coisa.",
            "Ele espera na casa da Sula.",
            "Na casa nº 7, fale de novo com Pipo e acompanhe a conversa da peça.",
        },
        ["ato1_marca_placa"] = new[]
        {
            "O chão guarda sinais da cidade antiga.",
            "Procure primeiro algo com um nome de rua.",
            "Na Cratera, aproxime-se da Placa da rua e aperte E.",
        },
        ["ato1_marca_degrau"] = new[]
        {
            "Uma placa sozinha não conta a história toda.",
            "Agora procure um vestígio de entrada.",
            "Examine o Degrau antigo da Cratera com E.",
        },
        ["ato1_cratera_verdade"] = new[]
        {
            "Por onde passava a água daquela rua?",
            "O último vestígio é um cano.",
            "Depois do degrau, examine a Canalização e termine a fala.",
        },
        ["bomba"] = new[]
        {
            "Escute a bomba da estalagem. Ela perdeu pressão.",
            "No térreo, cada passo de pressão vale quinze.",
            "Use BombaDeReserva no térreo da estalagem nº 8 e execute:",
        },
        ["calibrar"] = new[]
        {
            "A bomba dois precisa aprender a força do braço.",
            "O terminal consegue ler For e calcular o dobro.",
            "Abra Calibragem da bomba dois na Cratera e execute:",
        },
        ["sula"] = new[]
        {
            "A caderneta de Nadir lembra alguém daqui?",
            "Sula pode explicar o negócio que fez.",
            "Na casa nº 7, converse novamente com Sula sobre a venda.",
        },
        ["sucata5"] = new[]
        {
            "A Guilda quer ver o que você traz de volta.",
            "Bruna pediu material limpo para a primeira entrega.",
            "Leve cinco Sucatas Limpas na mochila até a Mestra Bruna.",
        },
        ["selvagem5"] = new[]
        {
            "Tem movimento diferente mais para dentro da Cratera.",
            "Bruna quer uma contagem dos Droids Selvagens.",
            "Com a missão ativa, vença cinco Droids Selvagens na Cratera.",
        },
        ["cobre3"] = new[]
        {
            "Sobrou algo aproveitável das caçadas?",
            "Confira o cobre na mochila antes de voltar.",
            "Guarde três Fios de Cobre dos droids para a entrega à Bruna.",
        },
        ["alfa"] = new[]
        {
            "Desta vez a Guilda procura um alvo específico.",
            "O Selvagem Alfa fica na Cratera. Confira as curas.",
            "Com o contrato ativo, aproxime-se do Selvagem Alfa e vença a batalha.",
        },
        ["sensor"] = new[]
        {
            "O que sobrou daquela máquina pode provar o encontro?",
            "Procure o sensor entre as peças da vitória.",
            "Guarde um Sensor Óptico na mochila para levar a Bruna.",
        },
        ["bruna"] = new[]
        {
            "A Mestra ainda tem uma história para contar.",
            "Desta vez basta escutar a própria Bruna.",
            "Converse novamente com a Mestra na Guilda e ouça a revelação até o fim.",
        },
        ["investigar_entrega"] = new[]
        {
            "Temos as três versões. Falta juntar o relato no diário.",
            "Vamos prestar contas no portão.",
            "Fale comigo no portão e entregue A cota cortada.",
        },
        ["estacao_entrega"] = new[]
        {
            "A água voltou. Vamos registrar a missão?",
            "O relato da estação pode ser entregue no portão.",
            "Fale comigo no portão e entregue A estação de captação.",
        },
        ["partida_entrega"] = new[]
        {
            "Nossa partida merece uma última entrada no diário.",
            "Ficou uma missão para entregar no portão.",
            "Fale comigo no portão e entregue O nome na lista.",
        },
        ["objetivo"] = new[]
        {
            "Vamos conferir o que ainda falta?",
            "O diário mostra a tarefa em andamento.",
            "Confira o objetivo destacado no diário e siga a descrição.",
        },
    };
}
