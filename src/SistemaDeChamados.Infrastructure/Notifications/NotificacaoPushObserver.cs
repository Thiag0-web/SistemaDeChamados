using System;
using SistemaDeChamados.Domain.Entities;
using SistemaDeChamados.Domain.Services;

namespace SistemaDeChamados.Infrastructure.Notifications
{
    public class NotificacaoPushObserver : INotificacaoObserver
    {
        public void NotificarMudancaStatus(Chamado chamado)
        {
            string titulo = chamado.Informacoes.Problema.Titulo;
            Console.WriteLine($"[PUSH] Chamado '{titulo}' atualizado para: {chamado.Status}");
        }
    }
}
