using System;
using System.Collections.Generic;
using SistemaDeChamados.Domain.Entities;

namespace SistemaDeChamados.Domain.Repositories
{
    public interface IChamadoRepository
    {
        void Salvar(Chamado chamado);
        Chamado? BuscarPorId(Guid id);
        IReadOnlyCollection<Chamado> ListarTodos();
    }
}
