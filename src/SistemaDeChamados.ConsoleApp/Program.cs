using System;
using SistemaDeChamados.Application.Services;
using SistemaDeChamados.Domain.Entities;
using SistemaDeChamados.Domain.Services.Impl;
using SistemaDeChamados.Domain.ValueObjects;
using SistemaDeChamados.Infrastructure.Adapters;
using SistemaDeChamados.Infrastructure.Notifications;
using SistemaDeChamados.Infrastructure.Repositories;

namespace SistemaDeChamados.ConsoleApp
{
    internal static class Program
    {
        private static void Main()
        {
            ChamadoAppService servico = CriarServicoAplicacao();

            var infoImpressora = new ChamadoInformacoes(
                new DadosProblema("Impressora sem conexão", "Impressora da recepção não responde na rede."),
                new OrigemChamado(1, 101));

            var infoCritico = new ChamadoInformacoes(
                new DadosProblema("Computador parado na triagem", "Equipamento parado impedindo atendimento a paciente."),
                new OrigemChamado(2, 102));

            servico.AbrirChamado(infoImpressora);
            Chamado chamadoCritico = servico.AbrirChamado(infoCritico);

            ExibirFilaPriorizada(servico);

            var atualizacao = new AtualizacaoAtendimentoInformacoes(501, "Substituição da fonte e reinício do terminal.");
            servico.RegistrarAtendimento(chamadoCritico.Id, atualizacao);

            var conclusao = new AtualizacaoAtendimentoInformacoes(501, "Terminal validado pela equipe de triagem.");
            servico.EncerrarChamado(chamadoCritico.Id, conclusao);

            ExibirFilaPriorizada(servico);
        }

        private static ChamadoAppService CriarServicoAplicacao()
        {
            return new ChamadoAppService(
                new InMemoryChamadoRepository(),
                new ChamadoBuilder(),
                new IaClassificadorAdapter(),
                new PriorizacaoPorUrgenciaIaStrategy(),
                new NotificacaoPushObserver());
        }

        private static void ExibirFilaPriorizada(ChamadoAppService servico)
        {
            Console.WriteLine("\n--- Fila Priorizada pela IA ---");
            foreach (Chamado chamado in servico.ListarFilaPriorizada())
            {
                string titulo = chamado.Informacoes.Problema.Titulo;
                Console.WriteLine($"[{chamado.Urgencia}] {titulo} | Status: {chamado.Status} | Previsão: {chamado.HorasPrevistasResolucao}h");
            }
        }
    }
}
