using System;
using System.Collections.Generic;
using SistemaDeChamados.Domain.Common;

namespace SistemaDeChamados.Domain.ValueObjects
{
    public sealed class AtualizacaoAtendimentoInformacoes : ValueObject
    {
        public int IdTecnico { get; }
        public string ProcedimentoRealizado { get; }

        public AtualizacaoAtendimentoInformacoes(int idTecnico, string procedimentoRealizado)
        {
            ValidarDados(idTecnico, procedimentoRealizado);

            IdTecnico = idTecnico;
            ProcedimentoRealizado = procedimentoRealizado.Trim();
        }

        private static void ValidarDados(int idTecnico, string procedimentoRealizado)
        {
            if (idTecnico <= 0)
                throw new ArgumentException("Técnico inválido.", nameof(idTecnico));

            if (string.IsNullOrWhiteSpace(procedimentoRealizado))
                throw new ArgumentException("Procedimento não pode ser vazio.", nameof(procedimentoRealizado));
        }

        protected override IEnumerable<object?> GetEqualityComponents()
        {
            yield return IdTecnico;
            yield return ProcedimentoRealizado.ToLowerInvariant();
        }
    }
}
