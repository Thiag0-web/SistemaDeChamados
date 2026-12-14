using System;
using SistemaDeChamados.Domain.Entities;
using SistemaDeChamados.Domain.Services;

namespace SistemaDeChamados.DesktopApp
{
    public class NotificacaoTelaObserver : INotificacaoObserver
    {
        private readonly Action<string> _registrarMensagem;

        public NotificacaoTelaObserver(Action<string> registrarMensagem)
        {
            _registrarMensagem = registrarMensagem ?? throw new ArgumentNullException(nameof(registrarMensagem));
        }

        public void NotificarMudancaStatus(Chamado chamado)
        {
            string titulo = chamado.Informacoes.Problema.Titulo;
            _registrarMensagem($"[PUSH] Chamado '{titulo}' atualizado para: {chamado.Status}");
        }
    }
}
