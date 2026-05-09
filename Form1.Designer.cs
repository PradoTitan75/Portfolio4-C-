namespace PortfolioComercial
{
    partial class FormPrincipal
    {
        private System.ComponentModel.IContainer components = null;

        // ── Controles Globais ─────────────────────────────────
        private Panel panelHeader;
        private Label lblTitulo;
        private Label lblSubtitulo;
        private Label lblStatus;
        private ProgressBar progressBar;

        // ── TabControl ────────────────────────────────────────
        private TabControl tabControl;
        private TabPage tabAlunos;
        private TabPage tabConsultasLinq;
        private TabPage tabConfiguracao;

        // ── Aba Alunos ────────────────────────────────────────
        private Panel panelCadastro;
        private Panel panelGrade;
        private Label lblFormTitulo;
        private Label lblNome;
        private TextBox txtNome;
        private Label lblIdade;
        private NumericUpDown numIdade;
        private Label lblNota;
        private NumericUpDown numNota;
        private Button btnSalvar;
        private Button btnNovo;
        private Button btnExcluir;
        private Button btnCancelar;
        private Button btnSeedDados;
        private DataGridView dataGridAlunos;
        private Label lblTotalRegistros;

        // ── Painel Estatísticas (Aba Alunos) ──────────────────
        private Panel panelStats;
        private Label lblStatTotalLabel;
        private Label lblStatTotal;
        private Label lblStatMediaLabel;
        private Label lblStatMedia;
        private Label lblStatAprovadosLabel;
        private Label lblStatAprovados;
        private Label lblStatReprovadosLabel;
        private Label lblStatReprovados;

        // ── Aba LINQ ──────────────────────────────────────────
        private Panel panelLinqBotoes;
        private Button btnAprovadosEF;
        private Button btnAprovadosFluente;
        private Button btnAgrupar;
        private Button btnEstatisticas;
        private DataGridView dataGridLinq;
        private RichTextBox txtResultadoLinq;
        private Label lblLinqTitulo;

        // ── Aba Configuração ──────────────────────────────────
        private Label lblConnLabel;
        private TextBox txtConnectionString;
        private Button btnTestarConexao;
        private Button btnAplicarConexao;
        private Label lblStatusConexao;
        private RichTextBox txtSqlEsquema;
        private Label lblSqlTitulo;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();

            // ── Formulário ────────────────────────────────────
            this.Text            = "Sistema Escolar — LINQ + Entity Framework + MySQL";
            this.Name            = "FormPrincipal";
            this.Size            = new Size(1050, 720);
            this.MinimumSize     = new Size(900, 640);
            this.StartPosition   = FormStartPosition.CenterScreen;
            this.BackColor       = Color.FromArgb(18, 18, 30);
            this.ForeColor       = Color.White;
            this.Font            = new Font("Segoe UI", 9.5f);
            this.Load           += FormPrincipal_Load;

            // ── Header ────────────────────────────────────────
            panelHeader = new Panel
            {
                Dock      = DockStyle.Top,
                Height    = 80,
                BackColor = Color.FromArgb(30, 30, 50)
            };

            lblTitulo = new Label
            {
                Text      = "🎓  Sistema Escolar — LINQ & Entity Framework",
                Font      = new Font("Segoe UI", 16f, FontStyle.Bold),
                ForeColor = Color.FromArgb(130, 180, 255),
                Location  = new Point(20, 10),
                AutoSize  = true
            };

            lblSubtitulo = new Label
            {
                Text      = "Programação Comercial — MySQL · LINQ · Entity Framework Core",
                Font      = new Font("Segoe UI", 9f),
                ForeColor = Color.FromArgb(160, 160, 200),
                Location  = new Point(22, 42),
                AutoSize  = true
            };

            lblStatus = new Label
            {
                Text      = "Inicializando...",
                Font      = new Font("Segoe UI", 9f, FontStyle.Bold),
                ForeColor = Color.FromArgb(255, 193, 7),
                Anchor    = AnchorStyles.Top | AnchorStyles.Right,
                AutoSize  = true
            };
            lblStatus.Location = new Point(panelHeader.Width - lblStatus.Width - 20, 30);

            progressBar = new ProgressBar
            {
                Style    = ProgressBarStyle.Marquee,
                Dock     = DockStyle.Bottom,
                Height   = 4,
                Visible  = false,
                BackColor= Color.FromArgb(30, 30, 50)
            };

            panelHeader.Controls.AddRange(new Control[] { lblTitulo, lblSubtitulo, lblStatus, progressBar });
            panelHeader.Resize += (s, e) =>
            {
                lblStatus.Location = new Point(panelHeader.Width - lblStatus.Width - 20, 30);
            };

            // ── TabControl ────────────────────────────────────
            tabControl = new TabControl
            {
                Dock      = DockStyle.Fill,
                Font      = new Font("Segoe UI", 10f, FontStyle.Bold),
                Padding   = new Point(16, 6)
            };

            tabAlunos        = new TabPage("  📋 Alunos  ");
            tabConsultasLinq = new TabPage("  🔍 Consultas LINQ  ");
            tabConfiguracao  = new TabPage("  ⚙️ Configuração  ");

            foreach (var tab in new[] { tabAlunos, tabConsultasLinq, tabConfiguracao })
            {
                tab.BackColor = Color.FromArgb(22, 22, 38);
                tab.ForeColor = Color.White;
            }

            tabControl.TabPages.AddRange(new[] { tabAlunos, tabConsultasLinq, tabConfiguracao });

            // ══ Construir abas ════════════════════════════════
            ConstruirAbaAlunos();
            ConstruirAbaLinq();
            ConstruirAbaConfiguracao();

            this.Controls.Add(tabControl);
            this.Controls.Add(panelHeader);
            this.ResumeLayout(false);
        }

        // ═══════════════════════════════════════════════════════
        //  ABA ALUNOS
        // ═══════════════════════════════════════════════════════
        private void ConstruirAbaAlunos()
        {
            // ── Painel Formulário (esquerda) ──────────────────
            panelCadastro = new Panel
            {
                Width     = 280,
                Dock      = DockStyle.Left,
                BackColor = Color.FromArgb(26, 26, 44),
                Padding   = new Padding(16)
            };

            lblFormTitulo = new Label
            {
                Text      = "CADASTRO DE ALUNO",
                Font      = new Font("Segoe UI", 10f, FontStyle.Bold),
                ForeColor = Color.FromArgb(130, 180, 255),
                Dock      = DockStyle.Top,
                Height    = 36,
                TextAlign = ContentAlignment.MiddleLeft
            };

            lblNome = CriarLabel("Nome:");
            txtNome = new TextBox
            {
                Dock        = DockStyle.Top,
                Height      = 30,
                BackColor   = Color.FromArgb(40, 40, 65),
                ForeColor   = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                Font        = new Font("Segoe UI", 10f),
                MaxLength   = 100
            };

            lblIdade = CriarLabel("Idade:");
            numIdade = new NumericUpDown
            {
                Dock      = DockStyle.Top,
                Height    = 30,
                Minimum   = 1,
                Maximum   = 120,
                Value     = 18,
                BackColor = Color.FromArgb(40, 40, 65),
                ForeColor = Color.White,
                Font      = new Font("Segoe UI", 10f)
            };

            lblNota = CriarLabel("Nota (0–10):");
            numNota = new NumericUpDown
            {
                Dock          = DockStyle.Top,
                Height        = 30,
                Minimum       = 0,
                Maximum       = 10,
                DecimalPlaces = 1,
                Increment     = 0.1m,
                BackColor     = Color.FromArgb(40, 40, 65),
                ForeColor     = Color.White,
                Font          = new Font("Segoe UI", 10f)
            };

            btnSalvar = CriarBotao("💾 Salvar", Color.FromArgb(40, 100, 200));
            btnSalvar.Click += btnSalvar_Click;

            btnNovo = CriarBotao("➕ Novo", Color.FromArgb(60, 130, 60));
            btnNovo.Click += btnNovo_Click;

            btnCancelar = CriarBotao("✖ Cancelar", Color.FromArgb(90, 70, 70));
            btnCancelar.Click += btnCancelar_Click;

            btnExcluir = CriarBotao("🗑 Excluir", Color.FromArgb(160, 40, 40));
            btnExcluir.Enabled = false;
            btnExcluir.Click += btnExcluir_Click;

            btnSeedDados = CriarBotao("📥 Carregar Dados Demo", Color.FromArgb(100, 60, 140));
            btnSeedDados.Click += btnSeedDados_Click;

            // Painel Estatísticas
            panelStats = new Panel
            {
                Dock      = DockStyle.Bottom,
                Height    = 110,
                BackColor = Color.FromArgb(20, 20, 36)
            };

            Label lblStatsTitle = new Label
            {
                Text      = "ESTATÍSTICAS DA TURMA",
                Font      = new Font("Segoe UI", 8f, FontStyle.Bold),
                ForeColor = Color.FromArgb(130, 180, 255),
                Dock      = DockStyle.Top,
                Height    = 22,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding   = new Padding(4, 0, 0, 0)
            };

            var tblStats = new TableLayoutPanel
            {
                Dock        = DockStyle.Fill,
                ColumnCount = 2,
                RowCount    = 4,
                CellBorderStyle = TableLayoutPanelCellBorderStyle.None
            };
            tblStats.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 55f));
            tblStats.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45f));

            lblStatTotalLabel     = CriarStatLabel("Total:");
            lblStatTotal          = CriarStatValue("—");
            lblStatMediaLabel     = CriarStatLabel("Média:");
            lblStatMedia          = CriarStatValue("—");
            lblStatAprovadosLabel = CriarStatLabel("Aprovados:");
            lblStatAprovados      = CriarStatValue("—");
            lblStatReprovadosLabel= CriarStatLabel("Reprovados:");
            lblStatReprovados     = CriarStatValue("—");

            tblStats.Controls.Add(lblStatTotalLabel, 0, 0);
            tblStats.Controls.Add(lblStatTotal, 1, 0);
            tblStats.Controls.Add(lblStatMediaLabel, 0, 1);
            tblStats.Controls.Add(lblStatMedia, 1, 1);
            tblStats.Controls.Add(lblStatAprovadosLabel, 0, 2);
            tblStats.Controls.Add(lblStatAprovados, 1, 2);
            tblStats.Controls.Add(lblStatReprovadosLabel, 0, 3);
            tblStats.Controls.Add(lblStatReprovados, 1, 3);

            panelStats.Controls.AddRange(new Control[] { tblStats, lblStatsTitle });

            // Adicionar controles ao painel (ordem inversa = Dock Top)
            panelCadastro.Controls.Add(panelStats);
            panelCadastro.Controls.Add(btnSeedDados);
            panelCadastro.Controls.Add(CriarSpacer(10));
            panelCadastro.Controls.Add(btnExcluir);
            panelCadastro.Controls.Add(btnCancelar);
            panelCadastro.Controls.Add(btnNovo);
            panelCadastro.Controls.Add(btnSalvar);
            panelCadastro.Controls.Add(CriarSpacer(10));
            panelCadastro.Controls.Add(numNota);
            panelCadastro.Controls.Add(lblNota);
            panelCadastro.Controls.Add(numIdade);
            panelCadastro.Controls.Add(lblIdade);
            panelCadastro.Controls.Add(txtNome);
            panelCadastro.Controls.Add(lblNome);
            panelCadastro.Controls.Add(CriarSpacer(8));
            panelCadastro.Controls.Add(lblFormTitulo);

            // ── Painel Grade (direita) ────────────────────────
            panelGrade = new Panel { Dock = DockStyle.Fill, BackColor = Color.FromArgb(22, 22, 38) };

            dataGridAlunos = CriarDataGrid();
            dataGridAlunos.Columns.AddRange(new DataGridViewColumn[]
            {
                CriarColuna("ID",       "colId",    50,  false),
                CriarColuna("Nome",     "colNome",   180, true),
                CriarColuna("Idade",    "colIdade",  70,  false),
                CriarColuna("Nota",     "colNota",   70,  false),
                CriarColuna("Situação", "colSit",    120, false),
            });
            dataGridAlunos.CellClick += dataGridAlunos_CellClick;

            lblTotalRegistros = new Label
            {
                Text      = "0 registro(s)",
                Dock      = DockStyle.Bottom,
                Height    = 24,
                ForeColor = Color.FromArgb(160, 160, 200),
                Font      = new Font("Segoe UI", 8.5f),
                TextAlign = ContentAlignment.MiddleRight,
                Padding   = new Padding(0, 0, 8, 0)
            };

            panelGrade.Controls.Add(dataGridAlunos);
            panelGrade.Controls.Add(lblTotalRegistros);

            tabAlunos.Controls.Add(panelGrade);
            tabAlunos.Controls.Add(panelCadastro);
        }

        // ═══════════════════════════════════════════════════════
        //  ABA LINQ
        // ═══════════════════════════════════════════════════════
        private void ConstruirAbaLinq()
        {
            lblLinqTitulo = new Label
            {
                Text      = "🔍  Consultas LINQ — Demonstrações do Material",
                Font      = new Font("Segoe UI", 11f, FontStyle.Bold),
                ForeColor = Color.FromArgb(130, 180, 255),
                Dock      = DockStyle.Top,
                Height    = 36,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding   = new Padding(8, 0, 0, 0)
            };

            panelLinqBotoes = new Panel
            {
                Dock      = DockStyle.Top,
                Height    = 60,
                BackColor = Color.FromArgb(26, 26, 44),
                Padding   = new Padding(8, 10, 8, 8)
            };

            btnAprovadosEF = CriarBotaoLinq("📊 Aprovados — Query Syntax (EF)", Color.FromArgb(40, 100, 200));
            btnAprovadosEF.Click += btnAprovadosEF_Click;

            btnAprovadosFluente = CriarBotaoLinq("⚡ Aprovados — Method Syntax", Color.FromArgb(60, 130, 60));
            btnAprovadosFluente.Click += btnAprovadosFluente_Click;

            btnAgrupar = CriarBotaoLinq("📁 Group By — Situação", Color.FromArgb(140, 80, 160));
            btnAgrupar.Click += btnAgrupar_Click;

            btnEstatisticas = CriarBotaoLinq("📐 Agregações — Count/Avg/Max", Color.FromArgb(160, 90, 30));
            btnEstatisticas.Click += btnEstatisticas_Click;

            var flpBotoes = new FlowLayoutPanel
            {
                Dock     = DockStyle.Fill,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents  = false,
                AutoScroll    = true
            };
            flpBotoes.Controls.AddRange(new Control[]
            {
                btnAprovadosEF, btnAprovadosFluente, btnAgrupar, btnEstatisticas
            });
            panelLinqBotoes.Controls.Add(flpBotoes);

            // Grade resultado LINQ
            dataGridLinq = CriarDataGrid();
            dataGridLinq.Columns.AddRange(new DataGridViewColumn[]
            {
                CriarColuna("Nome",     "colLNome",  180, true),
                CriarColuna("Idade",    "colLIdade",  70, false),
                CriarColuna("Nota",     "colLNota",   70, false),
                CriarColuna("Situação", "colLSit",   120, false),
            });

            // Área de código/resultado
            txtResultadoLinq = new RichTextBox
            {
                Dock      = DockStyle.Bottom,
                Height    = 200,
                BackColor = Color.FromArgb(14, 14, 24),
                ForeColor = Color.FromArgb(180, 220, 255),
                Font      = new Font("Cascadia Code", 9f),
                ReadOnly  = true,
                ScrollBars= RichTextBoxScrollBars.Vertical,
                BorderStyle = BorderStyle.None
            };

            tabConsultasLinq.Controls.AddRange(new Control[]
            {
                dataGridLinq,
                txtResultadoLinq,
                panelLinqBotoes,
                lblLinqTitulo
            });
        }

        // ═══════════════════════════════════════════════════════
        //  ABA CONFIGURAÇÃO
        // ═══════════════════════════════════════════════════════
        private void ConstruirAbaConfiguracao()
        {
            var panelConf = new Panel
            {
                Dock    = DockStyle.Top,
                Height  = 200,
                Padding = new Padding(20)
            };

            var lblTitle = new Label
            {
                Text      = "⚙️  Configuração da Conexão MySQL",
                Font      = new Font("Segoe UI", 12f, FontStyle.Bold),
                ForeColor = Color.FromArgb(130, 180, 255),
                Dock      = DockStyle.Top,
                Height    = 36
            };

            lblConnLabel = new Label
            {
                Text      = "String de Conexão:",
                ForeColor = Color.FromArgb(200, 200, 230),
                Dock      = DockStyle.Top,
                Height    = 26,
                Font      = new Font("Segoe UI", 9.5f)
            };

            txtConnectionString = new TextBox
            {
                Dock        = DockStyle.Top,
                Height      = 30,
                Text        = "Server=localhost;Database=Escola;Uid=root;Pwd=;",
                BackColor   = Color.FromArgb(40, 40, 65),
                ForeColor   = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                Font        = new Font("Cascadia Code", 9.5f)
            };

            var panelBotoesConf = new FlowLayoutPanel
            {
                Dock          = DockStyle.Top,
                Height        = 46,
                FlowDirection = FlowDirection.LeftToRight,
                Padding       = new Padding(0, 8, 0, 0)
            };

            btnTestarConexao = CriarBotaoLinq("🔌 Testar Conexão", Color.FromArgb(40, 100, 200));
            btnTestarConexao.Click += btnTestarConexao_Click;

            btnAplicarConexao = CriarBotaoLinq("✅ Aplicar e Reconectar", Color.FromArgb(60, 130, 60));
            btnAplicarConexao.Click += btnAplicarConexao_Click;

            panelBotoesConf.Controls.AddRange(new Control[] { btnTestarConexao, btnAplicarConexao });

            lblStatusConexao = new Label
            {
                Text      = "",
                ForeColor = Color.FromArgb(255, 193, 7),
                Dock      = DockStyle.Top,
                Height    = 28,
                Font      = new Font("Segoe UI", 10f, FontStyle.Bold)
            };

            panelConf.Controls.AddRange(new Control[]
            {
                lblStatusConexao,
                panelBotoesConf,
                txtConnectionString,
                lblConnLabel,
                lblTitle
            });

            // SQL de criação do banco
            lblSqlTitulo = new Label
            {
                Text      = "📜  Script SQL — Banco de Dados do Material (Execute no MySQL):",
                Font      = new Font("Segoe UI", 10f, FontStyle.Bold),
                ForeColor = Color.FromArgb(130, 180, 255),
                Dock      = DockStyle.Top,
                Height    = 30,
                Padding   = new Padding(20, 0, 0, 0)
            };

            txtSqlEsquema = new RichTextBox
            {
                Dock      = DockStyle.Fill,
                BackColor = Color.FromArgb(14, 14, 24),
                ForeColor = Color.FromArgb(180, 220, 180),
                Font      = new Font("Cascadia Code", 9.5f),
                ReadOnly  = true,
                ScrollBars= RichTextBoxScrollBars.Vertical,
                BorderStyle = BorderStyle.None,
                Text =
@"-- ╔══════════════════════════════════════════════════════╗
-- ║  Script SQL — Material Programação Comercial         ║
-- ║  Execute este script no MySQL Workbench / phpMyAdmin ║
-- ╚══════════════════════════════════════════════════════╝

CREATE DATABASE IF NOT EXISTS Escola;
USE Escola;

CREATE TABLE IF NOT EXISTS alunos (
    id    INT PRIMARY KEY AUTO_INCREMENT,
    nome  VARCHAR(100) NOT NULL,
    idade INT          NOT NULL,
    nota  DOUBLE       NOT NULL
);

-- Dados do material da disciplina:
INSERT INTO alunos (nome, idade, nota) VALUES
  ('João',  20, 8.0),
  ('Maria', 22, 9.5),
  ('Ana',   19, 7.0),
  ('Pedro', 23, 6.7);

-- Verificar inserção:
SELECT * FROM alunos;

-- LINQ equivalente (gerado pelo Entity Framework):
-- SELECT `a`.`id`, `a`.`nome`, `a`.`idade`, `a`.`nota`
-- FROM `alunos` AS `a`
-- WHERE `a`.`nota` > 7
-- ORDER BY `a`.`nota` DESC;"
            };

            tabConfiguracao.Controls.AddRange(new Control[]
            {
                txtSqlEsquema,
                lblSqlTitulo,
                panelConf
            });
        }

        // ═══════════════════════════════════════════════════════
        //  HELPERS DE CRIAÇÃO DE CONTROLES
        // ═══════════════════════════════════════════════════════
        private void ConfigurarEstilosVisuais()
        {
            // Estilo das abas — feito em OnPaint não funciona bem no WinForms;
            // usando DrawMode via renderer externo seria mais complexo,
            // portanto mantemos o padrão mas com cores definidas no constructor.
        }

        private Label CriarLabel(string texto) => new Label
        {
            Text      = texto,
            ForeColor = Color.FromArgb(180, 200, 240),
            Dock      = DockStyle.Top,
            Height    = 22,
            Font      = new Font("Segoe UI", 9f, FontStyle.Bold)
        };

        private Label CriarStatLabel(string texto) => new Label
        {
            Text      = texto,
            ForeColor = Color.FromArgb(160, 160, 200),
            Dock      = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleLeft,
            Font      = new Font("Segoe UI", 8.5f),
            Padding   = new Padding(4, 0, 0, 0)
        };

        private Label CriarStatValue(string texto) => new Label
        {
            Text      = texto,
            ForeColor = Color.FromArgb(130, 200, 255),
            Dock      = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleLeft,
            Font      = new Font("Segoe UI", 8.5f, FontStyle.Bold)
        };

        private Button CriarBotao(string texto, Color corFundo) => new Button
        {
            Text      = texto,
            Dock      = DockStyle.Top,
            Height    = 36,
            BackColor = corFundo,
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font      = new Font("Segoe UI", 9.5f, FontStyle.Bold),
            Cursor    = Cursors.Hand,
            FlatAppearance = { BorderSize = 0 }
        };

        private Button CriarBotaoLinq(string texto, Color corFundo) => new Button
        {
            Text      = texto,
            Height    = 36,
            Width     = 220,
            BackColor = corFundo,
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font      = new Font("Segoe UI", 9f, FontStyle.Bold),
            Cursor    = Cursors.Hand,
            Margin    = new Padding(4, 0, 4, 0),
            FlatAppearance = { BorderSize = 0 }
        };

        private Panel CriarSpacer(int altura) => new Panel
        {
            Dock      = DockStyle.Top,
            Height    = altura,
            BackColor = Color.Transparent
        };

        private DataGridView CriarDataGrid() => new DataGridView
        {
            Dock                    = DockStyle.Fill,
            BackgroundColor         = Color.FromArgb(22, 22, 38),
            GridColor               = Color.FromArgb(50, 50, 80),
            BorderStyle             = BorderStyle.None,
            CellBorderStyle         = DataGridViewCellBorderStyle.SingleHorizontal,
            ColumnHeadersBorderStyle= DataGridViewHeaderBorderStyle.Single,
            RowHeadersVisible       = false,
            AllowUserToAddRows      = false,
            AllowUserToDeleteRows   = false,
            ReadOnly                = true,
            SelectionMode           = DataGridViewSelectionMode.FullRowSelect,
            AutoSizeColumnsMode     = DataGridViewAutoSizeColumnsMode.Fill,
            Font                    = new Font("Segoe UI", 10f),
            ForeColor               = Color.White,
            DefaultCellStyle        = new DataGridViewCellStyle
            {
                BackColor         = Color.FromArgb(28, 28, 46),
                ForeColor         = Color.White,
                SelectionBackColor= Color.FromArgb(60, 100, 180),
                SelectionForeColor= Color.White,
                Padding           = new Padding(4)
            },
            ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor         = Color.FromArgb(40, 40, 70),
                ForeColor         = Color.FromArgb(130, 180, 255),
                Font              = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                Padding           = new Padding(4)
            },
            AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor         = Color.FromArgb(24, 24, 42)
            }
        };

        private DataGridViewTextBoxColumn CriarColuna(string header, string name, int width, bool fill)
        {
            var col = new DataGridViewTextBoxColumn
            {
                HeaderText  = header,
                Name        = name,
                MinimumWidth= width,
            };
            if (fill) col.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            else col.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            col.Width = width;
            return col;
        }
    }
}
