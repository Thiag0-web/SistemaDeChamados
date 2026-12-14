using System;
using System.Collections.Generic;
using SistemaDeChamados.Domain.Common;

namespace SistemaDeChamados.Domain.ValueObjects
{
    public sealed class OrigemChamado : ValueObject
    {
        public int IdUnidadeDeSaude { get; }
        public int IdSolicitante { get; }

        public OrigemChamado(int idUnidadeDeSaude, int idSolicitante)
        {
            ValidarIdentificadores(idUnidadeDeSaude, idSolicitante);

            IdUnidadeDeSaude = idUnidadeDeSaude;
            IdSolicitante = idSolicitante;
        }

        private static void ValidarIdentificadores(int idUnidadeDeSaude, int idSolicitante)
        {
            if (idUnidadeDeSaude <= 0)
                throw new ArgumentException("Unidade de saúde inválida.", nameof(idUnidadeDeSaude));

            if (idSolicitante <= 0)
                throw new ArgumentException("Solicitante inválido.", nameof(idSolicitante));
        }

        protected override IEnumerable<object?> GetEqualityComponents()
        {
            yield return IdUnidadeDeSaude;
            yield return IdSolicitante;
        }
    }
}
