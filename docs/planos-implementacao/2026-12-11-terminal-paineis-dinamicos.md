# Terminal com editor expansível e painéis dinâmicos

## Objetivo e retomada

Estado vigente em 12/12/2026: implementação testada e aprovada pelo usuário, incluindo a rodada de erros, textos longos, preservação do código e solução do puzzle da casa. Duas composições ilustradas com campos dinâmicos transparentes substituem a primeira montagem de caixas planas, rejeitada. Conferência no Editor em 960 × 540, 1280 × 720 e 1024 × 768; teste desta versão em WebGL permanece pendente. O aceite do usuário não foi registrado como evidência técnica de travessia para City, que não foi observada pelo agente.

Primeiro passo do próximo chat: partir do [estado atual e prioridades](../plano-desenvolvimento.md#estado-atual--12122026). Validar um terminal de interior e preparar/testar WebGL com o código deste commit. Não refazer as verificações nem reabrir o aceite visual já aprovados sem mudança relevante.

Encerramento autorizado: publicar um commit na branch codex/apollo-tutorial-puzzles com a interface integrada, recursos/metadados e documentação necessária. Atualizar índice, plano de desenvolvimento, contrato de interface e estados dos planos de diário/controles/entrega; conservar detalhes de teste somente neste plano e nos respectivos planos de origem. Plugins/NuGet, Packages e ProjectSettings permanecem fora do commit. Nenhuma mutação de cena, Canvas ou save nesta etapa documental. Validação mínima: revisão do diff e das dependências, compilação vigente consultada sem repetir os testes aprovados, diff --check e confirmação do commit remoto. Reversão das novas edições documentais pelo diff desta etapa; preservado o trabalho local existente.

Fontes de trabalho: TerminalUIManager.cs, ApresentacaoTerminalIlustrado.cs e, quando necessário, os métodos indicados abaixo. Consultar o procedimento MCP somente para operar/diagnosticar o conector. Seguir AGENTS.md. Um agente basta para a implementação sequencial. Agrupar consultas independentes; após recompilar, ler apenas erros novos e os alvos alterados.

## Referências aprovadas

- [Editor expandido](../guias/imagens/terminal-foco-codigo.png).
- [Saída aberta](../guias/imagens/terminal-saida-aberta.png).
- [Composição de interfaces](../guias/interfaces-sobre-imagens.md).

O código e o valor 100 nas referências demonstram um estado da interface. Na execução, os campos recebem somente dados reais da tentativa do jogador.

## Contrato de arte e hierarquia

Usar FocoIlustrado.png e ConsultaIlustrada.png, com molduras, visores e botões da arte aprovada. Rótulos fixos pertencem à ilustração; código, numeração de linhas, contexto, pontos, estado, título da consulta e seus resultados são elementos Unity transparentes sobre as regiões livres. Trocar a composição ao abrir/fechar a lateral e redimensionar o mesmo input. Histórico usa BotaoIlustrado.png para seus controles dinâmicos. Não reconstruir os contornos ilustrados com caixas de cor sólida. Essa decisão substitui a primeira proposta de moldura vazia.

Hierarquia pretendida dentro do painelTerminal existente:

```text
PainelTerminal
  ComposiçãoIlustrada    Image, raycastTarget desligado; dois sprites alternados
  Cabecalho              TMP título/contexto, pontos e estado
  Corpo
    Editor               TMP_InputField atual, viewport e gutter atuais
    Consulta             painel único com título, X e ScrollRect
      Saida
      Variaveis
      Historico
  BarraDeConsulta        Saída | Variáveis | Histórico
  Rodape                 Executar | Limpar | Diário | Fechar
  DiarioSobreposto       instância reutilizada ao consultar o diário
```

ConsultaTerminal monta a composição em runtime no terminal existente, por ApresentacaoTerminalIlustrado.OnEnable. O apresentador conserva o mecanismo de escala local, usando referência 1600 × 1000 e cortes zero durante essa montagem. Antes da implementação, a referência serializada observada era 1536 × 1024. O Canvas/Scaler compartilhado permaneceu inalterado: ScaleWithScreenSize, referência 1920 × 1080, match 0,5. Conferir enquadramento da ilustração inteira, preservando sua proporção.

O layout usa âncoras relativas à área interna da moldura. Distribuição inicial do corpo: editor em 100% da largura com consulta fechada; editor em 65%, intervalo em 1% e consulta em 34% com consulta aberta. Cabeçalho, barra e rodapé ocupam faixas independentes. Os quatro botões do rodapé permanecem nas mesmas posições em ambos os modos. Listas e saída longa têm viewport/máscara e rolagem próprias. Textos devem ter padding suficiente para não tocar a arte. Aceite visual em 960 × 540 e 1280 × 720; conferir também 4:3 para enquadramento.

## Estado e dados

| Controle ou área | Regra |
|---|---|
| Consulta | Estado único Nenhum, Saida, Variaveis ou Historico. Uma lateral aberta por vez. Clicar no controle ativo ou no X volta a Nenhum. |
| Editor | Reaproveitar a mesma instância de campoDeCodigo. Alternar consulta altera apenas layout e visibilidade da lateral. |
| Foco | Guardar caretPosition, seleção e rolagem antes de mudar layout. Restaurar após reconstruir o layout. Clique em controle continua operável, e o clique seguinte no editor retoma a edição. |
| Cabeçalho de contexto | CatalogoDePuzzles.Obter(IdDoContextoPuzzle).Titulo. Contexto vazio usa “Terminal livre”. Identifica o terminal aberto. |
| Saída | Saída produzida pelo programa e erro da execução, com numeração de linha quando disponível. Estado “Execução concluída” aparece como status separado. |
| Variáveis | Snapshot limitado às variáveis públicas de interesse do puzzle ativo. Nome, tipo e valor da última tentativa concluída. Exibir indisponível após erro/cancelamento, conforme contrato do runner. |
| Histórico | Lista de tentativas com contexto, código, estado e saída. Expandir uma tentativa mostra detalhes. Carregar seu código no editor exige ação explícita, preservando rascunho atual na navegação existente. |
| Executar | Mantém Ctrl+Enter e executor atual. Abre Saída quando houver erro ou saída produzida. Execução sem saída pode manter editor expandido, com status atualizado. |
| Interromper/fechar | Conservar cancelamento, limites e mensagens sobre efeitos parciais do Droid. Alternar consulta não dispara Fechar, OnDisable ou reinício da VM. |
| Objetivos e dicas | Apresentados no diário e na ajuda existente do Apollo. O terminal mantém diagnóstico do que aconteceu e acesso ao diário. |

## Arquivos e dependências

Antes de cada edição, registrar diff prévio, objetos exatos, valores anteriores e reversão. Escrita prevista:

- Assets/Scripts/Menus/ApresentacaoTerminalIlustrado.cs e TerminalUIManager.cs, para layout local e apresentação dos resultados.
- Assets/Prefabs/Canvas.prefab permanece sem edição nesta entrega; montagem local em runtime conserva as referências serializadas.
- Novos recursos de arte sob Assets/Resources/Terminal, preservando GUIDs dos recursos existentes.
- Um registro de tentativa e um componente de consulta local sob Assets/Scripts/Menus, somente se necessários para manter o controlador legível.
- MenuMundoManager.cs para a transição terminal → diário → terminal.
- DroidScriptRunner.cs apenas se faltar consulta tipada de variáveis; somente leitura, sem expor VM, executar outro programa ou mudar limites.
- VerificadorDePuzzle.cs e chamadas a EscreverNoLog apenas para classificar diagnóstico de puzzle, evitando misturar orientação didática com stdout.
- Este plano e a ligação no índice.

Consumidores a preservar incluem o terminal livre, gerador da casa, terminais de interiores, VerificadorDePuzzle e MenuMundoManager. GerenciadorDeQuests e o formato de save são dependências de leitura nesta entrega.

## Ordem de implementação e validação

### 1. Montagem e alternância

- [x] Capturar baseline, confirmar alvo e escrever prévia das mutações. Proteger o save antes de abrir diário/partida de teste; Mostrar do diário pode aceitar quests e salvar.
- [x] Importar as duas composições ilustradas e o botão recortável; inspecionar e mapear suas regiões úteis. Preservar os mockups de referência.
- [x] Montar Corpo/Editor/Consulta/barra no terminal existente, mantendo referências e listeners atuais. Aplicar a composição horizontal ilustrada.
- [x] Implementar os quatro estados da consulta e o X. Atualizar largura do editor por evento de alternância e resize. Guardar/restaurar edição e rolagem; reconstruir layout somente quando houver mudança.
- [x] Validar abrindo/fechando cada consulta várias vezes com código longo, seleção e cursor no fim. Confirmar editor expandido em Nenhum, sem caixa lateral vazia nem divisória residual. Confirmar eventos únicos, gutter alinhado e nenhuma execução involuntária.

### 2. Saída, variáveis e histórico

- [x] Separar apresentação de stdout, estado de execução e diagnóstico; consumidores de EscreverNoLog identificados antes da alteração.
- [x] Atualizar Saída com a tentativa atual. Remover mensagens de abertura e eco do programa da leitura principal; preservar diagnósticos relevantes em área identificada. Escapar/desligar rich text para conteúdo fornecido pelo jogador.
- [x] Registrar um snapshot por execução concluída, falha ou cancelada. Nunca registrar por mudança de painel ou duplicar após timeout. Fixar retenção inicial configurável em 20 tentativas por sessão e contexto em cada entrada. Alinhar o limite com historicoDeComandos e seus índices, mantendo rascunho e guardas atuais das setas.
- [x] Montar Variáveis a partir da API de leitura e das Verificacoes do puzzle. Diferenciar nil, texto, número e indisponibilidade; truncar valores longos com limite. Histórico guarda snapshot, não referências vivas da VM.
- [x] Validar Lua finito com print(100), execução sem print, erro de sintaxe, erro em runtime e tipo inválido no puzzle. Conferir tentativa identificada, mensagem sem corte e nenhuma solução/dica despejada na Saída. Cancelamento exercitado com tarefa finita; retenção limitada verificada.
- [ ] Conferir que falha/cancelamento mantém as proteções e que o evento de vitória continua sendo chamado somente para sucesso de execução.

### 3. Diário e retorno à edição

- [x] Mostrar o diário por um caminho dedicado, reaproveitando DiarioDoMundo.Montar e QuestUIManager; transição explícita para esta origem.
- [x] Suspender interação/renderização do terminal com CanvasGroup, mantendo seu controlador e GameObject ativos. Desabilitar o acesso ao diário durante execução ativa.
- [x] Ao voltar, restaurar terminal, consulta, código e foco. Esc no diário volta ao terminal; Fechar no terminal mantém o retorno de origem existente.
- [ ] Validar puzzle → diário → terminal e terminal livre → diário → terminal. Comparar texto, seleção, contexto e valores Lua antes/depois. Testar fechar o terminal em seguida e conferir movimento liberado.
- [x] “Anotar código” adiado; controle removido das artes de produção. Caderno persistente depende de definição de retenção, edição e migração do save.

### 4. Aceite integrado e encerramento

- [x] Comparar capturas nos dois modos em 960 × 540 e 1280 × 720; enquadramento adicional em 1024 × 768. Conferência no Editor realizada; aprovação visual do usuário permanece pendente.
- [ ] Conferir casa, um terminal de interior e terminal livre por suas entradas normais. Proteger/restaurar saves e progresso de teste.
- [ ] Compilar e validar no WebGL com teclado, mouse, Ctrl+Enter e resize. Ausência de erro de compilação ou teste por API não substitui input real e aprovação visual.
- [x] Salvar montagem fora de Play, verificar diff e GUIDs. Reversão usa o diff próprio e a cópia anterior da subárvore do terminal, preservando trabalho alheio.
- [x] Atualizar este plano com edição salva, compilação, API, input, aprovação visual, WebGL, estado do Unity, backup/restauração e próximo item pendente.

## Histórico de execução e evidências

### Encerramento aprovado e documentação — 12/12/2026

Usuário confirmou “Testado e aprovado” e autorizou subir o commit. Estado vigente consolidado no plano de desenvolvimento; índice e README da entrega apontam para ele. Contrato de interface atualizado para os consumidores atuais; planos de diário, controles, terminal anterior e publicação distinguem histórico de implementação vigente. Detalhes de testes permanecem nas fontes de tarefa.

Última consulta do Unity para encerramento: projeto DroidsCode, CasaLip limpa, fora de Play, sem compilação em andamento e sem falha de compilação. Nenhuma cena ou save alterado nesta etapa; backups continuam nos destinos registrados na rodada de teste. Diff sem erros, novos recursos com .meta e links locais dos documentos da entrega válidos. Destino do commit: codex/apollo-tutorial-puzzles no origin. A entrega inclui interfaces integradas e a documentação/matrizes locais que seus links utilizam; alterações de plugins, pacotes e configurações permanecem fora. Próximo trabalho continua sendo validação do consumidor de interior e candidata WebGL; aceite atual preservado.

### Rodada de testes solicitada em 12/12

Usuário aprovou melhora visual e pediu erros/textos longos em Saída, Variáveis e Histórico, preservação do código e teste real da vitória/porta. Alvos de teste: TerminalUIManager/ConsultaTerminal em CasaLip, VerificadorDePuzzle p_agua_casa e sua portaParaDestrancar. Registrar capturas e geometria em output/terminal-testes-longos. Scripts/cena ficam sem edição enquanto não houver falha reproduzida e causa demonstrada. Dependências compartilhadas Canvas/Scaler, executor e save preservadas. Se necessário corrigir a apresentação, delimitar o diff próprio de ConsultaTerminal antes da edição, com backup e reversão; não mudar regras do puzzle para aceitar atribuição direta.

Aceite mínimo: textos extensos acessíveis por rolagem sem invadir a arte; código/seleção/rolagem preservados ao alternar; erros não concluem puzzle; gabarito conclui e destranca a porta. Antes de testar vitória, copiar save vigente e conferir restauração após sair de Play, sem substituir progresso novo do usuário. Terminal observado inicialmente em CasaLip/Play/1280 × 720, código nivel_agua = 100, última tentativa com valor 100 e diagnóstico pedagógico; porta ainda será consultada. Contexto CasaLip de outubro diverge da implementação atual ao afirmar que atribuição direta resolve; atualizar somente após validar o processo atual.

Falhas reproduzidas nesta rodada: (1) programa com 33 linhas faz gutter invadir barra/botões. Editor expansível sem RectMask2D; gutter é irmão do viewport e usa Overflow, portanto escapa de sua máscara. Correção delimitada a adicionar RectMask2D ao editor local em ConsultaTerminal.Construir. (2) tentativa colada pelo usuário foi observada como nivel_agua = 0while ... 10endprint(...). O onValidateInput anterior rejeita newline sempre que Control está pressionado, incluindo Ctrl+V; restringir a rejeição à presença simultânea de Return/KeypadEnter. Valores anteriores: editor sem máscara; condição do validador somente newline+Control. Reversão pelo backup output/terminal-testes-longos/ConsultaTerminal-antes.txt e diff dessas duas edições. Não alterar imagens, âncoras, Canvas ou executor. Backup do save vigente em save-antes.json; usuário ainda sem flag de conclusão no momento da evidência. Código digitado/colado pelo usuário será preservado separadamente antes de reiniciar Play.

Resultados da rodada: alterações de recorte e validador salvas; compilação do Editor sem falha. Ctrl+V real preservou exatamente três linhas Lua; Ctrl+Enter real produziu as três saídas sem alterar o código. Área de transferência anterior restaurada somente enquanto ainda continha o texto deste teste. Saída de 5.221 caracteres/33 linhas, erro de 876 caracteres, snapshot textual de 528 caracteres (limite de leitura do valor aplicado) e histórico expandido de 16.106 unidades de altura conferidos em 960 × 540, com começo/fim dentro dos visores. Rolagem da Saída exercitada por roda real; Variáveis/Histórico por ScrollRect. Capturas em output/terminal-testes-longos. O gutter deixou de invadir abas/rodapé. Seis alternâncias preservaram o mesmo input, código, seleção 11/24 e deslocamento do texto. Erros de sintaxe, nil em aritmética e error com mensagem longa falharam sem travamento, sem vitória e com porta trancada.

Puzzle confirmado em 1280 × 720 por clique real Executar. Atribuição direta: valor 100, CumpriuEtapas false, Resolvido false e porta trancada. Gabarito do catálogo com while e incremento 10: saída 100, Resolvido true, portaParaDestrancar.trancada false, componente da porta ativo, flag ato1_casa_resolvida true, terminal fechado e conversa de sucesso aberta. Não foi testada a travessia física para City. Gabarito salvo em output/terminal-testes-longos/gabarito-agua.lua. Contexto de CasaLip corrigido para refletir a validação pedagógica vigente. A nova versão da ilustração foi aprovada pelo usuário antes destes testes; a correção de recorte/colagem teve verificação própria, sem presumir novo aceite visual.

Encerramento desta rodada: Play encerrado antes da restauração; save gerado pela vitória conferido pelo hash D5FE6DFF… e guardado em save-teste-vitoria.json. Backup anterior restaurado, hash 43D9D12D… idêntico ao original, sem progresso novo intermediário. Unity reiniciado em CasaLip limpa/Play/1280 × 720 com terminal aberto e gabarito em cinco linhas preparado, sem executá-lo: puzzle novamente não resolvido e porta trancada para o usuário testar. Tentativa colada pelo usuário preservada em codigo-usuario-ultima-tentativa.lua. Próximo passo: usuário repetir execução e travessia; depois validar WebGL e um terminal de interior. Nenhuma mudança nas regras de vitória, imagens ou Canvas/Scaler nesta rodada.

Plano e mockups salvos. A análise constatou que a escala atual é dirigida pelo apresentador e que consultar o diário exige preservar o terminal ativo para conservar a VM. Nenhuma implementação de painel dinâmico iniciada. Estado ao vivo do Unity não consultado nesta tarefa documental; a sessão anterior deixou a CasaLip em Play com controles abertos. Na retomada, conferir esse estado antes de agir.

Execução iniciada. Alvo confirmado pelo MCP: CasaLip limpa, fora de Play, TerminalUIManager e ApresentacaoTerminalIlustrado no PainelTerminal do Canvas. Compilação atual aprovada. Scripts do terminal sem diff local prévio nesta retomada. Montagem nova será criada localmente em runtime pelo apresentador para atingir todos os consumidores do prefab; referências de entrada e listeners reutilizados. Escopo de código inclui ConsultaTerminal.cs e TentativaDoTerminal.cs para limitar tamanho do controlador. Backups dos dois scripts atuais e save em output/terminal-expansivel. Reversão por diff próprio, preservando mudanças alheias. Anotar código fica adiado conforme plano.

Primeira validação em Play: alternância preservou mesma instância de input, texto e seleção 3/9. Clique real Executar produziu saída 100 e abriu lateral. Ir ao diário e voltar por Esc preservou marcador=37 e consulta Saida. Casos finitos de sintaxe, runtime, nil, texto e execução sem print produziram snapshots corretos; 29 execuções mantiveram os últimos 20 registros e restauraram rascunho após carregar tentativa antiga. Cancelamento finito registrado uma única vez. Nenhuma vitória disparada nos testes.

Ajustes sustentados pela inspeção: controles antigos tinham sibling index 2/6 e moldura nova index23, ficando atrás dela; seus ColorBlocks antigos mantinham imagem transparente. Persistir SetAsLastSibling ao mover e cores de botão padrão. Atualização de pontos compacta. Escopo adicional QuestUIManager.cs para campos opcionais ContextoDoPuzzle/ApoioDoTerminal; o diário aberto pelo terminal passa a mostrar o enunciado/guia reais na orientação geral. A necessidade foi identificada em Play na casa sem quests. Reversão restrita aos campos opcionais e sua apresentação, preservando os demais fluxos do diário.

Reprovação visual do usuário em 12/12: os painéis e botões planos construídos pela UI perderam o caráter das artes aprovadas. Suspensa a abordagem de desenhar seus contornos em código. Nova direção explicitamente solicitada: duas composições ilustradas completas e campos/hitboxes transparentes sobrepostos; alternância troca sprite e ajusta a área do editor. Antes: Moldura.png vazia, Placa e Outline em ConsultaTerminal. Alvos desta correção: ConsultaTerminal.cs, dois novos PNG/metadados em Resources/Terminal e este plano. Código de execução e histórico permanece como dependência. Backup do componente atual e save em output/terminal-artes. Reversão restrita ao diff desta correção. Conferir áreas em 960/1280 e preservar estado da edição ao trocar imagem.

A tipografia do editor observada em Play era LiberationSans proporcional, enquanto as referências aprovadas usam código monoespaçado. Incluir fonte RobotoMono já distribuída no Editor Unity e sua licença junto aos novos recursos, com asset TMP próprio local ao terminal. Isso atende alinhamento de código/gutter sem alterar fontes dos demais painéis.

Conferência visual em 1280 × 720 demonstrou a nova composição ilustrada fiel às referências. Botão Executar e X da imagem testados por clique real; Ctrl+Enter executa sem inserir linha nova (código do input igual ao snapshot). Histórico usa botão ilustrado recortável próprio. As setas das abas são recortes das duas artes para acompanhar a consulta ativa, pois a composição aberta possui Saída com seta para baixo impressa. Cabeçalho dinâmico centralizado nas regiões livres com autoajuste para nomes longos e estado Executando.

Encerramento da correção ilustrada em 12/12/2026: conferidos foco/saída em 960 × 540 e 1280 × 720, além de saída em 1024 × 768. Capturas reais em output/terminal-artes/{foco-960,saida-960,foco-1280,saida-1280,saida-4x3}.png. Game View em escala de visualização 1x; em 1280 a captura da janela mostra viewport completo. Canvas/Scaler compartilhado sem alterações, referência 1920 × 1080, match 0,5; escala efetiva 0,5 em 960 × 540. Ilustração inteira enquadrada; campos dinâmicos e controles alinhados nas regiões livres nas capturas verificadas. Nenhuma aprovação visual do usuário presumida.

Montagem persistente em scripts e Resources, sem editar/salvar cenas ou Canvas.prefab. Moldura.png vazia criada nesta execução foi removida junto ao próprio .meta, por não ser mais consumida. Recurso RobotoMono e licença incluídos; compilação do Editor sem falha e diff --check sem erros. A versão nova voltou a executar print(100) e apresentou 100 após reiniciar Play. Save comparado ao backup em output/terminal-artes/save.json com SHA-256 idêntico; nenhuma restauração necessária. Backup anterior em output/terminal-expansivel preservado.

Unity deixado em CasaLip, cena limpa, Play ativo, Game View 1280 × 720, terminal com Saída aberta e código demonstrativo marcador = 37 / print(100). Encerrar Play antes de qualquer próxima alteração persistente. Próximos passos: aprovação visual desta composição, teste pela interação de um terminal de interior e teste da build WebGL. Caderno persistente continua adiado. Não publicar nem declarar aceite integrado enquanto esses itens estiverem pendentes.
