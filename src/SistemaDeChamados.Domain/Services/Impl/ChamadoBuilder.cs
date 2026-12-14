using System;
using SistemaDeChamados.Domain.Entities;
using SistemaDeChamados.Domain.Enums;
using SistemaDeChamados.Domain.ValueObjects;

namespace SistemaDeChamados.Domain.Services.Impl
{
    public class ChamadoBuilder : IChamadoBuilder
    {
        private ChamadoInformacoes? _informacoes;
        private NivelUrgencia _urgencia = NivelUrgencia.Media;
        private int _horasPrevistas = 24;

        public IChamadoBuilder ComInformacoes(ChamadoInformacoes informacoes)
        {
            _informacoes = informacoes;
            return this;
        }

        public IChamadoBuilder ComUrgencia(NivelUrgencia urgencia)
        {
            _urgencia = urgencia;
            return this;
        }

        public IChamadoBuilder ComPrevisaoResolucaoEmHoras(int horasPrevistas)
        {
            _horasPrevistas = horasPrevistas;
            return this;
        }

        public Chamado Build()
        {
            if (_informacoes is null)
                throw new InvalidOperationException("Informações do chamado são obrigatórias.");

            var triagem = new TriagemIaResultado(_urgencia, _horasPrevistas);
            return new Chamado(_informacoes, triagem);
        }
    }
}
