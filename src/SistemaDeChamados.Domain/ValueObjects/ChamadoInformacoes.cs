using System;
using System.Collections.Generic;
using SistemaDeChamados.Domain.Common;

namespace SistemaDeChamados.Domain.ValueObjects
{
    public sealed class ChamadoInformacoes : ValueObject
    {
        public DadosProblema Problema { get; }
        public OrigemChamado Origem { get; }

        public ChamadoInformacoes(DadosProblema problema, OrigemChamado origem)
        {
            Problema = problema ?? throw new ArgumentNullException(nameof(problema));
            Origem = origem ?? throw new ArgumentNullException(nameof(origem));
        }

        protected override IEnumerable<object?> GetEqualityComponents()
        {
            yield return Problema;
            yield return Origem;
        }
    }
}
