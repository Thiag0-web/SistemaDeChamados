using SistemaDeChamados.Domain.Entities;

namespace SistemaDeChamados.Domain.Services
{
    public interface INotificacaoObserver
    {
        void NotificarMudancaStatus(Chamado chamado);
    }
}
