using System.Collections.Generic;
using DroidsCode.DroidCore;
using MoonSharp.Interpreter;

namespace DroidsCode.Scripting
{
    // Fachada exposta ao Lua no terminal (fora de batalha). O MoonSharp NUNCA
    // registra Droid diretamente — so esta classe, que valida pontos antes de
    // aplicar qualquer mudanca. Ver CORRECAO_ARQUITETURA_TERMINAL_MENU.md.
    public class TerminalDroidApi
    {
        private readonly Droid _droid;
        private readonly GerenciadorDeEstado _estado;
        private Dictionary<string, int> inventarioAntes;
        private Dictionary<TipoDePeca, DroidPart> pecasAntes;
        private int hpAntes;
        private readonly List<string> _logDaSessao = new List<string>();
        private int maximoLinhas = 100;
        private int maximoCaracteres = 512;
        private bool saidaTruncada;
        internal bool HouveAlteracoesNoDroid { get; private set; }

        public TerminalDroidApi(Droid droid, GerenciadorDeEstado estado = null)
        {
            _droid = droid;
            _estado = estado;
        }

        public bool Equipar(string idItem)
        {
            if (_estado == null || _estado.DroidDoJogador != _droid) { Registrar("Inventário indisponível neste terminal."); return false; }
            bool sucesso = ServicoDeEquipamento.TentarEquipar(_estado, idItem, out var mensagem);
            HouveAlteracoesNoDroid |= sucesso;
            Registrar(mensagem); return sucesso;
        }

        public bool Desequipar(string nomeSlot)
        {
            if (_estado == null || _estado.DroidDoJogador != _droid) { Registrar("Inventário indisponível neste terminal."); return false; }
            string normalizado = (nomeSlot ?? "").Replace("ç", "c").Replace("Ç", "C");
            if (!System.Enum.TryParse<TipoDePeca>(normalizado, true, out var slot) || !System.Enum.IsDefined(typeof(TipoDePeca), slot))
            { Registrar("Slot inválido. Use cabeca, tronco, braco ou perna."); return false; }
            bool sucesso = ServicoDeEquipamento.TentarDesequipar(_estado, slot, out var mensagem);
            HouveAlteracoesNoDroid |= sucesso;
            Registrar(mensagem); return sucesso;
        }

        public string ListarPecas()
        {
            var texto = new System.Text.StringBuilder("Peças disponíveis (ID | nome | slot | quantidade):\n");
            if (_estado != null && _estado.DroidDoJogador == _droid)
                foreach (var kv in _estado.Inventario)
                {
                    var item = CatalogoDeItens.Obter(kv.Key);
                    if (kv.Value > 0 && item != null && item.Tipo == TipoDeItem.Equipavel)
                        texto.AppendLine($"{item.Id} | {item.Nome} | {item.SlotDePeca} | x{kv.Value}");
                }
            texto.AppendLine("Instaladas:");
            foreach (TipoDePeca slot in System.Enum.GetValues(typeof(TipoDePeca)))
            {
                var p = _droid.ObterPeca(slot);
                texto.AppendLine($"{slot}: {(p == null ? "Vazio" : p.Nome + " [" + p.IdItem + "]")}");
            }
            var resultado = texto.ToString(); Registrar(resultado); return resultado;
        }

        internal void IniciarExecucaoEquipamentos()
        {
            if (_estado == null || _estado.DroidDoJogador != _droid) return;
            inventarioAntes = new Dictionary<string, int>();
            foreach (var kv in _estado.Inventario) inventarioAntes[kv.Key] = kv.Value;
            pecasAntes = new Dictionary<TipoDePeca, DroidPart>();
            foreach (TipoDePeca slot in System.Enum.GetValues(typeof(TipoDePeca))) pecasAntes[slot] = _droid.ObterPeca(slot);
            hpAntes = _droid.Hp;
        }

        internal void ConcluirExecucaoEquipamentos(bool sucesso)
        {
            if (!sucesso && inventarioAntes != null)
            {
                _estado.CarregarInventario(inventarioAntes);
                foreach (var kv in pecasAntes) _droid.EquiparPeca(kv.Key, kv.Value);
                _droid.Hp = System.Math.Min(hpAntes, _droid.HpMax);
                Registrar("Execução interrompida: alterações de equipamento e inventário desfeitas.");
            }
            inventarioAntes = null; pecasAntes = null;
        }

        // Ex. Lua: droid.subirAtributo("For", 1)
        public bool SubirAtributo(string nomeAtributo, int quantidade)
        {
            if (quantidade <= 0)
            {
                Registrar("Falha: quantidade deve ser maior que zero.");
                return false;
            }

            if (!System.Enum.TryParse(nomeAtributo, ignoreCase: true, out TipoAtributo atributo))
            {
                Registrar($"Falha: atributo '{nomeAtributo}' não existe.");
                return false; // nome de atributo invalido — nao lanca excecao, so recusa
            }

            int custo = quantidade * TabelaDeCustos.CustoUpgradeAtributo;

            if (custo > _droid.Pontos.PontosDisponiveis)
            {
                Registrar($"Falha: '{nomeAtributo}' custaria {custo} pontos, você só tem {_droid.Pontos.PontosDisponiveis}.");
                return false; // pontos insuficientes
            }

            // SALVAGUARDA (17/09/2026 — softlock da primeira tecnica): enquanto
            // o Droid ainda nao tem NENHUMA tecnica alem do Ataque Basico, nao
            // deixa o saldo cair abaixo do custo da tecnica mais barata
            // possivel (NivelDeDano 1, sem efeitos = TabelaDeCustos.
            // CustoDanoPorNivel). Sem isso, um jogador com so 1 ponto (ex:
            // concedido por historia antes da primeira batalha) podia gastar
            // tudo em atributo e ficar sem nenhuma forma de passar por um
            // portao com TrancaPorHistoria.exigirTecnicaConfigurada — e sem
            // reembolso possivel, ja que so tecnica tem "desfazer"
            // (EsquecerTecnica), nao atributo. Deixa de se aplicar sozinha
            // assim que a primeira tecnica extra e aprendida.
            bool aindaSemTecnicaExtra = _droid.TecnicasConfiguradas.Count <= 1;
            if (aindaSemTecnicaExtra)
            {
                int saldoAposGasto = _droid.Pontos.PontosDisponiveis - custo;
                if (saldoAposGasto < TabelaDeCustos.CustoDanoPorNivel)
                {
                    Registrar($"Falha: gastar {custo} ponto(s) em '{nomeAtributo}' deixaria só {saldoAposGasto} — não dá pra aprender nenhuma técnica depois (a mais barata custa {TabelaDeCustos.CustoDanoPorNivel}). Aprenda sua primeira técnica antes de investir tudo em atributo.");
                    return false;
                }
            }

            _droid.Pontos.TentarGastar(custo); // saldo ja validado acima — sempre bem-sucedido aqui
            AplicarUpgrade(atributo, quantidade);
            HouveAlteracoesNoDroid = true;
            Registrar($"Sucesso: {nomeAtributo} +{quantidade} (custou {custo} pontos).");
            return true;
        }

        // Ex. Lua: droid.aprenderTecnica("Soco de Sobrecarga", 3)
        public bool AprenderTecnica(string nome, int nivelDeDano)
        {
            if (string.IsNullOrWhiteSpace(nome) || nivelDeDano <= 0 ||
                nivelDeDano > TabelaDeCustos.NivelDeDanoMaximo)
            {
                Registrar($"Falha: nome ou nível de dano inválido (máximo {TabelaDeCustos.NivelDeDanoMaximo}).");
                return false;
            }

            // CORRECAO (12/09/2026 — Bug 3): mesma protecao que ja existia em
            // EsquecerTecnica, replicada aqui -- sem isso dava pra
            // sobrescrever o Ataque Basico chamando aprenderTecnica com o
            // mesmo nome (e depois nao tinha como desfazer).
            if (nome == Droid.NomeAtaqueBasico)
            {
                Registrar("Falha: o Ataque Básico não pode ser sobrescrito.");
                return false;
            }

            var tecnica = new TecnicaComposta { Nome = nome, NivelDeDano = nivelDeDano };
            return TentarAprender(tecnica);
        }

        // Ex. Lua: droid.aprenderTecnicaComVeneno("Golpe Toxico", 2, 3, 2)
        // nivelDeDano = dano direto do golpe; danoPorTurno/duracaoEmTurnos = o Envenenamento aplicado no alvo.
        public bool AprenderTecnicaComVeneno(string nome, int nivelDeDano, int danoPorTurno, int duracaoEmTurnos)
        {
            if (string.IsNullOrWhiteSpace(nome) || nivelDeDano <= 0 ||
                nivelDeDano > TabelaDeCustos.NivelDeDanoMaximo ||
                danoPorTurno <= 0 || danoPorTurno > TabelaDeCustos.DanoPorTurnoMaximo ||
                duracaoEmTurnos <= 0 || duracaoEmTurnos > TabelaDeCustos.DuracaoVenenoMaxima)
            {
                Registrar($"Falha: use nível de dano 1–{TabelaDeCustos.NivelDeDanoMaximo}, dano por turno 1–{TabelaDeCustos.DanoPorTurnoMaximo} e duração 1–{TabelaDeCustos.DuracaoVenenoMaxima}.");
                return false;
            }

            // CORRECAO (12/09/2026 — Bug 3): mesma protecao do Ataque Basico
            // replicada aqui (ver AprenderTecnica).
            if (nome == Droid.NomeAtaqueBasico)
            {
                Registrar("Falha: o Ataque Básico não pode ser sobrescrito.");
                return false;
            }

            var tecnica = new TecnicaComposta { Nome = nome, NivelDeDano = nivelDeDano };
            tecnica.EfeitosDeDanoPorTurno.Add(new EfeitoDeDanoPorTurno
            {
                NomeExibicao = "Envenenamento",
                DanoPorTurno = danoPorTurno,
                DuracaoEmTurnos = duracaoEmTurnos
            });

            return TentarAprender(tecnica);
        }

        // Ex . Lua: z
        // nivelDeDano = dano direto do golpe; duracaoEmTurnos = por quantos turnos o alvo perde a ação.
        public bool AprenderTecnicaComStun(string nome, int nivelDeDano, int duracaoEmTurnos)
        {
            if (string.IsNullOrWhiteSpace(nome) || nivelDeDano <= 0 ||
                nivelDeDano > TabelaDeCustos.NivelDeDanoMaximo ||
                duracaoEmTurnos <= 0 || duracaoEmTurnos > TabelaDeCustos.DuracaoStunMaxima)
            {
                Registrar($"Falha: use nível de dano 1–{TabelaDeCustos.NivelDeDanoMaximo} e duração de Stun 1.");
                return false;
            }

            // CORRECAO (12/09/2026 — Bug 3): mesma protecao do Ataque Basico
            // replicada aqui (ver AprenderTecnica).
            if (nome == Droid.NomeAtaqueBasico)
            {
                Registrar("Falha: o Ataque Básico não pode ser sobrescrito.");
                return false;
            }

            var tecnica = new TecnicaComposta { Nome = nome, NivelDeDano = nivelDeDano };
            tecnica.EfeitosDeAtributo.Add(new EfeitoDeAtributo
            {
                // NomeExibicao "Stun" e o unico campo que importa aqui -- e uma
                // flag checada por nome em CombatEngine.EstaAtordoado(), nao
                // um buff/debuff de atributo de verdade. Atributo/Valor ficam
                // no default (For/0) de proposito, pra nao afetar ObterTotal.
                NomeExibicao = "Stun",
                Atributo = TipoAtributo.For,
                Valor = 0,
                DuracaoEmTurnos = duracaoEmTurnos
            });

            return TentarAprender(tecnica);
        }

        // Cobra o custo total da tecnica (dano + efeitos, ver TecnicaComposta.CustoTotal)
        // e registra, se houver pontos suficientes. Compartilhado pelas 3 variantes acima.
        //
        // CORRECAO (12/09/2026 — Bug 4): antes, reaprender um nome ja existente
        // sobrescrevia a tecnica antiga cobrando o custo total de novo -- os
        // pontos investidos na versao anterior sumiam sem reembolso ("perder e
        // recomecar do zero" a cada ajuste). Decisao tomada: BLOQUEAR
        // reaprendizado do mesmo nome aqui, e direcionar pro fluxo correto
        // (MelhorarTecnica, upgrade incremental que cobra so a diferenca).
        // A mensagem de log ja indica ao jogador qual comando usar em vez
        // disso -- serve de dica de uso dentro do proprio terminal.
        private bool TentarAprender(TecnicaComposta tecnica)
        {
            if (_droid.TecnicasConfiguradas.ContainsKey(tecnica.Nome))
            {
                Registrar($"Falha: a técnica '{tecnica.Nome}' já existe. Use droid.melhorarTecnica(\"{tecnica.Nome}\", nivelDeDanoAdicional) para evoluí-la, ou droid.esquecerTecnica(\"{tecnica.Nome}\") antes de reaprendê-la do zero.");
                return false;
            }

            if (!tecnica.TentarCalcularCusto(out int custo))
            {
                Registrar($"Falha: o custo da técnica '{tecnica.Nome}' é inválido ou excede o limite.");
                return false;
            }

            if (!_droid.Pontos.TentarGastar(custo))
            {
                Registrar($"Falha: '{tecnica.Nome}' custaria {custo} pontos, você só tem {_droid.Pontos.PontosDisponiveis}.");
                return false;
            }

            _droid.TecnicasConfiguradas[tecnica.Nome] = tecnica;
            HouveAlteracoesNoDroid = true;
            Registrar($"Sucesso: técnica '{tecnica.Nome}' aprendida (custou {custo} pontos).");
            return true;
        }

        // Ex. Lua: droid.melhorarTecnica("Soco de Sobrecarga", 2)
        // CORRECAO (12/09/2026 — Bug 4): upgrade incremental de uma tecnica ja
        // aprendida -- soma nivelDeDanoAdicional ao NivelDeDano existente e
        // cobra so a DIFERENCA de custo (CustoTotal novo - CustoTotal antigo),
        // nunca o custo cheio de novo. Segue o padrao mais elogiado em ARPGs
        // de referencia (releitar uma gema no PoE e upar, nao apagar e
        // recriar): menos punitivo, sem "sobrescrita silenciosa", e sem
        // reembolso+recompra manual. Efeitos (Veneno/Stun) da tecnica NAO sao
        // alterados por este metodo -- so o nivel de dano direto. Melhorar
        // efeitos fica fora de escopo por ora (nao pedido).
        public bool MelhorarTecnica(string nome, int nivelDeDanoAdicional)
        {
            if (string.IsNullOrWhiteSpace(nome) || nivelDeDanoAdicional <= 0)
            {
                Registrar("Falha: nome ou nível de dano adicional inválido.");
                return false;
            }

            if (nome == Droid.NomeAtaqueBasico)
            {
                Registrar("Falha: o Ataque Básico não pode ser melhorado.");
                return false;
            }

            if (!_droid.TecnicasConfiguradas.TryGetValue(nome, out TecnicaComposta tecnica))
            {
                Registrar($"Falha: a técnica '{nome}' não existe. Use droid.aprenderTecnica(\"{nome}\", nivelDeDano) primeiro.");
                return false;
            }

            int nivelAntigo = tecnica.NivelDeDano;
            long nivelNovoLong = (long)nivelAntigo + nivelDeDanoAdicional;
            if (nivelAntigo <= 0 || nivelNovoLong > TabelaDeCustos.NivelDeDanoMaximo)
            {
                Registrar($"Falha: o nível de dano máximo é {TabelaDeCustos.NivelDeDanoMaximo}.");
                return false;
            }

            if (!tecnica.TentarCalcularCusto(out int custoAntigo) ||
                !tecnica.TentarCalcularCusto((int)nivelNovoLong, out int custoNovo))
            {
                Registrar($"Falha: o custo da técnica '{nome}' é inválido ou excede o limite.");
                return false;
            }

            int diferenca = custoNovo - custoAntigo;
            if (diferenca <= 0)
            {
                Registrar($"Falha: a melhoria de '{nome}' não produz um custo positivo.");
                return false;
            }

            if (!_droid.Pontos.TentarGastar(diferenca))
            {
                Registrar($"Falha: melhorar '{nome}' de nível {nivelAntigo} para {nivelAntigo + nivelDeDanoAdicional} custaria {diferenca} pontos (diferença), você só tem {_droid.Pontos.PontosDisponiveis}.");
                return false;
            }

            tecnica.NivelDeDano = (int)nivelNovoLong;
            HouveAlteracoesNoDroid = true;
            Registrar($"Sucesso: técnica '{nome}' melhorada de nível {nivelAntigo} para {tecnica.NivelDeDano} (custou {diferenca} pontos de diferença).");
            return true;
        }

        public int ObterPontosDisponiveis()
        {
            return _droid.Pontos.PontosDisponiveis;
        }

        // Ex. Lua: droid.testeAdicionarPontos(500)
        // SOMENTE PARA TESTES -- ignora completamente a economia normal do
        // jogo (nivel/XP). Serve pra você testar builds de técnica/atributo
        // sem precisar farmar batalha toda vez. Considere remover ou esconder
        // isso antes de qualquer build final/demo pra terceiros.
        public void TesteAdicionarPontos(int quantidade)
        {
            _droid.Pontos.DefinirPontos(_droid.Pontos.PontosDisponiveis + quantidade);
            HouveAlteracoesNoDroid = true;
            Registrar($"[TESTE] +{quantidade} pontos (total agora: {_droid.Pontos.PontosDisponiveis}).");
        }

        // Ex. Lua: droid.obterAtributo("For") -- leitura pura, nao gasta pontos
        internal int? ForcaLidaNaTentativa { get; set; }

        public int ObterAtributo(string nomeAtributo)
        {
            if (!System.Enum.TryParse(nomeAtributo, ignoreCase: true, out TipoAtributo atributo))
            {
                Registrar($"Falha: atributo '{nomeAtributo}' não existe.");
                return 0;
            }

            int valor = _droid.ObterTotal(atributo);
            if (atributo == TipoAtributo.For) ForcaLidaNaTentativa = valor;
            return valor;
        }

        // Ex. Lua: droid.listarTecnicas()
        public string ListarTecnicas()
        {
            if (_droid.TecnicasConfiguradas.Count == 0)
            {
                return "Nenhuma técnica configurada.";
            }

            return string.Join(", ", _droid.TecnicasConfiguradas.Keys);
        }

        // Ex. Lua: droid.esquecerTecnica("Soco de Sobrecarga")
        // Devolve os pontos gastos na técnica (via CustoTotal()) ao esquecer.
        // O Ataque Básico nunca pode ser esquecido (é a ação padrão da Droid.cs).
        public bool EsquecerTecnica(string nome)
        {
            if (nome == Droid.NomeAtaqueBasico)
            {
                Registrar("Falha: o Ataque Básico não pode ser esquecido.");
                return false;
            }

            if (!_droid.TecnicasConfiguradas.TryGetValue(nome, out TecnicaComposta tecnica))
            {
                Registrar($"Falha: técnica '{nome}' não existe.");
                return false;
            }

            if (!tecnica.TentarCalcularCusto(out int reembolso))
            {
                Registrar($"Falha: o custo da técnica '{nome}' é inválido; ela não foi removida.");
                return false;
            }

            _droid.TecnicasConfiguradas.Remove(nome);
            _droid.Pontos.DefinirPontos(_droid.Pontos.PontosDisponiveis + reembolso);
            HouveAlteracoesNoDroid = true;
            Registrar($"Sucesso: técnica '{nome}' esquecida ({reembolso} pontos devolvidos).");
            return true;
        }

        // --- Adicionados para o terminal com histórico (TerminalUIManager) ---

        [MoonSharpHidden]
        public IReadOnlyList<string> ObterLogDaSessao() => _logDaSessao;

        [MoonSharpHidden]
        public void LimparLog()
        {
            _logDaSessao.Clear();
            saidaTruncada = false;
        }

        internal void ConfigurarSaida(LimitesDeExecucao limites)
        {
            maximoLinhas = limites.MaximoDeLinhasDeSaida;
            maximoCaracteres = limites.MaximoDeCaracteresPorLinha;
            HouveAlteracoesNoDroid = false;
            LimparLog();
        }

        internal void RegistrarSaida(string mensagem) => Registrar(mensagem);

        private void Registrar(string mensagem)
        {
            if (saidaTruncada) return;
            mensagem = mensagem ?? "";
            int inicio = 0;
            do
            {
                if (_logDaSessao.Count >= maximoLinhas) { AvisarTruncamento(); return; }
                // Não dividir/alocar o texto inteiro: examinar somente a linha permitida.
                int fim = inicio;
                while (fim < mensagem.Length && mensagem[fim] != '\n' && fim - inicio < maximoCaracteres) fim++;
                int comprimento = fim - inicio;
                if (comprimento > 0 && mensagem[inicio + comprimento - 1] == '\r') comprimento--;
                _logDaSessao.Add(mensagem.Substring(inicio, comprimento));
                if (fim < mensagem.Length && mensagem[fim] != '\n') { AvisarTruncamento(); return; }
                inicio = fim + 1;
            } while (inicio < mensagem.Length);
        }

        private void AvisarTruncamento()
        {
            saidaTruncada = true;
            const string aviso = "[Saída truncada: limite de linhas/caracteres atingido.]";
            string linha = aviso.Length <= maximoCaracteres ? aviso : aviso.Substring(0, maximoCaracteres);
            if (_logDaSessao.Count >= maximoLinhas) _logDaSessao[maximoLinhas - 1] = linha;
            else _logDaSessao.Add(linha);
        }

        // CORRECAO/REFATORACAO (Estagio 1 — 12/09/2026): HpMax virou calculado
        // a partir de VIT (ver Droid.HpMax). Subir VIT muda o teto de HP na
        // hora -- precisa capturar o HpMax ANTES da mudanca e chamar
        // RecalcularHpAposMudancaDeVit depois, ou o Hp atual nao acompanha o
        // novo teto (jogador ficaria "devendo" cura pra sempre).
        private void AplicarUpgrade(TipoAtributo atributo, int quantidade)
        {
            int hpMaxAntes = _droid.HpMax;

            switch (atributo)
            {
                case TipoAtributo.For: _droid.StatsBase.For += quantidade; break;
                case TipoAtributo.Agi: _droid.StatsBase.Agi += quantidade; break;
                case TipoAtributo.Vit: _droid.StatsBase.Vit += quantidade; break;
                case TipoAtributo.Int: _droid.StatsBase.Int += quantidade; break;
                case TipoAtributo.Dex: _droid.StatsBase.Dex += quantidade; break;
                case TipoAtributo.Luk: _droid.StatsBase.Luk += quantidade; break;
            }

            if (atributo == TipoAtributo.Vit)
            {
                _droid.RecalcularHpAposMudancaDeVit(hpMaxAntes);
            }
        }
    }
}
