using System;

namespace SistemaDeChamados.Domain.Entities
{
    public class TecnicoSuporte
    {
        public int Id { get; }
        public string Nome { get; }

        public TecnicoSuporte(int id, string nome)
        {
            if (string.IsNullOrWhiteSpace(nome))
                throw new ArgumentException("Nome do técnico não pode ser vazio.", nameof(nome));

            Id = id;
            Nome = nome.Trim();
        }
    }
}
