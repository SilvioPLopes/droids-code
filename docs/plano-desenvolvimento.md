# Plano de desenvolvimento

<a id="estado-atual--12122026"></a>

<a id="estado-atual--13122026"></a>

## Estado atual — 14/12/2026

Ponto de entrada para o estado vigente. As tabelas e retomadas de outubro abaixo são referências datadas; decisões posteriores dos planos vinculados prevalecem. Última reconciliação de campos do [GitHub Projects](https://github.com/users/SilvioPLopes/projects/1):12/12; sprint atual Iteration3,13–26/12. Diário #17 e música #92 concluídos; #91 visual do vale (Alta), #90 Lua, #28 candidata e #23 percurso continuam abertos. Em14/12 foram atualizadas as issues #28/#90, criada #93 exploração e concluída #94 apresentação da página. Campos/status do quadro ainda precisam refletir essa entrega; não confundir issue atualizada com Project atualizado. Os60 casos de usabilidade continuam Backlog/sem Sprint. [Revisão inicial datada do quadro](planos-implementacao/2026-11-14-matriz-usabilidade-gestao.md#resultado-confirmado--12122026).

**Execução autônoma de13–14/12:** candidata WebGL gerada, ZIP íntegro de221.787.127bytes enviado/aceito pelo itch.io; selecionado para navegador, versão antiga preservada oculta. Inicialização hospedada pendente: revisão automática bloqueou a conferência por limite de uso, sem executar a ação. No Chrome local passaram limites finitos Lua/recuperação/API legítima/comando de pontos removido, puzzle do gerador, diário, salvar/fechar/reabrir/carregar e atravessar a saída até City. Página pública ganhou apresentação, controles, créditos/divulgação IA e paleta verde/cobre, conferida após reload. Quatro descobertas opcionais implementadas, integração/API testada nas quatro cenas e input real de exame no salão cívico; nove propostas restantes, incluindo quatro suspensas. [Resultado, pacote/hash e próximos recortes](planos-implementacao/2026-12-03-proxima-versao-e-publicacao-web.md#retomada-vigente--fechamento-autônomo-de-14122026) · [Matriz única das13 descobertas](planos-implementacao/2026-12-13-exploracao-recompensas.md). Aceites de participante/visual/percurso completo permanecem separados.

**Meta para 15/12, atualizada pelo autor:** **P1 — visual do vale (Game)**, com comparação no enquadramento real e aprovação visual antes da apresentação. Mantidos candidata confiável, página itch.io e auditoria do percurso completo. [Escopo, cobertura e estado da retomada](planos-implementacao/2026-12-03-proxima-versao-e-publicacao-web.md#auditoria-de-ponta-a-ponta--nova-orientação-de-12122026). A leitura nominal cobre todas as quests/puzzles/cenas; gameplay até boss e cobertura visual completa continuam pendentes. Battle tem problemas próprios de enquadramento/sprite, separados do vale. Trilha sonora entregue e aprovada em 13/12; novos andares e reformulação educativa ficam para depois. Nenhuma correção visual aplicada nesta retomada.

**Trilha sonora — entregue, testada e aprovada pelo autor em 13/12/2026.** Uma fonte 2D, volume inicial de 12%, loop e troca suave; cidade e interiores preservam a reprodução nas portas/andares.

| Cenário | Música | Duração |
|---|---|---|
| MainMenu | Primeira Luz — primeira composição instrumental | 1min30 |
| City, CasaLip e 31 interiores urbanos | Luzes de Ferrovale | 3min |
| Game — vale | Ecos de Sucata | 3min |
| Battle | Pulso de Perigo | 2min |

GameOver e cenas sem rota ficam sem estas faixas. Arquivos, assinaturas e proveniência em [Assets/Resources/Audio/LEIA-ME.md](../Assets/Resources/Audio/LEIA-ME.md). [Entrega #92 concluída](https://github.com/SilvioPLopes/droids-code/issues/92) na sprint atual; [candidata WebGL #28](https://github.com/SilvioPLopes/droids-code/issues/28) continua pendente, incluindo áudio após interação, volume e custo de carregamento. [US-003/#32](https://github.com/SilvioPLopes/droids-code/issues/32) segue aberto para teste observado do slider. O aceite musical no Unity permanece válido; as quatro faixas estão incluídas na candidata nova. Atividade de áudio no Chrome/City foi indicada pela aba, sem nova escuta de mix/loops.

| Frente | Situação atual | Fonte de detalhe |
|---|---|---|
| Terminal Lua | Interface ilustrada expansível, Saída/Variáveis/Histórico, retorno pelo diário, preservação de edição e correções de recorte/colagem testados no Editor e aprovados pelo usuário em 12/12. Gabarito da casa conclui o puzzle e destranca a porta. | [Plano e evidências](planos-implementacao/2026-12-11-terminal-paineis-dinamicos.md) |
| Diário e Apollo | Arte integrada com textos dinâmicos; objetivos concluídos e terceira dica repetida implementados. Estados ativos/concluídos e rolagem validados por API/input no Editor. Percurso completo de missão com NPC continua separado. | [Plano do diário](planos-implementacao/2026-12-09-diario-apollo.md) |
| Controles | Janela ilustrada com fundo preto, acesso H, X/Voltar/Esc e bloqueio de movimento enquanto aberta. Composição aplicada e controles conferidos no Editor. | [Plano dos controles](planos-implementacao/2026-12-09-tutorial-controles.md) |
| Distribuição web | Candidata14/12 enviada/aceita; versões identificadas por ZIP/hash no plano. QA local de Lua/UI/puzzle/persistência passou; smoke hospedado e demais gates de browser continuam discriminados. | [Plano de publicação](planos-implementacao/2026-12-03-proxima-versao-e-publicacao-web.md) |

Revisão do checklist após o commit 7bb5b70: escopo documental restrito a este resumo e à indicação de aceite no plano do terminal. Fontes de leitura: planos atuais, validação dos dez puzzles, matriz do Apollo e declaração/registro da API Lua. Nenhum teste novo, alteração de código, cena, save ou quadro remoto nesta revisão. Reversão pelo diff documental posterior ao commit; preservar alterações locais de configuração. Checkboxes de montagem nos registros históricos não reabrem trabalho já comprovado.

### Checklist vigente do próximo ciclo

- [x] **P1 — Comando de teste na produção.** Método removido da API e da ajuda; chamadas recusadas sem mudar pontos, comandos legítimos preservados no Editor e Chrome local. Incluído no pacote novo selecionado no itch; conferência hospedada separada. [Implementação e testes](planos-implementacao/2026-10-30-estabilidade-lua-loja-game-over.md#execução-vigente--12122026--api-pública-e-memória).
- [ ] **P1 — Qualificar memória em WebGL.** Proteção e recuperação passaram no Editor e na candidata WebGL local com laços finitos de string/tabelas; API legítima preservada e comando de pontos recusado. Candidata enviada/aceita; conferência hospedada em curso. Não representa teto do heap total Unity. [Limites, evidências e pendências](planos-implementacao/2026-10-30-estabilidade-lua-loja-game-over.md#execução-vigente--12122026--api-pública-e-memória).
- [ ] **Integração do terminal compartilhado.** Conferir um terminal de interior e terminal livre pelas entradas normais, incluindo diário/retorno, fechamento e liberação do movimento. Não repetir o aceite visual ou a solução da casa já aprovados. [Checklist da interface](planos-implementacao/2026-12-11-terminal-paineis-dinamicos.md#ordem-de-implementação-e-validação).
- [ ] **Missões e Apollo no percurso real.** Conversar com NPC, observar o objetivo mudar, avançar de etapa e conferir a sequência 1/2/3/3, entrega e repetível. Estados artificiais por API já validaram a UI; a jornada completa e as rotas de facção ainda precisam de verificação. [Diário](planos-implementacao/2026-12-09-diario-apollo.md) · [Matriz das falas](planos-implementacao/2026-12-09-matriz-falas-apollo.md#evidência-e-continuidade).
- [ ] **Soluções alternativas dos puzzles.** As dez soluções oficiais e a rejeição de constantes já passaram em 74 verificações isoladas. Conferir a limitação conhecida de calcular em variável auxiliar e copiar o resultado ao final, antes de afirmar que toda solução Lua equivalente é aceita. [Validação pedagógica](planos-implementacao/2026-12-11-validacao-dos-puzzles.md).
- [ ] **Fechar qualificação da candidata WebGL.** Build gerada/enviada/aceita, com hash e fontes congeladas; puzzle/save/reabertura/porta passaram no Chrome local. Faltam player hospedado, colagem/atalhos, textos extensos, demais contextos de terminal e áudio por cenário no browser. [Resultado e gates atuais](planos-implementacao/2026-12-03-proxima-versao-e-publicacao-web.md#retomada-vigente--fechamento-autônomo-de-14122026).
- [ ] **Quatro descobertas opcionais.** Lógica/integração compiladas e testadas; percorrer os locais, recolher pela UI, revisitar e avaliar legibilidade antes de ampliar o lote. [Matriz e roteiro](planos-implementacao/2026-12-13-exploracao-recompensas.md) · [#93](https://github.com/SilvioPLopes/droids-code/issues/93).

Depois deste ciclo: caderno persistente “Anotar código”, bonificação sem dicas e consistência das imagens continuam propostas de evolução. A criação da matriz de falas, a interface do diário, os controles e o terminal já foram implementados; testes novos devem visar as lacunas acima.

Arquitetura vigente em [interface](contextos/sistemas/interface.md) e [CasaLip](contextos/cenas/casalip.md). Evidências detalhadas permanecem nos planos de cada tarefa, sem replicá-las aqui. Histórico de entregas e matrizes em [docs/entrega](entrega/README.md).

## Referências históricas de planejamento

**Revisão:** atualização leve em 23/10/2026. Consulte primeiro o [índice](indice-trabalho.md). Este arquivo prioriza trabalho; comportamento e evidências permanecem nos contratos/planos vinculados. Os registros de17/10 abaixo continuam históricos quando houver atualização posterior explícita.

**Frente atual — 28/10/2026:** este plano continua orquestrando as prioridades. [Portas, interiores e mapas](planos-implementacao/2026-10-28-portas-interiores-e-mapas.md) reúne a instalação dos acessos coletados, famílias de interiores com referência em CasaLip e melhoria de City/vale/Battle para detalhe adequado no zoom real, avaliando 4K/8K e importação efetiva. Casas 3/4 e 5/6 serão moradias separadas, conforme decisão do usuário; os dois conjuntos provisórios mantêm acessos independentes até definição dos interiores. Não encerra testes históricos nem autoriza mudar geometrias ou UI para compensar a arte.

**Retomada atual — menus, reutilização e próximos cenários:** menus ilustrados de mundo/terminal/loja/Bag/Status/Droid estão integrados, com limites de input/aceite visual nos planos próprios. Equipamentos por terminal e save v7 foram implementados e testados em fixtures; ainda falta percurso real entre sessões. Conferência estática de prefabs e escopo futuro de Game/vale e Battle na [atualização da auditoria](planos-implementacao/2026-10-17-auditoria-cenas.md#atualização-documental-e-reutilização--23102026). Isso não encerra pendências da casa/combate nem autoriza refazer cenas agora. O [plano de melhorias](planos-implementacao/melhorias/README.md) é backlog complementar, reconciliado com estas entregas.

**Foco acordado para a retomada:** finalizar a demo por partes, começando pela CasaLip e aproveitando o trabalho existente. As correções locais estão implementadas, com validação parcial na [revisão de 17/10](revisoes/casalip-validacao-2026-10-17.md): introdução, casos inválidos, sucesso por 100/mundo e duas revisitas passaram por API; seis fixtures passaram novamente, com captura 1280 legível e oito direções por API. Ainda faltam reinício/load, sucesso integrado por menu/laço/diálogo ocupado, 1920/narração/fala longa e input real. A [revisão da casa](revisoes/casalip.md) separa esses resultados do diagnóstico anterior. Caminhos e chaves ficam no [índice de trabalho](indice-trabalho.md).

**Coleta histórica de 16/10, 22h57–23h01:** [capturas e diagnóstico](problemas/casalip-apresentacao-dialogo.md) confirmaram a falha de revisita e detalharam `UI-003/VIS-001`. Em 17/10, controlador local, flags separadas, associação persistente, UI/contexto, sucesso `casa_porta_apollo`, layout e artes disponíveis foram implementados. A matriz tem resultados parciais, sem encerramento global. O usuário interrompeu Computer Use com Escape; input real não foi aprovado. O save original foi restaurado via MCP com SHA-256 igual ao backup.

## Prioridades e estados

Produção atual de interiores por fachada e contagem reconciliada: [concepção de Ferrovale](planos-implementacao/2026-10-28-concepcao-interiores-ferrovale.md), subordinada ao plano de portas/interiores/mapas. Aceites visuais das bases não comprovam montagem em cena; arte da prefeitura/mansão tem escopo próprio.

- **P1:** integridade de progresso, continuidade do jogo ou risco de travamento.
- **P2:** integração funcional e cobertura de validação.
- **P3:** organização e apresentação sem bloqueio atual comprovado.
- **Confirmado:** evidência de código/configuração ou execução especificada na tarefa.
- **Em investigação:** existe hipótese, mas a causa ou o comportamento precisa de teste.
- **Não reproduzido:** o sintoma relatado não foi confirmado; não há correção atribuída.
- **Proposto:** melhoria ainda sem implementação; não equivale a decisão de design aprovada.
- **Implementado; validação em andamento:** código/montagem alterados; faltam critérios de execução identificados no registro.
- **Concluído:** critérios atendidos, com resultado e evidência registrados.

## Primeiro ciclo: estado, UI e persistência

| ID | Prioridade e estado | Trabalho | Dependência | Critério de conclusão |
|---|---|---|---|---|
| INT-001 | P1 — C05 passou em duas revisitas por API; C06 pendente | [Retorno à CasaLip](problemas/casalip-retorno-porta-trancada.md): nova porta/terminal/referências válidos e save inalterado nas duas revisitas, sem repetição. | Nenhuma. | Resolver → City → CasaLip duas vezes; porta e terminal válidos; salvar, reiniciar e carregar mantém a conclusão. Ver VAL-02/03. |
| HIS-001 | P1 — separação confirmada por API; migração fixture OK; validação de City pendente | Introdução sem conclusão e resolução por 100 confirmadas. Legado verdadeiro preservado com ambiguidade registrada. | Coordenar com INT-001. | Em sessão nova, conversar não conclui puzzle; resolver grava conclusão; progressão de City continua acessível. |
| HIS-003 | P1 — risco de progressão por leitura; percurso não validado | Confirmar e integrar a fonte de pontos anterior ao portão que exige técnica extra. O orçamento inicial é zero; a correção de persistência da casa não adicionou pontos para técnicas. | HIS-001 e desenho de onboarding. | Uma sessão nova aprende técnica mínima antes de sair de City usando a rota normal, sem comando de teste. Ver VAL-06. |
| UI-001 | P1 — recorte CasaLip implementado, fixtures OK; validação global pendente | Abertura/fechamento de terminal/diálogo e origem do menu corrigidos. Conferir input real e demais painéis/caminhos de load. | Testar junto de INT-001. | Cada painel adquire/libera seu bloqueio uma vez; contador zero sem painéis; sessão Lua não reinicia durante digitação. Ver VAL-04. |
| SAVE-001 | P1 — implementado; fixtures/API OK, percurso real pendente | Save v7 guarda quatro peças/ID/raridade/bônus; serviço de troca/devolução e comandos do terminal. [Entrega](planos-implementacao/2026-10-23-droid-ilustrado.md). | Legados sem peças migram vazios; sem recuperação presumida. | Grava/leitura em instância nova passou; falta encerrar/reabrir pelo jogo e conferir menu/quantidades. Ver VAL-07. |
| SAVE-002 | P1 — checkpoint implementado; validação final pendente, suspensa a pedido | Checkpoint de entrada na exploração; vitória/fuga consolidam na origem; legado Battle recusado. [Entrega e limites](planos-implementacao/2026-10-17-auditoria-cenas.md). | Teste real de retomada; SAVE-001 continua separado. | Interromper/retomar e encerrar combate não produzem batalha sem contexto, retorno incorreto ou recompensas duplicadas. Ver VAL-08/09. |
| TER-001 | P1 — limitação de código confirmada | Limitar execução de Lua para que loops sem fim não bloqueiem a aplicação. | Escolher mecanismo compatível com MoonSharp e WebGL. | Código que excede o limite é interrompido com feedback, preservando a responsividade. Não testar loop infinito antes de existir proteção. |
| TER-002 | P2 — correção implementada; validação final em andamento | [Diagnóstico anterior do log inativo](problemas/terminal-log-painel-inativo.md): painel ativa antes do log e coroutine exige componente ativo. | Pode acompanhar UI-001. | Abrir pelo mundo e menu não gera o erro; primeira mensagem e rolagem ficam corretas. Ver VAL-04. |
| OBS-001 | P3 — não reproduzido | Observar eventual travamento permanente do Player. | Reabrir investigação somente com reprodução/evidência. | Registrar sequência, input, MenuAberto, contador, Rigidbody2D, colisões e Console antes de atribuir causa. Sem correção definida. |

Pendências desse ciclo: C06 e integração/input/visual da CasaLip; HIS-003, percurso real de SAVE-001/SAVE-002 e TER-001. A ordem da próxima sessão depende do recorte escolhido no bloco de retomada atual; não repetir fixtures aprovadas sem mudança relevante.

## Segundo ciclo: completar as integrações do Ato 1

| ID | Prioridade e estado | Trabalho | Dependência | Critério de conclusão |
|---|---|---|---|---|
| HIS-002 | P2 — parcial; quatro falas CasaLip passaram pela origem mundo/API | Sucesso e reexecução sem repetição confirmados; integração menu/laço/diálogo ocupado pendente. Demais triggers seguem o [guia](guias/montagem-ato-1.md). | Primeiro ciclo; conferir roteiro vigente. | Percurso principal é alcançável, flags são coerentes e revisitas não repetem recompensas. Ver VAL-05/06/10. |
| QUEST-001 | P2 — integração ausente | Ligar diário ao menu, oferta/entrega de NPC e eventos de conversa/vitória. Definir se precisa de GatilhoDeQuest. | HIS-001 e eventos de gameplay. | Aceitar → progredir → entregar funciona e persiste; missões automáticas não dependem de abrir o diário. |
| NPC-001 | P2 — proposto | Organizar NPCs por identidade, diálogo, condições e prefab; mapear dados do catálogo para objetos reais. | HIS-002/QUEST-001. | Cada NPC montado tem referência de identidade e uma origem de interação; indicadores e falas correspondem ao estado. |
| NPC-002 | P2 — proposto | Implementar deslocamento/rotina somente após definir horários, pontos de destino e tratamento durante diálogo. | NPC-001 e decisão de design. | NPC chega a destinos válidos, pausa interação/movimento conforme regra e retoma sem atravessar colisões. |
| COM-001 | P2 — pendência de design e código | Definir empilhamento/renovação/bloqueio de efeitos e limpeza ao terminar batalha. | Decisão explícita de comportamento. | Aplicações repetidas seguem a regra escolhida; efeitos não vazam indevidamente para outra luta. |
| COM-002 | P2 — encerramento/fuga e retorno implementados; validação final pendente | Bloqueio de ações após fuga, saída única e limpeza de contexto implementados no recorte da auditoria. Consumir PermiteFugir/EhUnico/EhChefe continua pendente. | SAVE-002 e HIS-002. | Restrições de chefe/único são respeitadas e o próximo encontro não herda flag/inimigo indevido. |
| LOJA-001 | P2 — divergência entre catálogo e UI | Aplicar preço de venda e restrições de itens; definir autosave de transações. | Política de persistência. | Itens de missão/facção protegidos; preço da UI corresponde ao recebido; reinício conserva a transação. Ver VAL-07. |
| TER-003 | P2 — integração ausente | Expor ajuda pedagógica do CatalogoDeLicoes na API do terminal. | Definir comandos e mensagens. | Comando documentado retorna conteúdo válido, lida com tópico desconhecido e aparece na ajuda da UI. |
| TEST-001 | P2 — parcial: harness CasaLip implementado, primeiros checks OK | Harness Editor manual cobre UI, contexto, migração e estrutura da casa; ampliar cobertura conforme fluxos corrigidos. | Interfaces testáveis; isolamento de aleatoriedade quando necessário. | Testes verificam regras e regressões relevantes; resultados são registrados com versão/commit. |

## Organização e acabamento

| ID | Prioridade e estado | Trabalho | Critério de conclusão |
|---|---|---|---|
| EST-001 | P3 — proposto | Redistribuir Scripting por responsabilidade, preservando `.meta` e referências. | Estrutura aprovada, compilação e cenas verificadas; contexto atualizado com os caminhos reais. |
| EST-002 | P3 — proposto | Extrair itens/recompensas de BattleManager; reduzir dependências diretas de UI/estado global; revisar invariantes de domínio. | Regras cobertas por testes; comportamento existente preservado. |
| EST-003 | P3 — proposto | Confirmar referências e remover ItemConsumivel legado; decidir uso de CustoResistenciaPorNivel. | Busca e validação sem consumidores restantes antes de remoção. |
| UI-002 | P3 — menus de exploração integrados; aceite final por painel pendente | Bag/Loja/Status/Droid/mundo/terminal ilustrados; ícones por27IDs exclusivos. Battle segue em UI-004. | Conferir planos de cada menu e input real, sem declarar aprovação global por compilação. |
| PREFAB-001 | P2 — base e 22 instâncias City salvas em 28/10; destinos/input pendentes | Prefab base reutilizado em 21 acessos de prédio + saída superior, preservando duas transições existentes. [Montagem e próximos passos](planos-implementacao/2026-10-28-portas-interiores-e-mapas.md). Loja, diálogo e painel Battle independentes continuam pendentes. | Configurar interiores/destinos e validar alinhamento/entrada/retorno; preservar referências e callbacks. |
| VIS-002 | P2 — parcial; Vale testado/aprovado pelo usuário em 31/10; City rejeitada e demais aceites pendentes | Escopo ampliado pelo usuário em 28/10: melhorar City, vale e fundo Battle, avaliando 4K/8K, e criar famílias de interiores com base em CasaLip. Vale: mapa 4x integrado e alterações de gatilho/Player aprovadas pelo usuário; detalhes e evidências no [plano coordenado](planos-implementacao/2026-10-28-portas-interiores-e-mapas.md). | Fechar os aceites restantes de City/Battle/interiores no zoom real; não alterar geometria, colisão, spawn, portas ou UI sem autorização. Dimensão do arquivo não substitui aceite visual. |
| UI-004 | P2 — direção do usuário; análise/composição futura | Refazer apresentação de Battle com sinergia dos menus atuais e preservar todas as ações/log/retorno. | HUD/listas/energia legíveis e acessíveis; callbacks, bloqueio após fim e checkpoint preservados. |
| COM-003 | P2 — proposta separada do layout | Evoluir ação única de InimigoFixo para padrões anunciados; corresponde a COM-05 no plano de melhorias. | Um inimigo piloto com ciclo previsível, turnos/efeitos corretos e balanceamento avaliado antes de expandir. |
| UI-003 | P2 — captura 1280 legível; 1920/narração/fala longa pendentes | [Janela de diálogo da CasaLip](problemas/casalip-apresentacao-dialogo.md): âncoras, escala unitária, nome/retrato e Canvas escalável ajustados. | Janela ampla e legível, texto paginado sem corte e moldura/retrato proporcionais em pelo menos duas resoluções. |
| VIS-001 | P2 — assets/oito direções por API OK; input real/física pendentes | [Sprites/retratos CasaLip](problemas/casalip-apresentacao-dialogo.md): Lip com arte disponível e Apollo idle/retrato LPC provisório, etiqueta no mundo. | Assets escolhidos coerentes no mapa e retrato; nome acompanha Apollo sem sobrepor a UI; componentes e referências do Player preservados. |
| UX-001 | P2 — pendente | Validar onboarding e adequação pedagógica com jogador iniciante. | Registrar entendimento, bloqueios e evidência de aprendizado; considerar que valor final de variável não comprova uso de while/if. |
| BAL-001 | P3 — pendente | Playtesting de custos, preços, XP e dificuldade. | Alterações de balanceamento justificadas por resultados, preservando todas as rotas de facção. |
| LIC-001 | P3 — pendente de confirmação | Confirmar licença e adicionar arquivo correspondente se aprovado pelo responsável. | README e arquivo de licença concordam; licenças dos assets/dependências são consideradas. |
| DOC-001 | Concluído — 16/10/2026 | Consolidar documentação e preservar originais. | 98 links relativos e nomes conferidos; inventário de 59 scripts reconciliado; oito originais preservados byte a byte; 183 arquivos protegidos idênticos à linha de base desta tarefa. |

O [problema de fundo de Battle](problemas/battle-fundo-nao-renderiza.md) permanece **contornado** conforme relato histórico; uma correção de causa raiz ainda não foi demonstrada. Reavaliar sua prioridade se voltar a afetar o jogo.

## Propostas de longo prazo

Som ambiente, feedback de combate, transições visuais, múltiplos slots de save, Estalagem/Ferreiro, Apollo Debugger com destaque de linha, ScriptableObjects/Factory e Cartuchos de Código continuam propostas. Desequipar pelo terminal já foi implementado no recorte SAVE-001; camadas vestíveis no corpo ainda dependem de arte compatível. Modo Puzzle separado requer demonstrar necessidade não coberta pelo verificador atual.

## Pendências antigas reconciliadas

| Registro antigo | Estado que substitui a pendência |
|---|---|
| EscreverNoLog ausente | Método público presente em TerminalUIManager; não há mais essa divergência de contrato. Não equivale a uma compilação nova do projeto. |
| HIT/FLEE e crítico sem confirmação | Implementados em Droid; constantes lidas em TabelaDeCombate. |
| Catálogos com 10 quests/13 NPCs | Código atual contém 18 quests/16 definições de personagens. |
| Colar itens de facção manualmente | Entradas já existem no CatalogoDeItens; conferir obtenção e proteção na integração. |
| Verificador descrito apenas como v1 | v2 por Id é vigente, com fallback manual. |
| ItemConsumivel possivelmente alimentando batalha | BattleManager atual lê inventário/CatalogoDeItens; legado é candidato de EST-003. |
| Drop possivelmente perdido após Loja | AplicarRecompensas existe e salva; ids e valores de conteúdo ainda exigem validação. |
| Vitória/derrota detectada só no participante óbvio | BattleManager atual verifica ambos nos dois fluxos de ataque. |

## Como encerrar uma tarefa

Registrar ID, alteração, arquivos envolvidos, data, commit/base com alterações locais e testes executados. Atualizar a seção correspondente do contexto e o guia afetado; o detalhe de um bug fica no relato, sem duplicação completa aqui. Teste planejado continua pendente até existir resultado observado.
