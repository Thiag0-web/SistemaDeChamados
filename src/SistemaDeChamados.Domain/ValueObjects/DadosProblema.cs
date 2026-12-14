using System;
using System.Collections.Generic;
using SistemaDeChamados.Domain.Common;

namespace SistemaDeChamados.Domain.ValueObjects
{
    public sealed class DadosProblema : ValueObject
    {
        public string Titulo { get; }
        public string Descricao { get; }

        public DadosProblema(string titulo, string descricao)
        {
            ValidarCampos(titulo, descricao);

            Titulo = titulo.Trim();
            Descricao = descricao.Trim();
        }

        private static void ValidarCampos(string titulo, string descricao)
        {
            if (string.IsNullOrWhiteSpace(titulo))
                throw new ArgumentException("Título do chamado não pode ser vazio.", nameof(titulo));

            if (string.IsNullOrWhiteSpace(descricao))
                throw new ArgumentException("Descrição do problema não pode ser vazia.", nameof(descricao));
        }

        protected override IEnumerable<object?> GetEqualityComponents()
        {
            yield return Titulo.ToLowerInvariant();
            yield return Descricao.ToLowerInvariant();
        }
    }
}
