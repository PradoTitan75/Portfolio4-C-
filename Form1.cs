using PortfolioComercial.Models;
using PortfolioComercial.Services;
using PortfolioComercial.Data;

namespace PortfolioComercial
{
    public partial class FormPrincipal : Form
    {
        private List<Aluno> _alunosCached = new();
        private Aluno? _alunoSelecionado = null;

        public FormPrincipal()
        {
            InitializeComponent();
            ConfigurarEstilosVisuais();
        }

        // ══════════════════════════════════════════════════════
        //  INICIALIZAÇÃO
        // ══════════════════════════════════════════════════════
        private async void FormPrincipal_Load(object sender, EventArgs e)
        {
            await InicializarAsync();
        }

        private async Task InicializarAsync()
        {
            MostrarStatus("Conectando ao banco de dados...", Color.FromArgb(255, 193, 7));
            bool ok = await AlunoService.TestarConexaoAsync();

            if (ok)
            {
                MostrarStatus("✅ Conectado ao MySQL", Color.FromArgb(40, 167, 69));
                await AlunoService.InicializarBancoAsync();
                await CarregarDadosAsync();
            }
            else
            {
                MostrarStatus("❌ Sem conexão com MySQL — Configure a string de conexão", Color.FromArgb(220, 53, 69));
                MessageBox.Show(
                    "Não foi possível conectar ao MySQL.\n\n" +
                    "Vá em Configurações → String de Conexão e ajuste os dados do servidor.",
                    "Conexão não estabelecida",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }

        // ══════════════════════════════════════════════════════
        //  CARREGAR / LISTAR
        // ══════════════════════════════════════════════════════
        private async Task CarregarDadosAsync()
        {
            try
            {
                SetLoadingState(true);
                _alunosCached = await AlunoService.ObterTodosAsync();
                PopularGrid(_alunosCached);
                await AtualizarEstatisticasAsync();
                MostrarStatus($"✅ {_alunosCached.Count} aluno(s) carregado(s)", Color.FromArgb(40, 167, 69));
            }
            catch (Exception ex)
            {
                MostrarStatus("❌ Erro ao carregar dados", Color.FromArgb(220, 53, 69));
                MessageBox.Show($"Erro: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                SetLoadingState(false);
            }
        }

        private void PopularGrid(List<Aluno> alunos)
        {
            dataGridAlunos.Rows.Clear();
            foreach (var a in alunos)
            {
                int rowIdx = dataGridAlunos.Rows.Add(
                    a.Id, a.Nome, a.Idade, a.Nota.ToString("F1"), a.SituacaoFormatada);

                // Colorir linha conforme situação
                var row = dataGridAlunos.Rows[rowIdx];
                if (a.Nota >= 7)
                    row.DefaultCellStyle.ForeColor = Color.FromArgb(40, 220, 120);
                else
                    row.DefaultCellStyle.ForeColor = Color.FromArgb(255, 100, 100);
            }
            lblTotalRegistros.Text = $"{alunos.Count} registro(s)";
        }

        // ══════════════════════════════════════════════════════
        //  CRUD
        // ══════════════════════════════════════════════════════
        private async void btnSalvar_Click(object sender, EventArgs e)
        {
            if (!ValidarFormulario()) return;

            try
            {
                SetLoadingState(true);
                var aluno = new Aluno
                {
                    Nome  = txtNome.Text.Trim(),
                    Idade = (int)numIdade.Value,
                    Nota  = (double)numNota.Value
                };

                if (_alunoSelecionado == null)
                {
                    await AlunoService.AdicionarAsync(aluno);
                    MostrarStatus("✅ Aluno adicionado com sucesso!", Color.FromArgb(40, 167, 69));
                }
                else
                {
                    aluno.Id = _alunoSelecionado.Id;
                    await AlunoService.AtualizarAsync(aluno);
                    MostrarStatus("✅ Aluno atualizado com sucesso!", Color.FromArgb(40, 167, 69));
                }

                LimparFormulario();
                await CarregarDadosAsync();
            }
            catch (Exception ex)
            {
                MostrarStatus("❌ Erro ao salvar", Color.FromArgb(220, 53, 69));
                MessageBox.Show($"Erro: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                SetLoadingState(false);
            }
        }

        private async void btnExcluir_Click(object sender, EventArgs e)
        {
            if (_alunoSelecionado == null)
            {
                MessageBox.Show("Selecione um aluno na tabela para excluir.", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var confirm = MessageBox.Show(
                $"Excluir o aluno \"{_alunoSelecionado.Nome}\"?",
                "Confirmar Exclusão",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes) return;

            try
            {
                SetLoadingState(true);
                await AlunoService.ExcluirAsync(_alunoSelecionado.Id);
                LimparFormulario();
                await CarregarDadosAsync();
                MostrarStatus("✅ Aluno excluído!", Color.FromArgb(40, 167, 69));
            }
            catch (Exception ex)
            {
                MostrarStatus("❌ Erro ao excluir", Color.FromArgb(220, 53, 69));
                MessageBox.Show($"Erro: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                SetLoadingState(false);
            }
        }

        private void btnNovo_Click(object sender, EventArgs e)
        {
            LimparFormulario();
            txtNome.Focus();
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            LimparFormulario();
        }

        // ══════════════════════════════════════════════════════
        //  CONSULTAS LINQ
        // ══════════════════════════════════════════════════════
        private async void btnAprovadosEF_Click(object sender, EventArgs e)
        {
            try
            {
                SetLoadingState(true);
                // LINQ Query Syntax — igual ao material da disciplina (EF → MySQL)
                var aprovados = await AlunoService.AprovadosOrdenadosAsync();
                PopularGridLinq(aprovados, "Aprovados (Nota > 7) — Query Syntax → SQL gerado pelo EF");
                ExibirCodigoLinq(
                    "// LINQ Query Syntax (Entity Framework → MySQL)\n" +
                    "var aprovados = from aluno in context.Alunos\n" +
                    "                where aluno.Nota > 7\n" +
                    "                orderby aluno.Nota descending\n" +
                    "                select aluno;\n\n" +
                    "// SQL gerado automaticamente pelo EF:\n" +
                    "// SELECT * FROM alunos WHERE nota > 7 ORDER BY nota DESC");
                tabControl.SelectedTab = tabConsultasLinq;
            }
            finally { SetLoadingState(false); }
        }

        private async void btnAprovadosFluente_Click(object sender, EventArgs e)
        {
            try
            {
                SetLoadingState(true);
                // LINQ Method Syntax — mesmo resultado, sintaxe fluente
                var aprovados = await AlunoService.AprovadosFluenteAsync();
                PopularGridLinq(aprovados, "Aprovados — Method Syntax (Fluente)");
                ExibirCodigoLinq(
                    "// LINQ Method Syntax (equivalente ao Query Syntax)\n" +
                    "var aprovados = context.Alunos\n" +
                    "    .Where(a => a.Nota > 7)\n" +
                    "    .OrderByDescending(a => a.Nota)\n" +
                    "    .ToListAsync();\n\n" +
                    "// Ambas sintaxes geram o mesmo SQL!");
                tabControl.SelectedTab = tabConsultasLinq;
            }
            finally { SetLoadingState(false); }
        }

        private async void btnAgrupar_Click(object sender, EventArgs e)
        {
            try
            {
                SetLoadingState(true);
                var grupos = await AlunoService.AgrupoPorSituacaoAsync();

                txtResultadoLinq.Clear();
                txtResultadoLinq.AppendText("── AGRUPAMENTO LINQ por Situação ─────────────────\n\n");
                txtResultadoLinq.AppendText("// group by em coleção em memória\n");
                txtResultadoLinq.AppendText("var grupos = from aluno in todos\n");
                txtResultadoLinq.AppendText("             group aluno by (aluno.Nota >= 7 ? \"Aprovado\" : \"Reprovado\") into g\n");
                txtResultadoLinq.AppendText("             select g;\n\n");
                txtResultadoLinq.AppendText("─────────────────────────────────────────────────\n\n");

                foreach (var g in grupos)
                {
                    txtResultadoLinq.AppendText($"[{g.Key.ToUpper()}] — {g.Value.Count} aluno(s):\n");
                    foreach (var a in g.Value.OrderByDescending(x => x.Nota))
                        txtResultadoLinq.AppendText($"   • {a.Nome,-20} Nota: {a.Nota:F1}\n");
                    txtResultadoLinq.AppendText("\n");
                }

                // Popular a grade: Aprovados primeiro, depois Reprovados
                dataGridLinq.Rows.Clear();
                foreach (var situacao in new[] { "Aprovado", "Reprovado" })
                {
                    if (!grupos.ContainsKey(situacao)) continue;
                    foreach (var a in grupos[situacao].OrderByDescending(x => x.Nota))
                    {
                        int rowIdx = dataGridLinq.Rows.Add(a.Nome, a.Idade, a.Nota.ToString("F1"), a.SituacaoFormatada);
                        dataGridLinq.Rows[rowIdx].DefaultCellStyle.ForeColor =
                            situacao == "Aprovado" ? Color.FromArgb(40, 220, 120) : Color.FromArgb(255, 100, 100);
                    }
                }
                tabControl.SelectedTab = tabConsultasLinq;
            }
            finally { SetLoadingState(false); }
        }

        private async void btnEstatisticas_Click(object sender, EventArgs e)
        {
            try
            {
                SetLoadingState(true);
                var (total, media, maior, menor, aprovados) = await AlunoService.EstatisticasAsync();

                txtResultadoLinq.Clear();
                txtResultadoLinq.AppendText("── AGREGAÇÕES LINQ ───────────────────────────────\n\n");
                txtResultadoLinq.AppendText("// Operações de agregação em coleção\n");
                txtResultadoLinq.AppendText("int total       = todos.Count();\n");
                txtResultadoLinq.AppendText("double media    = todos.Average(a => a.Nota);\n");
                txtResultadoLinq.AppendText("double maior    = todos.Max(a => a.Nota);\n");
                txtResultadoLinq.AppendText("double menor    = todos.Min(a => a.Nota);\n");
                txtResultadoLinq.AppendText("int aprovados   = todos.Count(a => a.Nota > 7);\n\n");
                txtResultadoLinq.AppendText("─────────────────────────────────────────────────\n\n");
                txtResultadoLinq.AppendText($"📊 Total de alunos  : {total}\n");
                txtResultadoLinq.AppendText($"📈 Maior nota       : {maior:F1}\n");
                txtResultadoLinq.AppendText($"📉 Menor nota       : {menor:F1}\n");
                txtResultadoLinq.AppendText($"📐 Média da turma   : {media:F2}\n");
                txtResultadoLinq.AppendText($"✅ Aprovados        : {aprovados}\n");
                txtResultadoLinq.AppendText($"❌ Reprovados       : {total - aprovados}\n");

                dataGridLinq.Rows.Clear();
                tabControl.SelectedTab = tabConsultasLinq;
                await AtualizarEstatisticasAsync();
            }
            finally { SetLoadingState(false); }
        }

        private async void btnSeedDados_Click(object sender, EventArgs e)
        {
            try
            {
                SetLoadingState(true);
                await AlunoService.SeedDadosExemploAsync();
                await CarregarDadosAsync();
                MostrarStatus("✅ Dados de exemplo inseridos!", Color.FromArgb(40, 167, 69));
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally { SetLoadingState(false); }
        }

        // ══════════════════════════════════════════════════════
        //  CONFIGURAÇÕES
        // ══════════════════════════════════════════════════════
        private async void btnTestarConexao_Click(object sender, EventArgs e)
        {
            EscolaContext.ConnectionString = txtConnectionString.Text.Trim();
            bool ok = await AlunoService.TestarConexaoAsync();
            if (ok)
            {
                lblStatusConexao.Text = "✅ Conexão bem-sucedida!";
                lblStatusConexao.ForeColor = Color.FromArgb(40, 220, 120);
                MostrarStatus("✅ Conectado!", Color.FromArgb(40, 167, 69));
            }
            else
            {
                lblStatusConexao.Text = "❌ Falha na conexão. Verifique os dados.";
                lblStatusConexao.ForeColor = Color.FromArgb(255, 100, 100);
                MostrarStatus("❌ Falha na conexão", Color.FromArgb(220, 53, 69));
            }
        }

        private async void btnAplicarConexao_Click(object sender, EventArgs e)
        {
            EscolaContext.ConnectionString = txtConnectionString.Text.Trim();
            await InicializarAsync();
        }

        // ══════════════════════════════════════════════════════
        //  EVENTOS DA GRADE
        // ══════════════════════════════════════════════════════
        private void dataGridAlunos_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= _alunosCached.Count) return;

            // Busca o aluno pelo Id da célula
            if (int.TryParse(dataGridAlunos.Rows[e.RowIndex].Cells[0].Value?.ToString(), out int id))
            {
                _alunoSelecionado = _alunosCached.FirstOrDefault(a => a.Id == id);
                if (_alunoSelecionado != null)
                {
                    txtNome.Text      = _alunoSelecionado.Nome;
                    numIdade.Value    = _alunoSelecionado.Idade;
                    numNota.Value     = (decimal)_alunoSelecionado.Nota;
                    btnSalvar.Text    = "💾 Atualizar";
                    btnExcluir.Enabled = true;
                }
            }
        }

        // ══════════════════════════════════════════════════════
        //  HELPERS
        // ══════════════════════════════════════════════════════
        private bool ValidarFormulario()
        {
            if (string.IsNullOrWhiteSpace(txtNome.Text))
            {
                MessageBox.Show("Informe o nome do aluno.", "Validação",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNome.Focus();
                return false;
            }
            return true;
        }

        private void LimparFormulario()
        {
            _alunoSelecionado = null;
            txtNome.Clear();
            numIdade.Value = 18;
            numNota.Value  = 0;
            btnSalvar.Text = "💾 Salvar";
            btnExcluir.Enabled = false;
            dataGridAlunos.ClearSelection();
        }

        private void MostrarStatus(string msg, Color cor)
        {
            lblStatus.Text      = msg;
            lblStatus.ForeColor = cor;
        }

        private void SetLoadingState(bool loading)
        {
            progressBar.Visible  = loading;
            btnSalvar.Enabled    = !loading;
            btnExcluir.Enabled   = !loading && _alunoSelecionado != null;
        }

        private void PopularGridLinq(List<Aluno> alunos, string titulo)
        {
            dataGridLinq.Rows.Clear();
            foreach (var a in alunos)
            {
                int rowIdx = dataGridLinq.Rows.Add(a.Nome, a.Idade, a.Nota.ToString("F1"), a.SituacaoFormatada);
                dataGridLinq.Rows[rowIdx].DefaultCellStyle.ForeColor =
                    a.Nota >= 7 ? Color.FromArgb(40, 220, 120) : Color.FromArgb(255, 100, 100);
            }
            txtResultadoLinq.Clear();
            txtResultadoLinq.AppendText($"── {titulo} ─────────────\n\n");
            txtResultadoLinq.AppendText($"Retornou {alunos.Count} resultado(s).\n");
        }

        private void ExibirCodigoLinq(string codigo)
        {
            txtResultadoLinq.AppendText("\n── Código LINQ Executado ─────────────────────────\n\n");
            txtResultadoLinq.AppendText(codigo);
        }

        private async Task AtualizarEstatisticasAsync()
        {
            if (_alunosCached.Any())
            {
                var (total, media, maior, menor, aprovados) = await AlunoService.EstatisticasAsync();
                lblStatTotal.Text     = total.ToString();
                lblStatMedia.Text     = media.ToString("F2");
                lblStatAprovados.Text = aprovados.ToString();
                lblStatReprovados.Text = (total - aprovados).ToString();
            }
        }
    }
}
