using System.Collections.Generic;
using SistemaDeChamados.Domain.Entities;

namespace SistemaDeChamados.Domain.Services
{
    public interface IPriorizacaoChamadoStrategy
    {
        IReadOnlyCollection<Chamado> OrdenarFila(IReadOnlyCollection<Chamado> chamados);
    }
}
