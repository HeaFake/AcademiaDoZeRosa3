//Erica Cristina Silva Chagas
using AcademiaDoZe.Domain.Exceptions;
using AcademiaDoZe.Domain.Services;
using System;
using System.IO; // Adicionado para garantir o uso de Path

namespace AcademiaDoZe.Domain.ValueObjects
{
    public record Arquivo
    {
        public byte[] Conteudo { get; }

        private Arquivo(byte[] conteudo)
        {
            Conteudo = conteudo;
        }

        public static Arquivo Criar(byte[] conteudo, string tipoArquivo)
        {
            if (conteudo == null || conteudo.Length == 0)
                throw new DomainException("ARQUIVO_VAZIO");

            if (NormalizadoService.TextoVazioOuNulo(tipoArquivo))
                throw new DomainException("ARQUIVO_TIPO_OBRIGATORIO");

            // 1. Remove espaços em branco do início e fim do tipoArquivo
            string tipoArquivoTratado = tipoArquivo.Trim();

            // 2. Extrai extensão e garante que está em minúsculas
            string extensao;

            if (tipoArquivoTratado.StartsWith("."))
            {
                // Se já é uma extensão (ex: ".png"), usa diretamente
                extensao = tipoArquivoTratado.ToLower();
            }
            else
            {
                // Se é um nome de arquivo (ex: "minhafoto.png") ou apenas a sigla (ex: "png")
                // A prioridade é extrair a extensão. Se for apenas "png", GetExtension pode retornar ""
                extensao = Path.GetExtension(tipoArquivoTratado);

                // Tratamento especial para o caso onde tipoArquivo é apenas a sigla (ex: "png")
                // Se GetExtension retornar vazio, assumimos que a sigla é a extensão (e adicionamos o ponto)
                if (string.IsNullOrEmpty(extensao) && tipoArquivoTratado.Length <= 4) // Tamanho de segurança para extensões
                {
                    extensao = "." + tipoArquivoTratado;
                }
            }

            // Garante que a extensão está em minúsculas antes da comparação
            extensao = extensao.ToLower();

            // Tipos Permitidos (todos com ponto)
            var tiposPermitidos = new[] { ".jpg", ".jpeg", ".png", ".pdf", ".docx" };
            if (!tiposPermitidos.Contains(extensao))
                throw new DomainException("ARQUIVO_TIPO_INVALIDO");

            // 3. Validação do Tamanho
            const int tamanhoMaximoBytes = 5 * 1024 * 1024; // 5MB
            if (conteudo.Length > tamanhoMaximoBytes)
                throw new DomainException("ARQUIVO_TIPO_TAMANHO");

            return new Arquivo(conteudo);
        }

        // Correção Adicional: Substituí o método estático que estava duplicado e incorreto.
        // O método "Criar" deve receber a extensão/tipoArquivo, conforme a lógica anterior.
        // Se você precisa de uma sobrecarga que não recebe tipoArquivo, o correto seria
        // gerar uma exceção mais específica ou removê-lo se não for usado.

        // MANTENDO A SOBRECARGA COMO ESTAVA, MAS COM A EXCEÇÃO CORRETA:
        public static object Criar(byte[] conteudo)
        {
            // Este método não deve existir se a validação de tipo for obrigatória,
            // mas se for obrigatório tê-lo, ele deve chamar a versão correta ou ser removido.
            // Vou lançar a exceção de que o tipo é obrigatório, indicando que este método não deve ser usado.
            throw new DomainException("ARQUIVO_TIPO_OBRIGATORIO");
        }
    }
}