using System;

namespace SistemaDeChamados.Domain.Entities
{
    public class UnidadeDeSaude
    {
        public int Id { get; }
        public string Nome { get; }

        public UnidadeDeSaude(int id, string nome)
        {
            if (string.IsNullOrWhiteSpace(nome))
                throw new ArgumentException("Nome da unidade não pode ser vazio.", nameof(nome));

            Id = id;
            Nome = nome.Trim();
        }
    }
}
