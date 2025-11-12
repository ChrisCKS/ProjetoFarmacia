using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.Utils.WritersAndReaders;

namespace ProjetoFarmacia.Cliente
{
    public class Customers
    {
        public string Nome { get; set; } //max 50 cacacteres
        public string CPF { get; set; } //11 caracteres **validar
        public string Telefone { get; set; } //11 caracteres 
        public DateOnly DataNascimento { get; set; }
        public DateOnly DataCadastro { get; set; }
        public DateOnly UltimaCompra { get; set; }
        public char Situacao { get; set; }

        //construtor vazio permite criar um objeto sem precisar passar parametros
        public Customers() { }

        //construtor com parametros
        public Customers(string nome, string cpf, string telefone, DateOnly dataNascimento, DateOnly dataCadastro, DateOnly ultimaCompra, char situacao)
        {
            Nome = nome;
            CPF = cpf;
            Telefone = telefone;
            DataNascimento = dataNascimento;
            DataCadastro = dataCadastro;
            UltimaCompra = ultimaCompra;
            Situacao = situacao;
        }

        //metodo para transformar o objeto em uma linha de texto
        public string ToFixedRecord() {

            var sb = new StringBuilder(); //concatena strings uma na frente da outra

            //Append coloca cada campo um na frente do outro
            //PadRight define o tamanho fixo de cada campo, preenchendo com espaços em branco

            sb.Append(CPF.PadRight(11));
            sb.Append(Nome.PadRight(50));
            sb.Append(Telefone.PadRight(11));
            sb.Append(DataNascimento.ToString("yyyyMMdd")); //a data é transformada em string no formato AAAAMMDD
            sb.Append(DataCadastro.ToString("yyyyMMdd"));
            sb.Append(UltimaCompra.ToString("yyyyMMdd"));
            sb.Append(Situacao);

            return sb.ToString();
        }

        //metodo para criar um objeto a partir de uma linha de texto
        //static pois não depende de um objeto existente
        public static Customers FromFixedRecord(string linha)
        {
            var customer = new Customers
            {
                //Substring pega parte da string, o inicio e o tamanho
                //Trim remove espaços em branco desnecessarios
                //ParseExact converte a string para DateOnly no formato especificado
                CPF = linha.Substring(0, 11).Trim(),
                Nome = linha.Substring(11, 50).Trim(),
                Telefone = linha.Substring(61, 11).Trim(),
                DataNascimento = DateOnly.ParseExact(linha.Substring(72, 8), "yyyyMMdd"),
                DataCadastro = DateOnly.ParseExact(linha.Substring(80, 8), "yyyyMMdd"),
                UltimaCompra = DateOnly.ParseExact(linha.Substring(88, 8), "yyyyMMdd"),
                Situacao = linha[96] //1 caracter
            };
            return customer;
        }

        private static List<Customers> customers = new List<Customers>();

        public static void CarregarClientes()
        {
            try
            {
                Writer_Reader wr = new Writer_Reader();

                string diretorio = "Data";
                string arquivo = Path.Combine(diretorio, "Customers.data");

                //Lendo todas as linhas do arquivo usando a classe auxiliar e retornando uma lista de strings
                List<string> linhas = wr.LerLinhasDoArquivo(diretorio, arquivo);

                customers.Clear();

                foreach (var linha in linhas)                           //para cada linha lida do arquivo
                {
                    if (!string.IsNullOrWhiteSpace(linha))              //se a linha não for nula ou vazia
                    {
                        try { 
                            Customers cliente = FromFixedRecord(linha);       //metodo quebra a linha em partes, , cria um objeto Customers com essas partes
                            customers.Add(cliente);                            //adiciona o objeto na lista de clientes
                        }
                        catch (Exception e)
                        {
                            Console.WriteLine($"Erro ao processar a linha: {linha}. Detalhes: {e.Message}");
                        }
                    }
                }
                Console.WriteLine($"{customers.Count} cliente(s) carregado(s) do arquivo.\n");
            }
            catch (Exception e)
            {
                Console.WriteLine("Erro ao carregar clientes: " + e.Message);
            }
        }

        public static void IncluirClientes()
        {
            Console.Clear();
            Console.WriteLine("=== Cadastro de Cliente ===");

            var wr = new Writer_Reader();
            string diretorio = "Dados";
            string arquivo = Path.Combine(diretorio, "Customers.data");

            string cpf;
            while (true)
            {
                Console.WriteLine("Digite seu CPF(Apenas números): ");
                cpf = Console.ReadLine()?.Trim() ?? "";                 //"?." evita erro se for null, Trim remove espaços em branco, se o resultado for null, o "??" subs por "" 

                if (!ValidarCPF)
                {
                    Console.WriteLine("CPF inválido, tente novamente.\n");
                    continue;
                }

                if (customers.Any(c => c.CPF == cpf))       //Any verifica se existe algum elemento na lista que atenda à condição: “Pegue cada cliente c e veja se o CPF dele é igual ao CPF digitado”.
                {
                    Console.WriteLine("CPF já cadastrado.\n");
                    continue;
                }

                break;
            }

            Console.WriteLine("Digite seu nome completo: ");
            string nome = Console.ReadLine() ?? "";

            DateOnly dataNasc;
            while (true)
            {
                Console.WriteLine("Digite sua data de nascimento (DD/MM/AAAA): ");
                string dataNascInput = Console.ReadLine() ?? "";
                if (DateOnly.TryParse(Console.ReadLine(), out dataNasc))    //tryParse tenta converter a string para DateOnly, se conseguir retorna true e atribui o valor a dataNasc
                {                                                           //out significa que o valor é retornado pela função
                    if (CalcularIdade(dataNasc) < 18)
                    {
                        Console.WriteLine("Cliente deve ter pelo menos 18 anos.\n");
                        continue;
                    }
                    break;
                }
                Console.WriteLine("Data inválida, tente novamente.\n");
            }

            string telefone;
            while (true)
            {
                Console.WriteLine("Digite seu telefone (DDD + números): ");
                telefone = Console.ReadLine()?.Trim() ?? "";
                if (telefone.Length != 11 || !telefone.All(char.IsDigit))   //All verifica se todos os caracteres atendem à condição: “verifique se cada caractere é um dígito numérico”.
                {
                    Console.WriteLine("Telefone inválido, tente novamente.\n");
                    continue;
                }
                break;
            }

            DateOnly dataCadastro = DateOnly.FromDateTime(DateTime.Now);    //DateTime.Now pega a data e hora atual do sistema, e DateOnly.FromDateTime exclui a parte da hora
            DateOnly? ultimaCompra = null;
            char situacao = 'A';

            //Cria objeto e adiciona na lista
            var novoCliente = new Customers
            {
                CPF = cpf,
                Nome = nome,
                Telefone = telefone,
                DataNascimento = dataNasc,
                DataCadastro = dataCadastro,
                UltimaCompra = ultimaCompra ?? default,
                Situacao = situacao
            };

            customers.Add(novoCliente);

            // Grava no arquivo
            string ultimaCompraTexto = "";

            if (ultimaCompra != null)
            {
                ultimaCompraTexto = ultimaCompra.Value.ToString("ddMMyyyy");
            }

            var linha = $"{cpf};{nome};{dataNasc:ddMMyyyy};{telefone};{ultimaCompraTexto};{dataCadastro:ddMMyyyy};{situacao}";

            Console.WriteLine("\nCliente cadastrado com sucesso!");
        }

    }
}
