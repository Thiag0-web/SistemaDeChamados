using System;
using System.Collections.Generic;
using SistemaDeChamados.Domain.Enums;
using SistemaDeChamados.Domain.ValueObjects;

namespace SistemaDeChamados.Domain.Entities
{
    public class Chamado
    {
        private readonly List<HistoricoAtendimento> _historico = new();

        public Guid Id { get; }
        public ChamadoInformacoes Informacoes { get; }
        public NivelUrgencia Urgencia { get; }
        public int HorasPrevistasResolucao { get; }
        public StatusChamado Status { get; private set; }
        public DateTime DataAbertura { get; }
        public IReadOnlyCollection<HistoricoAtendimento> Historico => _historico.AsReadOnly();

        public Chamado(ChamadoInformacoes informacoes, TriagemIaResultado triagem)
        {
            Informacoes = informacoes ?? throw new ArgumentNullException(nameof(informacoes));
            if (triagem is null)
                throw new ArgumentNullException(nameof(triagem));

            Id = Guid.NewGuid();
            Urgencia = triagem.Urgencia;
            HorasPrevistasResolucao = triagem.HorasPrevistas;
            Status = StatusChamado.Aberto;
            DataAbertura = DateTime.UtcNow;
        }

        public void IniciarAtendimento(AtualizacaoAtendimentoInformacoes atualizacao)
        {
            ValidarChamadoNaoEncerrado();
            Status = StatusChamado.EmAtendimento;
            _historico.Add(new HistoricoAtendimento(atualizacao));
        }

        public void Encerrar(AtualizacaoAtendimentoInformacoes atualizacao)
        {
            ValidarChamadoNaoEncerrado();
            Status = StatusChamado.Encerrado;
            _historico.Add(new HistoricoAtendimento(atualizacao));
        }

        private void ValidarChamadoNaoEncerrado()
        {
            if (Status == StatusChamado.Encerrado)
                throw new InvalidOperationException("O chamado já está encerrado.");
        }
    }
}
