using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading;

namespace CShp_ForcaBruta
{
    public class Cracker
    {
        public static char[] caracteres;
        public static int tamanhoSenha;
        public static long tentativas = 0;
        public static bool concluido = false;
        public static string password = "";
        public static bool tempoExcedido = false;
        public static Stopwatch timerTotal = new Stopwatch();
        private static Timer timerProgresso;

        public static void ConfigurarCaracteres(string tipo)
        {
            switch (tipo)
            {
                case "A": // Somente números
                    caracteres = "0123456789".ToCharArray();
                    break;
                case "B": // Somente letras minúsculas
                    caracteres = "abcdefghijklmnopqrstuvwxyz".ToCharArray();
                    break;
                case "C": // Somente letras maiúsculas
                    caracteres = "ABCDEFGHIJKLMNOPQRSTUVWXYZ".ToCharArray();
                    break;
                case "D": // Números e letras (minúsculas e maiúsculas)
                    caracteres = "0123456789abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ".ToCharArray();
                    break;
                case "E": // Números, letras e caracteres especiais
                    caracteres = "0123456789abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ!@#$%^&*()_-+=[]{}|;:,.<>?/".ToCharArray();
                    break;
                case "F": // TODOS os caracteres simultaneamente (mais eficiente)
                    caracteres = "0123456789abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ!@#$%^&*()_-+=[]{}|;:,.<>?/".ToCharArray();
                    break;
            }
        }

        public static void IniciarTimerProgresso()
        {
            timerProgresso = new Timer(new TimerCallback(EstadoCallback), null, 0, 5000);
        }

        private static void EstadoCallback(object state)
        {
            if (!concluido && !tempoExcedido)
            {
                Console.WriteLine($"Tempo: {timerTotal.Elapsed.ToString(@"mm\:ss")} | Tentativas: {tentativas:N0}");
            }
        }

        public static bool QuebraSenhaRecursiva(string chaves, int maxTamanho)
        {
            if (timerTotal.Elapsed.TotalMinutes >= 10)
            {
                tempoExcedido = true;
                return false;
            }

            if (chaves == password)
            {
                concluido = true;
                return true;
            }

            if (chaves.Length == maxTamanho || concluido)
            {
                return false;
            }

            foreach (char c in caracteres)
            {
                if (concluido || tempoExcedido) break;

                tentativas++;
                if (QuebraSenhaRecursiva(chaves + c, maxTamanho))
                    return true;
            }

            return false;
        }

        // Nova função otimizada que testa todos os caracteres de uma vez
        public static ResultadoQuebra TestarQuebraSenhaOtimizada(string senha)
        {
            password = senha;
            tentativas = 0;
            concluido = false;
            tempoExcedido = false;

            // Usar todos os caracteres possíveis
            ConfigurarCaracteres("F");
            tamanhoSenha = password.Length;

            Console.WriteLine($"\nTestando TODOS os caracteres simultaneamente...");
            Console.WriteLine($"Conjunto de caracteres: {caracteres.Length} possibilidades");

            timerTotal.Restart();
            IniciarTimerProgresso();

            bool sucesso = QuebraSenhaRecursiva("", tamanhoSenha);

            timerTotal.Stop();
            if (timerProgresso != null)
            {
                timerProgresso.Dispose();
            }

            string descricao = "Todos os caracteres simultaneamente";

            return new ResultadoQuebra
            {
                Tipo = "F",
                TamanhoSenha = password.Length,
                Tentativas = tentativas,
                TempoDecorrido = timerTotal.Elapsed,
                Sucesso = sucesso,
                TempoExcedido = tempoExcedido,
                Descricao = descricao
            };
        }

        public static ResultadoQuebra TestarQuebraSenha(string senha, string tipo, int tamanhoMaximo)
        {
            password = senha;
            tentativas = 0;
            concluido = false;
            tempoExcedido = false;
            ConfigurarCaracteres(tipo);
            tamanhoSenha = password.Length;

            timerTotal.Restart();
            bool sucesso = QuebraSenhaRecursiva("", tamanhoMaximo);
            timerTotal.Stop();

            string descricao;
            switch (tipo)
            {
                case "A":
                    descricao = "Somente números";
                    break;
                case "B":
                    descricao = "Somente letras minúsculas";
                    break;
                case "C":
                    descricao = "Somente letras maiúsculas";
                    break;
                case "D":
                    descricao = "Números e letras";
                    break;
                case "E":
                    descricao = "Números, letras e especiais";
                    break;
                case "F":
                    descricao = "Todos simultaneamente";
                    break;
                default:
                    descricao = "Desconhecido";
                    break;
            }

            return new ResultadoQuebra
            {
                Tipo = tipo,
                TamanhoSenha = password.Length,
                Tentativas = tentativas,
                TempoDecorrido = timerTotal.Elapsed,
                Sucesso = sucesso,
                TempoExcedido = tempoExcedido,
                Descricao = descricao
            };
        }
    }

    public class ResultadoQuebra
    {
        public string Tipo { get; set; }
        public string Descricao { get; set; }
        public int TamanhoSenha { get; set; }
        public long Tentativas { get; set; }
        public TimeSpan TempoDecorrido { get; set; }
        public bool Sucesso { get; set; }
        public bool TempoExcedido { get; set; }
        public double EstimativaProximoDigito { get; set; }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("ANÁLISE DE FORÇA BRUTA PARA QUEBRA DE SENHAS");
            Console.WriteLine("=============================================");

            // Solicitar ao usuário que digite uma senha
            Console.Write("\nDigite a senha que deseja testar: ");
            string senhaUsuario = Console.ReadLine();

            if (string.IsNullOrEmpty(senhaUsuario))
            {
                Console.WriteLine("Senha não informada. Encerrando o programa.");
                return;
            }

            Console.WriteLine($"\nSenha digitada: {senhaUsuario}");
            Console.WriteLine($"Tamanho: {senhaUsuario.Length} caracteres");

            // Perguntar se quer teste otimizado ou completo
            Console.WriteLine("\nEscolha o modo de teste:");
            Console.WriteLine("1 - Teste OTIMIZADO (todos os caracteres de uma vez - mais rápido)");
            Console.WriteLine("2 - Teste COMPLETO (todos os tipos separadamente - mais lento)");
            Console.Write("Digite sua escolha (1 ou 2): ");

            string escolha = Console.ReadLine();
            bool testeOtimizado = (escolha == "1");

            // Criar tabela de resultados
            List<ResultadoQuebra> resultados = new List<ResultadoQuebra>();

            if (testeOtimizado)
            {
                Console.WriteLine("\nIniciando teste OTIMIZADO...");
                ResultadoQuebra resultado = Cracker.TestarQuebraSenhaOtimizada(senhaUsuario);
                resultados.Add(resultado);
            }
            else
            {
                Console.WriteLine("\nIniciando teste COMPLETO...");

                // Testar diferentes tipos de complexidade
                string[] tipos = { "A", "B", "C", "D", "E", "F" };
                string[] descricoesTipos = {
                    "Somente números",
                    "Somente letras minúsculas",
                    "Somente letras maiúsculas",
                    "Números e letras",
                    "Números, letras e especiais",
                    "Todos simultaneamente"
                };

                foreach (string tipo in tipos)
                {
                    int index = Array.IndexOf(tipos, tipo);
                    Console.WriteLine($"\nTestando: {descricoesTipos[index]}");
                    Console.WriteLine("Quebrando...");

                    ResultadoQuebra resultado = Cracker.TestarQuebraSenha(senhaUsuario, tipo, senhaUsuario.Length);

                    // Calcular estimativa para próximo dígito se o tempo foi excedido
                    if (resultado.TempoExcedido)
                    {
                        double tempoPorTentativa = resultado.TempoDecorrido.TotalSeconds / resultado.Tentativas;
                        resultado.EstimativaProximoDigito = tempoPorTentativa * Cracker.caracteres.Length;
                    }

                    resultados.Add(resultado);

                    // Exibir resultado imediato
                    ExibirResultado(resultado);

                    // Se excedeu o tempo, pular tipos mais complexos
                    if (resultado.TempoExcedido && tipo != "F")
                    {
                        Console.WriteLine("Pulando tipos mais complexos devido ao tempo...");
                        break;
                    }
                }
            }

            // Exibir tabela resumo
            Console.WriteLine("\n\nRESUMO DOS RESULTADOS");
            Console.WriteLine("=====================");
            Console.WriteLine("Tipo | Tamanho | Tentativas | Tempo | Sucesso");
            Console.WriteLine("-----|---------|------------|-------|---------");

            foreach (var resultado in resultados)
            {
                string tempoFormatado = resultado.TempoExcedido ? ">10min" : $"{resultado.TempoDecorrido.TotalSeconds:F2}s";
                string descricaoCurta = resultado.Descricao.Length > 15 ? resultado.Descricao.Substring(0, 15) + "..." : resultado.Descricao;

                Console.WriteLine($"{descricaoCurta} | {resultado.TamanhoSenha} | {resultado.Tentativas:N0} | {tempoFormatado} | {resultado.Sucesso}");
            }

            // Análise de segurança da senha
            Console.WriteLine("\n\nANÁLISE DE SEGURANÇA DA SENHA");
            Console.WriteLine("=============================");
            AnalisarSegurancaSenha(senhaUsuario, resultados);

            Console.WriteLine("\nAnálise concluída. Pressione qualquer tecla para sair.");
            Console.ReadKey();
        }

        static void ExibirResultado(ResultadoQuebra resultado)
        {
            Console.WriteLine($"\nResultado para {resultado.Descricao}:");
            Console.WriteLine($"Tamanho da senha: {resultado.TamanhoSenha}");
            Console.WriteLine($"Tentativas: {resultado.Tentativas:N0}");

            if (resultado.TempoExcedido)
            {
                Console.WriteLine("Tempo: > 10 minutos (interrompido)");
                if (resultado.Tentativas > 0)
                {
                    double tempoPorTentativa = resultado.TempoDecorrido.TotalSeconds / resultado.Tentativas;
                    double estimativa = tempoPorTentativa * Cracker.caracteres.Length;
                    Console.WriteLine($"Estimativa para próximo dígito: {estimativa / 60:F2} minutos");
                }
            }
            else
            {
                Console.WriteLine($"Tempo: {resultado.TempoDecorrido.TotalSeconds:F2} segundos");
                if (resultado.TempoDecorrido.TotalSeconds > 0)
                {
                    Console.WriteLine($"Velocidade: {resultado.Tentativas / resultado.TempoDecorrido.TotalSeconds:N0} tentativas/segundo");
                }
            }

            Console.WriteLine($"Sucesso: {resultado.Sucesso}");
            Console.WriteLine("----------------------------------");
        }

        static void AnalisarSegurancaSenha(string senha, List<ResultadoQuebra> resultados)
        {
            bool temNumero = senha.Any(char.IsDigit);
            bool temMinuscula = senha.Any(char.IsLower);
            bool temMaiuscula = senha.Any(char.IsUpper);
            bool temEspecial = senha.Any(c => !char.IsLetterOrDigit(c));

            Console.WriteLine($"Características da senha:");
            Console.WriteLine($"- Contém números: {temNumero}");
            Console.WriteLine($"- Contém letras minúsculas: {temMinuscula}");
            Console.WriteLine($"- Contém letras maiúsculas: {temMaiuscula}");
            Console.WriteLine($"- Contém caracteres especiais: {temEspecial}");
            Console.WriteLine($"- Comprimento: {senha.Length} caracteres");

            // Encontrar o resultado mais relevante
            ResultadoQuebra resultadoRelevante = null;

            // Priorizar o otimizado se disponível
            foreach (var resultado in resultados)
            {
                if (resultado.Tipo == "F")
                {
                    resultadoRelevante = resultado;
                    break;
                }
            }

            // Se não encontrou o otimizado, procurar o primeiro que teve sucesso
            if (resultadoRelevante == null)
            {
                foreach (var resultado in resultados)
                {
                    if (resultado.Sucesso)
                    {
                        resultadoRelevante = resultado;
                        break;
                    }
                }
            }

            // Se ainda não encontrou, usar o primeiro resultado
            if (resultadoRelevante == null && resultados.Count > 0)
            {
                resultadoRelevante = resultados[0];
            }

            if (resultadoRelevante != null)
            {
                Console.WriteLine($"\nTempo de quebra: {resultadoRelevante.TempoDecorrido.TotalSeconds:F2} segundos");
                Console.WriteLine($"Tentativas necessárias: {resultadoRelevante.Tentativas:N0}");

                if (resultadoRelevante.TempoExcedido)
                {
                    Console.WriteLine("SENHA MUITO FORTE - Não foi quebrada em 10 minutos!");
                }
                else if (resultadoRelevante.TempoDecorrido.TotalSeconds < 10)
                {
                    Console.WriteLine("SENHA FRACA - Pode ser quebrada em segundos!");
                }
                else if (resultadoRelevante.TempoDecorrido.TotalSeconds < 60)
                {
                    Console.WriteLine("SENHA MODERADA - Pode ser quebrada em menos de 1 minuto!");
                }
                else if (resultadoRelevante.TempoDecorrido.TotalSeconds < 300)
                {
                    Console.WriteLine("SENHA BOA - Levaria alguns minutos para ser quebrada");
                }
                else
                {
                    Console.WriteLine("SENHA FORTE - Levaria tempo considerável para ser quebrada!");
                }
            }

            // Recomendações
            Console.WriteLine("\nRECOMENDAÇÕES:");
            if (senha.Length < 12)
            {
                Console.WriteLine("- Use senhas com pelo menos 12 caracteres");
            }
            if (!temNumero)
            {
                Console.WriteLine("- Adicione números à sua senha");
            }
            if (!temMaiuscula || !temMinuscula)
            {
                Console.WriteLine("- Use letras maiúsculas e minúsculas");
            }
            if (!temEspecial)
            {
                Console.WriteLine("- Adicione caracteres especiais (!@#$% etc)");
            }
            if (resultadoRelevante != null && !resultadoRelevante.TempoExcedido &&
                resultadoRelevante.TempoDecorrido.TotalSeconds < 300)
            {
                Console.WriteLine("- Considere aumentar o comprimento da senha para melhorar a segurança");
            }
        }
    }
}