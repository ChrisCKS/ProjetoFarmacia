using System;
using System.Collections.Generic;
using System.IO;

namespace Application.Utils.WritersAndReaders
{
    public class Writer_Reader
    {
        //Verifica se o diretório e o arquivo existem; cria se não existirem.
        public string Verificador(string directoryPath, string fullPath)
        {
            try
            {
                if (!Directory.Exists(directoryPath))
                    Directory.CreateDirectory(directoryPath);

                if (!File.Exists(fullPath))
                    using (var wr = new StreamWriter(fullPath)) { }

                return fullPath;
            }
            catch (Exception e)
            {
                Console.WriteLine("Erro ao verificar arquivo: " + e.Message);
                return string.Empty;
            }
        }

        //Escreve uma lista de linhas no arquivo (sem sobrescrever o que ja existe).
        public void EscreverLinhasNoArquivo(List<string> linhas, string diretorio, string nomeArquivo)
        {
            var caminho = Verificador(diretorio, nomeArquivo);

            try
            {
                using (var sw = new StreamWriter(caminho, append: true))
                {
                    foreach (var linha in linhas)
                        sw.WriteLine(linha);
                }
            }
            catch (Exception e)
            {
                Console.WriteLine("Erro ao escrever no arquivo: " + e.Message);
            }
        }

        //Le todas as linhas do arquivo e retorna uma lista de strings.
        public List<string> LerLinhasDoArquivo(string diretorio, string nomeArquivo)
        {
            var caminho = Verificador(diretorio, nomeArquivo);
            var linhas = new List<string>();

            try
            {
                using (var sr = new StreamReader(caminho))
                {
                    string? linha;
                    while ((linha = sr.ReadLine()) != null)
                    {
                        if (!string.IsNullOrWhiteSpace(linha))
                            linhas.Add(linha);
                    }
                }
            }
            catch (Exception e)
            {
                Console.WriteLine("Erro ao ler o arquivo: " + e.Message);
            }

            return linhas;
        }
    }
}
