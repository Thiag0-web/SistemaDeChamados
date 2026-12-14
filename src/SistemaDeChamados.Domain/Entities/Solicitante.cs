using System;

namespace SistemaDeChamados.Domain.Entities
{
    public class Solicitante
    {
        public int Id { get; }
        public string Nome { get; }

        public Solicitante(int id, string nome)
        {
            if (string.IsNullOrWhiteSpace(nome))
                throw new ArgumentException("Nome do solicitante não pode ser vazio.", nameof(nome));

            Id = id;
            Nome = nome.Trim();
        }
    }
}
