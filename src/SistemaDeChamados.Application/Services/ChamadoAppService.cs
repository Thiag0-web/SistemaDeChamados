using System;
using System.Collections.Generic;
using SistemaDeChamados.Domain.Entities;
using SistemaDeChamados.Domain.Enums;
using SistemaDeChamados.Domain.Repositories;
using SistemaDeChamados.Domain.Services;
using SistemaDeChamados.Domain.ValueObjects;

namespace SistemaDeChamados.Application.Services
{
    public class ChamadoAppService
    {
        private readonly IChamadoRepository _chamadoRepository;
        private readonly IChamadoBuilder _chamadoBuilder;
        private readonly IClassificadorIaAdapter _iaAdapter;
        private readonly IPriorizacaoChamadoStrategy _priorizacaoStrategy;
        private readonly INotificacaoObserver _notificacaoObserver;

        public ChamadoAppService(
            IChamadoRepository chamadoRepository,
            IChamadoBuilder chamadoBuilder,
            IClassificadorIaAdapter iaAdapter,
            IPriorizacaoChamadoStrategy priorizacaoStrategy,
            INotificacaoObserver notificacaoObserver)
        {
            _chamadoRepository = chamadoRepository ?? throw new ArgumentNullException(nameof(chamadoRepository));
            _chamadoBuilder = chamadoBuilder ?? throw new ArgumentNullException(nameof(chamadoBuilder));
            _iaAdapter = iaAdapter ?? throw new ArgumentNullException(nameof(iaAdapter));
            _priorizacaoStrategy = priorizacaoStrategy ?? throw new ArgumentNullException(nameof(priorizacaoStrategy));
            _notificacaoObserver = notificacaoObserver ?? throw new ArgumentNullException(nameof(notificacaoObserver));
        }

        public Chamado AbrirChamado(ChamadoInformacoes informacoes)
        {
            string descricao = informacoes.Problema.Descricao;
            NivelUrgencia urgencia = _iaAdapter.ClassificarUrgencia(descricao);
            int horasPrevistas = _iaAdapter.PreverTempoResolucaoEmHoras(descricao);

            Chamado chamado = _chamadoBuilder
                .ComInformacoes(informacoes)
                .ComUrgencia(urgencia)
                .ComPrevisaoResolucaoEmHoras(horasPrevistas)
                .Build();

            _chamadoRepository.Salvar(chamado);
            _notificacaoObserver.NotificarMudancaStatus(chamado);
            return chamado;
        }

        public void RegistrarAtendimento(Guid idChamado, AtualizacaoAtendimentoInformacoes atualizacao)
        {
            Chamado chamado = BuscarChamadoObrigatorio(idChamado);
            chamado.IniciarAtendimento(atualizacao);
            _chamadoRepository.Salvar(chamado);
            _notificacaoObserver.NotificarMudancaStatus(chamado);
        }

        public void EncerrarChamado(Guid idChamado, AtualizacaoAtendimentoInformacoes atualizacao)
        {
            Chamado chamado = BuscarChamadoObrigatorio(idChamado);
            chamado.Encerrar(atualizacao);
            _chamadoRepository.Salvar(chamado);
            _notificacaoObserver.NotificarMudancaStatus(chamado);
        }

        public IReadOnlyCollection<Chamado> ListarFilaPriorizada()
        {
            IReadOnlyCollection<Chamado> chamados = _chamadoRepository.ListarTodos();
            return _priorizacaoStrategy.OrdenarFila(chamados);
        }

        private Chamado BuscarChamadoObrigatorio(Guid idChamado)
        {
            Chamado? chamado = _chamadoRepository.BuscarPorId(idChamado);
            if (chamado is null)
                throw new KeyNotFoundException("Chamado não encontrado.");

            return chamado;
        }
    }
}
