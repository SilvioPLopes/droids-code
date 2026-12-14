# Trilhas aprovadas de Droids Code

Aprovadas pelo autor em 13/12/2026. Não escolher pelos nomes genéricos dos downloads: a seleção foi conferida por SHA-256.

| Cena | Título | Arquivo | Duração | SHA-256 |
|---|---|---|---|---|
| MainMenu — tema inicial | Primeira Luz | Menu_PrimeiraLuz.wav | 1min30 | 38FE95BA49E4FCCDA5091A5281022118B5C2E00FCA8AF3AC6AE9FA81070794C0 |
| City, CasaLip e todos os Interior_ — cidade e interiores urbanos | Luzes de Ferrovale | Cidade_LuzesDeFerrovale.wav | 3min | 06FB185C43A51857BAFC1429E61323487051941E60AFD40A3C76C1BF8D2BBB2F |
| Game — vale | Ecos de Sucata | Vale_EcosDeSucata.wav | 3min | B9FC82A9604725553C78B332E0385F41AB6AD15C2AD7AEA8B1BEE820C4EDD0EF |
| Battle — combate | Pulso de Perigo | Batalha_PulsoDePerigo.wav | 2min | 5C82B7ACD2FE8D5CDCE77726320DE96983E0F3248DE3639E2C049A9F0882BEE9 |

Reprodução: MusicaCidadeVale, uma fonte 2D persistente, volume inicial 0,12, loop e fade. City e seus interiores compartilham a mesma faixa, sem reiniciar na passagem por portas/andares. GameOver e cenas sem rota permanecem sem estas faixas. Montagem, transições e volume testados e aprovados pelo autor no Unity em 13/12/2026. Qualificação na nova build WebGL permanece pendente (#28); não confundir o aceite no Editor com publicação.

Origem: gerações do Stable Audio 3 na conta do autor. Fontes e prompts preservados, respectivamente, em output/audio-cidade-longa-20261213/, output/audio-batalha-20261213/ e output/audio-batalha-urgente-20261213/. A segunda foi criada como candidata de batalha, mas aprovada para o vale: não confundir seu nome histórico com sua função final. O lote retrô rejeitado não foi importado.

Primeira Luz usa a primeira composição de 90 segundos, preservada em output/audio-cidade-20261213/. É uma faixa diferente da cidade de 3 minutos. Usuário aprovou seu uso como tema do menu em 13/12/2026. Inventário da montagem urbana: CasaLip + 31 cenas Interior_ habilitadas; novas cenas com esse prefixo herdam a música da cidade por convenção.

Licença: os painéis da plataforma e a documentação consultada informavam permissão de uso comercial inclusive em jogos no plano Free, sujeita aos termos do serviço. Proveniência detalhada nos manifestos originais; referência consultada: https://kb.stability.ai/knowledge-base/stable-audio-commerical-and-usage-licensing . Não implica exclusividade ou garantia de proteção autoral.

Preservar arquivos .meta e GUIDs ao mover/renomear assets. Registro vigente e testes: docs/planos-implementacao/2026-12-03-proxima-versao-e-publicacao-web.md, seção de consolidação do áudio. Entrega concluída no GitHub: https://github.com/SilvioPLopes/droids-code/issues/92 . Teste de volume com participante (#32) continua separado do aceite do autor.
