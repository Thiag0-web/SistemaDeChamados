using System;
using System.Collections.Generic;
using System.Linq;
using SistemaDeChamados.Domain.Entities;
using SistemaDeChamados.Domain.Repositories;

namespace SistemaDeChamados.Infrastructure.Repositories
{
    public class InMemoryChamadoRepository : IChamadoRepository
    {
        private readonly Dictionary<Guid, Chamado> _armazenamento = new();

        public void Salvar(Chamado chamado)
        {
            if (chamado is null)
                throw new ArgumentNullException(nameof(chamado));

            _armazenamento[chamado.Id] = chamado;
        }

        public Chamado? BuscarPorId(Guid id)
        {
            _armazenamento.TryGetValue(id, out Chamado? chamado);
            return chamado;
        }

        public IReadOnlyCollection<Chamado> ListarTodos()
        {
            return _armazenamento.Values.ToList().AsReadOnly();
        }
    }
}
