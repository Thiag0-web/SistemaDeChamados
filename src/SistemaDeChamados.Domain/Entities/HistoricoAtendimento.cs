using System;
using SistemaDeChamados.Domain.ValueObjects;

namespace SistemaDeChamados.Domain.Entities
{
    public class HistoricoAtendimento
    {
        public Guid Id { get; }
        public int IdTecnico { get; }
        public string ProcedimentoRealizado { get; }
        public DateTime DataRegistro { get; }

        public HistoricoAtendimento(AtualizacaoAtendimentoInformacoes informacoes)
        {
            if (informacoes is null)
                throw new ArgumentNullException(nameof(informacoes));

            Id = Guid.NewGuid();
            IdTecnico = informacoes.IdTecnico;
            ProcedimentoRealizado = informacoes.ProcedimentoRealizado;
            DataRegistro = DateTime.UtcNow;
        }
    }
}
