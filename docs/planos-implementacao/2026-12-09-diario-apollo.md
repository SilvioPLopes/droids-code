# Diário de missões · montagem visual via Unity MCP

## Estado vigente — 12/12/2026

Arte integrada ao diário, textos dinâmicos preservados, objetivos históricos corrigidos e terceira dica repetida sem ampliar o histórico. Aplicação e validação integrada registradas ao fim deste plano. Terminal acessa o diário preservando código/VM, conforme [plano do terminal aprovado](2026-12-11-terminal-paineis-dinamicos.md). WebGL e percurso completo com NPC permanecem pendentes. Prioridades em [estado atual do projeto](../plano-desenvolvimento.md#estado-atual--12122026).

As instruções de montagem abaixo registram a execução anterior; não representam nova tarefa pendente.

## Retomada para montagem visual no Unity

**Estado:** arte pronta; integração visual pendente. O diário funcional já existe. A primeira abertura pelo menu chama `MenuMundoManager.AbrirDiario → DiarioDoMundo.Montar(canvas)`. Antes dessa abertura é normal encontrar zero painéis do diário. Ao reabrir, espera-se a mesma instância.

**Entrada curta para o próximo chat:** “Execute o plano do diário a partir do primeiro item pendente. Use a conexão Unity MCP para observar o jogo e conferir o resultado. Mostre a captura inicial e a arte para validarmos a composição antes da edição.”

### 1. Conferir e validar a composição

- [ ] Leia o índice conforme AGENTS.md, este plano e `Assets/Scripts/Menus/DiarioDoMundo.cs`. Consulte `AbrirDiario` ou um método de `QuestUIManager` somente se o comportamento observado divergir do contrato abaixo. A [arte de referência](../guias/imagens/diario-apollo-fundo.png) já está no projeto.
- [ ] Em uma consulta dirigida ao conector, obtenha projeto, cena ativa, Play Mode e estado de alterações da cena. Alvo: DroidsCode, CasaLip. Preserve edição não salva antes de qualquer troca de cena. Se o conector estiver indisponível, consulte o [procedimento MCP](../guias/operacao-mcp.md); após até duas recuperações fundamentadas, peça ao usuário que abra o projeto/conector. Após timeout, leia o estado antes de repetir uma ação.
- [ ] Use partida de teste protegida. **Abrir o diário pode salvar:** `QuestUIManager.Mostrar` chama `AtualizarQuestsAutomaticas`, que salva se aceitar uma missão. Antes de Play/input, registre o estado inicial do save e proteja uma cópia quando existir. Preserve progresso novo do usuário.
- [ ] Em Play, abra o diário pelo menu com Esc e depois J. Identifique o Canvas a partir do painel do menu, confira um único diário ativo e capture a Game View em 960 × 540. Registre resolução renderizada, zoom, Canvas/Scaler efetivo e foco. Mostre a captura e a arte ao usuário. Aguarde a validação da composição; registre ajustes combinados em uma linha. Saia de Play antes da edição.

### 2. Aplicar a montagem aprovada

- [ ] Confira o diff prévio dos alvos. Escrita prevista: `Assets/Scripts/Menus/DiarioDoMundo.cs`, cópia da arte em `Assets/Resources/Diario/Fundo.png`, seus novos metadados Unity e este plano. O painel é criado em execução; a mudança persistente pertence ao método `Montar`. MenuMundoManager, QuestUIManager, cenas, prefab Canvas, Scaler e saves são dependências compartilhadas. Se for indispensável editá-los, registre a divergência e valide a ampliação de escopo.
- [ ] Importe somente a cópia como Sprite (2D/UI), Single, sem mipmaps. Em `Montar`, carregue `Resources.Load<Sprite>("Diario/Fundo")`. Preserve a raiz de tela cheia e crie dentro dela um retângulo central com a proporção do sprite, ajustado ao espaço disponível. Fundo e controles usam esse mesmo retângulo. Fundo atrás dos controles, com `raycastTarget = false`. Preserve a montagem funcional caso o recurso falhe.
- [ ] Aplique as âncoras abaixo. Já estão no sistema do Unity, com origem inferior esquerda. Na função existente `Area`, os dois últimos argumentos representam `anchorMax`. Dê margem interna aos textos. Ajuste `ColunaComRolagem` para receber também as âncoras verticais; hoje elas são fixas.

| Região | anchorMin | anchorMax | Ligação |
|---|---|---|---|
| Placa superior | (.29, .92) | (.71, .98) | TMP do cabeçalho, centralizado |
| Lista | (.04, .19) | (.28, .88) | ScrollRect → Content → painelListaDeQuests; conservar prefabBotaoQuest inativo |
| Detalhe | (.31, .19) | (.96, .88) | ScrollRect → Content → textoTitulo, textoResumo, textoObjetivos, textoRecompensas, textoCuriosidade, textoApollo |
| Voltar | (.04, .05) | (.19, .13) | botaoVoltar; QuestUIManager.Start já registra Fechar |
| Conversar | (.59, .04) | (.96, .13) | botaoConversar; Montar já registra Conversar |

- [ ] Reduza a opacidade dos preenchimentos que cobrem a arte; mantenha áreas interativas, contraste de seleção, máscara e rolagem. Os títulos, objetivos, recompensas e dicas continuam em TMP. Reaproveite os dois listeners existentes. `AoFechar` devolve o foco ao menu; abrir ou selecionar uma missão apenas relê as dicas. “O que aprendi” fica para decisão posterior.

### 3. Verificar e encerrar

- [ ] Após importar e recompilar, consulte apenas os erros novos ligados aos alvos. Em uma passagem por CasaLip, compare a mesma tela em 960 × 540 com a captura inicial e confira também 1280 × 720. Verifique alinhamento às placas, texto longo com rolagem, legibilidade, clique nas duas ações, navegação por teclado e foco após Esc/Voltar.
- [ ] Na mesma visita, peça ajuda quatro vezes (1, 2, 3, 3), feche e reabra. Confirme um painel, uma ação por clique e histórico preservado na etapa. Quando o estado de teste permitir, alterne entre orientação geral e missão, confira objetivos e curiosidade de missão concluída e confirme reinício das dicas ao mudar de etapa. Registre estados não exercitados. WebGL exige uma build que contenha a alteração.
- [ ] Saia de Play e confira o diff restrito. Se necessário reverter, retire apenas a edição desta montagem e os recursos adicionados nesta execução, preservando alterações anteriores. Verifique o save de teste e registre a restauração ou a pendência. Registre **edição salva | compilação | input real | aprovação visual | WebGL | estado do Unity e backup | próximo passo**. Pare no primeiro item ainda dependente do usuário.

Captura inicial em 11/12: CasaLip abriu pelo MCP com cena anterior MainMenu limpa. Input real Esc → J abriu um único diário; a partida inicial mostra Orientação de Apollo e nenhuma missão. Game View 3840 × 2160, zoom 0,36×; Canvas ScaleWithScreenSize, referência 1920 × 1080 e fator efetivo 2. Captura em output/diario-validacao-20261211-captura/diario-atual.png. Essa captura usa a resolução já selecionada pelo usuário. A comparação de 960 × 540 fica para a implementação. Arte limpa apresentada ao lado da captura na conversa. Play encerrado após capturar; composição aguardando validação. Backup em output/diario-validacao-20261211-captura/save.json; hash do save conferido idêntico após a captura. Nenhuma restauração necessária. Nenhum menu editado nesta etapa.

Composição aprovada pelo usuário. Executar arte com áreas sobrepostas transparentes e textos dentro das placas. Usar AspectRatioFitter FitInParent e âncoras locais para conservar a proporção. Antes, fundo e colunas eram opacos, título e botões tinham âncoras antigas. Alvos confirmados: montagem em DiarioDoMundo.cs e novo recurso Diario/Fundo; sem diff prévio nesses alvos. Reversão por diff da montagem e remoção da cópia importada. Validar 960 × 540 e 1280 × 720. A imagem de diálogo fornecida ilustra o problema de sobreposição para esta implementação.

Primeira captura aplicada em 960 × 540: molduras e botões alinhados, porém a mensagem sem missões ficou cortada na coluna estreita. Causa observada na montagem: rótulo do modelo não configura quebra de linha e altura de 78 unidades. Ajustar explicitamente wrapping/ellipsis e altura do modelo, preservando a largura aprovada; conferir a mesma mensagem após recompilar.

Resultado da aplicação aprovada: DiarioDoMundo.Montar usa o sprite Resources/Diario/Fundo, com AspectRatioFitter FitInParent na moldura. Fundo, textos e botões usam o mesmo retângulo. Placas inferiores recebem botões transparentes com realce de foco; colunas permitem ver a textura e conservam suas máscaras. Tipografia e altura das linhas ajustadas; mensagem inicial agora cabe em duas linhas. Textos continuam preenchidos pelo QuestUIManager. Recurso importado Single, sem mipmaps e sem compressão.

Validação no Editor concluída nesta alteração: compilação aprovada; input real Esc → J na primeira montagem; captura final nas duas resoluções de 960 × 540 e 1280 × 720, zoom 1×. Sequência por quatro cliques 1, 2, 3, 3 confirmada. Voltar retornou ao menu e J reabriu um único diário com o histórico intacto. Para testar rolagem, texto longo temporário foi aplicado via API somente em Play; conteúdo de 2110 unidades em viewport de 745, roda do mouse deslocou a posição para 0,22 e o texto ficou contido na área. Conversar repôs as falas reais, e Play foi encerrado. Nenhum estado artificial de missão foi gravado.

Capturas em output/diario-aplicacao/diario-960.png e diario-1280.png. Save idêntico por hash, backup em output/diario-aplicacao/save.json, restauração dispensada. CasaLip limpa, fora de Play, seleção 4K original restaurada. Dois presets de Game View (Diario 960 e Diario 1280) disponíveis para repetir a comparação. Edição salva no disco e diff conferido. Aprovação visual do usuário sobre a versão aplicada e WebGL pendentes. Lista extensa de missões, curiosidade de concluída e troca de etapa ficam para o teste de campanha, pois esta visita começou sem missões.

Referência técnica consultada: https://docs.unity.cn/2023.3/Documentation/Manual/script-AspectRatioFitter.html

Revisão com dois agentes autorizada pelo usuário: diário/progresso e controles. Root encontrou causa do rótulo Opções no menu: ApresentacaoMenuMundoIlustrado reatribui Rotulos[6] ao montar a arte, sobrepondo RotularEntrada. Escopo adicional local autorizado para trocar esse único rótulo em ApresentacaoMenuMundoIlustrado.cs. Reversão: restaurar somente o literal anterior.

Revisão de missões e dicas aprovada pelo usuário. Antes: os objetivos históricos liam inventário/contadores depois de Entregar consumir itens e zerar os contadores; por isso podiam aparecer desmarcados em missão concluída. Na missão ativa, MoradorInterativo.ConcluiuConversa já chama RegistrarProgresso e publica AoMudarQuests. Correção delimitada: GerenciadorDeQuests.DescreverObjetivo apresenta a quantidade integral quando a missão está concluída e inativa. Ao reaceitar repetível, o diário volta ao progresso atual. Não alterar aceitação, entrega, recompensas ou formato de save. Outros alvos: QuestUIManager para indicar repetição da terceira dica sem crescer o histórico; DiarioDoMundo para rótulo “Pedir dica ao Apollo”. Preservar a montagem visual existente. Reversão: retirar somente esse diff. Validação integrada fica com o agente principal, sem operação do Editor por esta revisão.

Entrega desta revisão de código: objetivos históricos exibem [x] e quantidade integral mesmo com contadores zerados/itens entregues. Os símbolos ASCII evitam dependência de um glifo de checkbox. Missão ativa continua lendo o contador ou o inventário real. No quarto pedido, o bloco 3 recebe “Dica repetida” e a rolagem retorna ao fim, com histórico limitado aos três blocos. Botão e orientação geral usam vocabulário de dica.

Validação dirigida para o agente que opera o Unity: em Play com save protegido, manter ato1_casa_resolvida falso, definir quest_q_main_agua_ativa=true e quest_q_perna_apollo_concluida=true, sem chamar Aceitar/Entregar. Selecionar A cota cortada no diário e verificar [ ] para Dara/fila/Tácio. Executar RegistrarProgresso(TipoDeObjetivo.Conversar, CatalogoDeNpcs.IdDara, 1, persistir:false) e confirmar somente Dara como [x] pelo evento real AoMudarQuests. Selecionar A perna do Apollo e conferir os três objetivos como [x], recompensa e curiosidade. Repetível ativa com flag concluída anterior deve continuar exibindo a contagem da tentativa atual. Pedir quatro e cinco dicas da mesma etapa, conferir texto 3 como repetido e contagem do histórico constante. Código e diff conferidos; comportamento e layout aguardam validação integrada. Nenhum save ou Editor foi operado por esta revisão.

A captura integrada identificou glifos ausentes na fonte LiberationSans para os marcadores decorativos de principal e guilda (U+25C6 e U+2699). Removidos os marcadores da lista. Cada linha mantém título e estado, e a ordenação principal/guilda/secundária continua no código. Isso elimina quadrados que poderiam ser confundidos com os indicadores de objetivo.

Validação integrada com missões em Play: estados de teste inseridos por API (q_main_agua ativa e q_perna_apollo concluída), sem executar Aceitar/Entregar nem gravar save. O evento real RegistrarProgresso(Conversar, IdDara, persistir:false) atualizou o primeiro objetivo para [x] com o diário aberto, mantendo os outros dois [ ]. Missão concluída apresentou 3/3 e todos [x], recompensa e curiosidade. Repetível ativa, com flag histórica e contador 2, apresentou [ ] e 2/3. Navegação entre missões por clique real. Quatro pedidos via listener do botão exibiram terceiro bloco com Dica repetida e histórico limitado a três. Lista com as 18 missões foi rolada com mouse dentro da máscara. Capturas em output/diario-missoes-controles. Validado em 960 × 540 e 1280 × 720, zoom 1×. Esta é evidência de estado e UI via API e input, sem percurso real até conversar com Dara.

Save idêntico por hash após sair de Play; backup em output/diario-missoes-controles/save.json. Bonificação por concluir sem dicas registrada como ideia futura do usuário. Controles e rótulo Diário funcionando em execução; aguarda compilação final da retirada de marcadores de fonte ausentes.

Encerramento integrado: recompilação final aprovada após retirar glifos ausentes. Capturas finais ativa-final.png e concluida-final.png confirmam rótulos simples, objetivos e terceira dica repetida dentro das caixas em 1280 × 720. Nova fixture foi descartada ao sair de Play. Hash do save novamente idêntico; não foi necessário restaurar. CasaLip limpa e fora de Play, Game View original 4K restaurada. Resultado salvo localmente; WebGL e conversa real com NPC permanecem verificações de campanha.
