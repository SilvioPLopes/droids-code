using System;
using System.Collections.Generic;
using System.Text;
using MoonSharp.Interpreter;

namespace DroidsCode.Scripting
{
    // Uma amostra por avaliação da condição. Sem histórico ilimitado ou segunda execução do programa.
    internal sealed class ProgressoDePuzzle
    {
        private sealed class Sequencia
        {
            internal readonly string Variavel;
            internal readonly int Inicio, Passo, Iteracoes;
            internal int feitas, local = -1;

            internal Sequencia(string variavel, int inicio, int passo, int iteracoes)
            {
                Variavel = variavel; Inicio = inicio; Passo = passo; Iteracoes = iteracoes;
            }

            internal void Observar(int site, double valor)
            {
                if (feitas >= Iteracoes) return;
                if (valor == Inicio) { local = site; feitas = 1; }
                else if (site == local && valor == Inicio + feitas * Passo) feitas++;
            }

            internal bool Completa => feitas >= Iteracoes;
        }

        private readonly Dictionary<string, Sequencia> sequencias = new Dictionary<string, Sequencia>
        {
            [CatalogoDePuzzles.IdAguaDaCasa] = new Sequencia("nivel_agua", 0, 10, 10),
            [CatalogoDePuzzles.IdContadorDeSucata] = new Sequencia("total", 0, 7, 11),
            [CatalogoDePuzzles.IdFiltroDeAgua] = new Sequencia("residuo", 60, -8, 7),
            [CatalogoDePuzzles.IdRotaDePatrulha] = new Sequencia("relogio", 0, 12, 2),
            [CatalogoDePuzzles.IdBombaDeReserva] = new Sequencia("pressao", 0, 15, 6),
            [CatalogoDePuzzles.IdTriagemDePecas] = new Sequencia("peca", 1, 1, 20),
            [CatalogoDePuzzles.IdAntenaDaGuilda] = new Sequencia("freq", 0, 100, 9)
        };
        private readonly Sequencia descida = new Sequencia("freq", 900, -25, 4);
        private readonly Script vm;
        private int estagios, pecasClassificadas;
        private int localCarga = -1;
        private bool carregou;
        private double ultimaEnergia;
        private bool energiaConferida, residuoConferido, esperaConferida;

        // Observa a ordem efetiva das escritas, inclusive em soluções sem laço na tranca.
        private readonly Table valoresObservados;
        private bool portaAntesDaDecisao, filtroAntesDaDecisao, patrulhaAntesDaDecisao;
        private static readonly int[] CodigosDaTranca = { 1, 5, 13, 29 };

        internal ProgressoDePuzzle(Script vm)
        {
            this.vm = vm;
            valoresObservados = new Table(vm);
            foreach (string nome in new[] { "codigo", "porta_aberta", "pronto", "seguro" })
            {
                valoresObservados.Set(nome, vm.Globals.Get(nome));
                vm.Globals.Set(nome, DynValue.Nil);
            }
            var meta = new Table(vm);
            meta.Set("__index", DynValue.NewTable(valoresObservados));
            meta.Set("__newindex", DynValue.NewCallback(RegistrarEscrita));
            vm.Globals.MetaTable = meta;
        }

        private DynValue RegistrarEscrita(ScriptExecutionContext contexto, CallbackArguments args)
        {
            var chave = args[1];
            var valor = args[2];
            double numero = valor.Type == DataType.Number ? valor.Number : double.NaN;
            switch (chave.String)
            {
                case "codigo":
                    if (numero == 1) estagios = 1;
                    else if (estagios < CodigosDaTranca.Length && numero == CodigosDaTranca[estagios]) estagios++;
                    break;
                case "porta_aberta":
                    if (numero == 1 && (!energiaConferida || !(Numero("energia") >= 50))) portaAntesDaDecisao = true;
                    break;
                case "pronto":
                    if (numero == 1 && (!residuoConferido || Numero("residuo") != 4)) filtroAntesDaDecisao = true;
                    break;
                case "seguro":
                    if (numero == 1 && (!esperaConferida || Numero("relogio") != 24 || !(Numero("espera") >= 4))) patrulhaAntesDaDecisao = true;
                    break;
                default:
                    vm.Globals.Set(chave, valor);
                    return DynValue.Nil;
            }
            valoresObservados.Set(chave, valor);
            return DynValue.Nil;
        }

        internal void Encerrar()
        {
            vm.Globals.MetaTable = null;
            foreach (var par in valoresObservados.Pairs) vm.Globals.Set(par.Key, par.Value);
            if (nomeObservador != null) vm.Globals.Set(nomeObservador, DynValue.Nil);
        }

        private string nomeObservador;

        internal DynValue Ler(string nome)
        {
            var valor = vm.Globals.Get(nome);
            return valor.IsNil() ? valoresObservados.Get(nome) : valor;
        }

        private double Numero(string nome)
        {
            var v = Ler(nome);
            return v.Type == DataType.Number ? v.Number : double.NaN;
        }

        internal DynValue Observar(ScriptExecutionContext contexto, CallbackArguments args)
        {
            int site = (int)args[0].Number;
            double energia = Numero("energia"), porta = Numero("porta_aberta");
            if (site >= 0)
            {
                if (energia == 0) { localCarga = site; ultimaEnergia = 0; }
                if (site == localCarga && energia > ultimaEnergia)
                {
                    carregou = energia >= 50;
                    ultimaEnergia = energia;
                }
                foreach (var sequencia in sequencias.Values)
                    sequencia.Observar(site, Numero(sequencia.Variavel));
                if (sequencias[CatalogoDePuzzles.IdAntenaDaGuilda].Completa &&
                    site != sequencias[CatalogoDePuzzles.IdAntenaDaGuilda].local)
                    descida.Observar(site, Numero("freq"));
            }
            else
            {
                energiaConferida |= energia >= 50 && porta != 1;
                residuoConferido |= Numero("residuo") == 4 && Numero("pronto") != 1;
                esperaConferida |= Numero("relogio") == 24 && Numero("espera") >= 4 && Numero("seguro") != 1;
                if (pecasClassificadas < 20 && Numero("peca") == pecasClassificadas + 1 &&
                    Numero("reaproveitar") == pecasClassificadas / 2 &&
                    Numero("fundir") == (pecasClassificadas + 1) / 2) pecasClassificadas++;
            }
            return DynValue.True;
        }

        internal bool Cumpriu(string id)
        {
            switch (id)
            {
                case CatalogoDePuzzles.IdPainelDeEnergia: return carregou && energiaConferida && !portaAntesDaDecisao;
                case CatalogoDePuzzles.IdSequenciaDaPorta: return estagios == CodigosDaTranca.Length;
                case CatalogoDePuzzles.IdCalibragemDoBraco: return true;
            }
            if (!sequencias.TryGetValue(id, out var s) || !s.Completa) return false;
            switch (id)
            {
                case CatalogoDePuzzles.IdFiltroDeAgua: return residuoConferido && !filtroAntesDaDecisao;
                case CatalogoDePuzzles.IdRotaDePatrulha: return esperaConferida && !patrulhaAntesDaDecisao;
                case CatalogoDePuzzles.IdTriagemDePecas: return pecasClassificadas == 20;
                case CatalogoDePuzzles.IdAntenaDaGuilda: return descida.Completa;
                default: return true;
            }
        }

        // Preserva linhas e o valor lógico da condição: o observador sempre devolve true.
        // Pula literais e comentários Lua, inclusive os delimitados por [=[ ... ]=].
        internal string Preparar(string codigo)
        {
            string nome = "__observar" + Guid.NewGuid().ToString("N");
            nomeObservador = nome;
            vm.Globals.Set(nome, DynValue.NewCallback(Observar));
            var saida = new StringBuilder("local " + nome + "=" + nome + "; ");
            int inicio = 0;
            for (int i = 0; i < codigo.Length;)
            {
                char c = codigo[i];
                if (c == '\'' || c == '"')
                {
                    i++;
                    while (i < codigo.Length)
                    {
                        char letra = codigo[i++];
                        if (letra == '\\' && i < codigo.Length) i++;
                        else if (letra == c) break;
                    }
                    continue;
                }
                bool comentario = c == '-' && i + 1 < codigo.Length && codigo[i + 1] == '-';
                if (comentario) i += 2;
                if (i < codigo.Length && codigo[i] == '[')
                {
                    int j = i + 1;
                    while (j < codigo.Length && codigo[j] == '=') j++;
                    if (j < codigo.Length && codigo[j] == '[')
                    {
                        string fim = "]" + new string('=', j - i - 1) + "]";
                        int pos = codigo.IndexOf(fim, j + 1, StringComparison.Ordinal);
                        i = pos < 0 ? codigo.Length : pos + fim.Length;
                        continue;
                    }
                }
                if (comentario)
                {
                    while (i < codigo.Length && codigo[i] != '\n' && codigo[i] != '\r') i++;
                    continue;
                }
                if (!char.IsLetterOrDigit(c) && c != '_') { i++; continue; }
                int token = i++;
                while (i < codigo.Length && (char.IsLetterOrDigit(codigo[i]) || codigo[i] == '_')) i++;
                string palavra = codigo.Substring(token, i - token);
                if (palavra != "while" && palavra != "then" && palavra != "else") continue;
                saida.Append(codigo, inicio, i - inicio);
                if (palavra == "while") saida.Append(' ').Append(nome).Append('(').Append(token).Append(") and ");
                else saida.Append(' ').Append(nome).Append("(-1); ");
                inicio = i;
            }
            return saida.Append(codigo, inicio, codigo.Length - inicio).ToString();
        }
    }
}
