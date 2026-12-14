using System;
using System.Drawing;
using System.Windows.Forms;
using SistemaDeChamados.Application.Services;
using SistemaDeChamados.Domain.Entities;
using SistemaDeChamados.Domain.Services.Impl;
using SistemaDeChamados.Domain.ValueObjects;
using SistemaDeChamados.Infrastructure.Adapters;
using SistemaDeChamados.Infrastructure.Repositories;

namespace SistemaDeChamados.DesktopApp
{
    public class MainForm : Form
    {
        private readonly ChamadoAppService _servico;
        private readonly TextBox _campoTitulo = new();
        private readonly TextBox _campoDescricao = new();
        private readonly TextBox _campoUnidade = new();
        private readonly TextBox _campoSolicitante = new();
        private readonly TextBox _campoTecnico = new();
        private readonly TextBox _campoProcedimento = new();
        private readonly ListView _tabelaFila = new();
        private readonly ListBox _listaNotificacoes = new();

        public MainForm()
        {
            _servico = CriarServicoAplicacao();
            ConfigurarJanela();
            ConstruirCabecalho();
            ConstruirPainelAbertura();
            ConstruirPainelFila();
            ConstruirPainelNotificacoes();
        }

        private ChamadoAppService CriarServicoAplicacao()
        {
            return new ChamadoAppService(
                new InMemoryChamadoRepository(),
                new ChamadoBuilder(),
                new IaClassificadorAdapter(),
                new PriorizacaoPorUrgenciaIaStrategy(),
                new NotificacaoTelaObserver(RegistrarNotificacao));
        }

        private void ConfigurarJanela()
        {
            Text = "Sistema de Chamados de Suporte Técnico";
            Size = new Size(940, 650);
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            BackColor = Color.FromArgb(245, 247, 250);
            Font = new Font("Segoe UI", 9.5F);
        }

        private void ConstruirCabecalho()
        {
            var cabecalho = new Panel
            {
                Location = new Point(0, 0),
                Size = new Size(940, 56),
                BackColor = Color.FromArgb(30, 58, 138)
            };

            var titulo = new Label
            {
                Text = "Sistema de Chamados — Triagem Inteligente",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 13F, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(20, 15)
            };

            cabecalho.Controls.Add(titulo);
            Controls.Add(cabecalho);
        }

        private void ConstruirPainelAbertura()
        {
            var painel = CriarGrupo("Abrir Novo Chamado", new Rectangle(20, 74, 340, 320));

            painel.Controls.Add(CriarRotulo("Título do chamado:", new Point(16, 30)));
            ConfigurarCampo(_campoTitulo, new Rectangle(16, 52, 305, 26));
            painel.Controls.Add(_campoTitulo);

            painel.Controls.Add(CriarRotulo("Descrição do problema:", new Point(16, 86)));
            ConfigurarCampo(_campoDescricao, new Rectangle(16, 108, 305, 70));
            _campoDescricao.Multiline = true;
            painel.Controls.Add(_campoDescricao);

            painel.Controls.Add(CriarRotulo("ID Unidade:", new Point(16, 188)));
            ConfigurarCampo(_campoUnidade, new Rectangle(16, 210, 140, 26));
            _campoUnidade.Text = "1";
            painel.Controls.Add(_campoUnidade);

            painel.Controls.Add(CriarRotulo("ID Solicitante:", new Point(181, 188)));
            ConfigurarCampo(_campoSolicitante, new Rectangle(181, 210, 140, 26));
            _campoSolicitante.Text = "101";
            painel.Controls.Add(_campoSolicitante);

            var botaoAbrir = CriarBotao("Abrir Chamado", new Rectangle(16, 256, 305, 38));
            botaoAbrir.BackColor = Color.FromArgb(37, 99, 235);
            botaoAbrir.Click += AoAbrirChamado;
            painel.Controls.Add(botaoAbrir);

            Controls.Add(painel);
        }

        private void ConstruirPainelFila()
        {
            var painel = CriarGrupo("Fila Priorizada pela IA", new Rectangle(380, 74, 525, 515));

            _tabelaFila.Location = new Point(16, 30);
            _tabelaFila.Size = new Size(492, 280);
            _tabelaFila.View = View.Details;
            _tabelaFila.FullRowSelect = true;
            _tabelaFila.GridLines = true;
            _tabelaFila.MultiSelect = false;

            _tabelaFila.Columns.Add("Urgência", 85);
            _tabelaFila.Columns.Add("Título", 215);
            _tabelaFila.Columns.Add("Status", 110);
            _tabelaFila.Columns.Add("Previsão", 75);
            painel.Controls.Add(_tabelaFila);

            painel.Controls.Add(CriarRotulo("ID Técnico:", new Point(16, 326)));
            ConfigurarCampo(_campoTecnico, new Rectangle(16, 348, 120, 26));
            _campoTecnico.Text = "501";
            painel.Controls.Add(_campoTecnico);

            painel.Controls.Add(CriarRotulo("Procedimento realizado:", new Point(152, 326)));
            ConfigurarCampo(_campoProcedimento, new Rectangle(152, 348, 356, 26));
            painel.Controls.Add(_campoProcedimento);

            var botaoAtender = CriarBotao("Iniciar Atendimento", new Rectangle(16, 396, 236, 38));
            botaoAtender.BackColor = Color.FromArgb(15, 118, 110);
            botaoAtender.Click += AoIniciarAtendimento;
            painel.Controls.Add(botaoAtender);

            var botaoEncerrar = CriarBotao("Encerrar Chamado", new Rectangle(272, 396, 236, 38));
            botaoEncerrar.BackColor = Color.FromArgb(180, 83, 9);
            botaoEncerrar.Click += AoEncerrarChamado;
            painel.Controls.Add(botaoEncerrar);

            var dica = CriarRotulo("Selecione um chamado na tabela acima para atender ou encerrar.", new Point(16, 452));
            dica.ForeColor = Color.FromArgb(100, 116, 139);
            painel.Controls.Add(dica);

            Controls.Add(painel);
        }

        private void ConstruirPainelNotificacoes()
        {
            var painel = CriarGrupo("Notificações Push (Observer)", new Rectangle(20, 404, 340, 185));

            _listaNotificacoes.Location = new Point(16, 28);
            _listaNotificacoes.Size = new Size(305, 142);
            _listaNotificacoes.BorderStyle = BorderStyle.FixedSingle;
            painel.Controls.Add(_listaNotificacoes);

            Controls.Add(painel);
        }

        private static GroupBox CriarGrupo(string titulo, Rectangle area)
        {
            return new GroupBox
            {
                Text = titulo,
                Bounds = area,
                BackColor = Color.White,
                ForeColor = Color.FromArgb(15, 23, 42),
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold)
            };
        }

        private static Label CriarRotulo(string texto, Point posicao)
        {
            return new Label
            {
                Text = texto,
                Location = posicao,
                AutoSize = true,
                Font = new Font("Segoe UI", 9F, FontStyle.Regular)
            };
        }

        private static void ConfigurarCampo(TextBox campo, Rectangle area)
        {
            campo.Bounds = area;
            campo.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
        }

        private static Button CriarBotao(string texto, Rectangle area)
        {
            return new Button
            {
                Text = texto,
                Bounds = area,
                FlatStyle = FlatStyle.Flat,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
        }

        private void AoAbrirChamado(object? sender, EventArgs e)
        {
            ExecutarComTratamento(AbrirChamadoPelaTela);
        }

        private void AoIniciarAtendimento(object? sender, EventArgs e)
        {
            ExecutarComTratamento(IniciarAtendimentoPelaTela);
        }

        private void AoEncerrarChamado(object? sender, EventArgs e)
        {
            ExecutarComTratamento(EncerrarChamadoPelaTela);
        }

        private void AbrirChamadoPelaTela()
        {
            int idUnidade = LerInteiro(_campoUnidade, "ID Unidade");
            int idSolicitante = LerInteiro(_campoSolicitante, "ID Solicitante");

            var informacoes = new ChamadoInformacoes(
                new DadosProblema(_campoTitulo.Text, _campoDescricao.Text),
                new OrigemChamado(idUnidade, idSolicitante));

            _servico.AbrirChamado(informacoes);
            LimparCamposAbertura();
            AtualizarTabelaFila();
        }

        private void IniciarAtendimentoPelaTela()
        {
            Chamado chamado = ObterChamadoSelecionado();
            AtualizacaoAtendimentoInformacoes atualizacao = LerAtualizacaoAtendimento();
            _servico.RegistrarAtendimento(chamado.Id, atualizacao);
            _campoProcedimento.Clear();
            AtualizarTabelaFila();
        }

        private void EncerrarChamadoPelaTela()
        {
            Chamado chamado = ObterChamadoSelecionado();
            AtualizacaoAtendimentoInformacoes conclusao = LerAtualizacaoAtendimento();
            _servico.EncerrarChamado(chamado.Id, conclusao);
            _campoProcedimento.Clear();
            AtualizarTabelaFila();
        }

        private void LimparCamposAbertura()
        {
            _campoTitulo.Clear();
            _campoDescricao.Clear();
            _campoTitulo.Focus();
        }

        private Chamado ObterChamadoSelecionado()
        {
            if (_tabelaFila.SelectedItems.Count == 0)
                throw new InvalidOperationException("Selecione um chamado na tabela.");

            return (Chamado)_tabelaFila.SelectedItems[0].Tag!;
        }

        private AtualizacaoAtendimentoInformacoes LerAtualizacaoAtendimento()
        {
            int idTecnico = LerInteiro(_campoTecnico, "ID Técnico");
            return new AtualizacaoAtendimentoInformacoes(idTecnico, _campoProcedimento.Text);
        }

        private static int LerInteiro(TextBox campo, string nomeCampo)
        {
            if (!int.TryParse(campo.Text, out int valor))
                throw new FormatException($"Informe um número inteiro válido para {nomeCampo}.");

            return valor;
        }

        private void AtualizarTabelaFila()
        {
            _tabelaFila.Items.Clear();
            foreach (Chamado chamado in _servico.ListarFilaPriorizada())
            {
                var item = new ListViewItem(chamado.Urgencia.ToString()) { Tag = chamado };
                item.SubItems.Add(chamado.Informacoes.Problema.Titulo);
                item.SubItems.Add(chamado.Status.ToString());
                item.SubItems.Add($"{chamado.HorasPrevistasResolucao}h");
                _tabelaFila.Items.Add(item);
            }
        }

        private void RegistrarNotificacao(string mensagem)
        {
            _listaNotificacoes.Items.Insert(0, mensagem);
        }

        private static void ExecutarComTratamento(Action acao)
        {
            try
            {
                acao();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}
