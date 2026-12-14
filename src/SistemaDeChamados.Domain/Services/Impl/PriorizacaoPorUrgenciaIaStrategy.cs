using System.Collections.Generic;
using System.Linq;
using SistemaDeChamados.Domain.Entities;

namespace SistemaDeChamados.Domain.Services.Impl
{
    public class PriorizacaoPorUrgenciaIaStrategy : IPriorizacaoChamadoStrategy
    {
        public IReadOnlyCollection<Chamado> OrdenarFila(IReadOnlyCollection<Chamado> chamados)
        {
            return chamados
                .OrderByDescending(chamado => chamado.Urgencia)
                .ThenBy(chamado => chamado.DataAbertura)
                .ToList();
        }
    }
}
