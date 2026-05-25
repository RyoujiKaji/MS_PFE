namespace Lb8
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        // Элементы управления
        private TextBox txtLastName;
        private NumericUpDown nudParallelCount;
        private Button btnStartExperiment;
        private Button btnSaveResults;
        private DataGridView dgvPlanningMatrix;
        private RichTextBox txtLog;
        private ProgressBar progressBar;
        private Label lblStatus;
        private SaveFileDialog saveFileDialog;
        private GroupBox grpInput;
        private GroupBox grpResults;
        private GroupBox grpLog;
        private Label lblLastName;
        private Label lblParallelInfo;
        private Label lblVariationRange;
        private Label lblSimulationTime;
        private System.Windows.Forms.Timer progressTimer;

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Text = "Form1";

            InitializeCustomComponents();
        }

        #endregion

        private void InitializeCustomComponents()
        {
            // Настройка формы
            this.Text = "Полный факторный эксперимент";
            this.Size = new Size(1300, 850);
            this.MinimumSize = new Size(1200, 800);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.WhiteSmoke;

            // Группа ввода
            grpInput = new GroupBox
            {
                Text = "Параметры эксперимента",
                Location = new Point(12, 12),
                Size = new Size(450, 250),
                Font = new Font("Arial", 10, FontStyle.Bold)
            };

            lblLastName = new Label
            {
                Text = "Фамилия:",
                Location = new Point(20, 35),
                Size = new Size(100, 30),
                Font = new Font("Arial", 10),
                TextAlign = ContentAlignment.MiddleLeft
            };

            txtLastName = new TextBox
            {
                Location = new Point(130, 38),
                Size = new Size(180, 27),
                Font = new Font("Arial", 10)
            };
            txtLastName.TextChanged += TxtLastName_TextChanged;

            lblParallelInfo = new Label
            {
                Text = "Число параллельных испытаний:",
                Location = new Point(20, 75),
                Size = new Size(200, 30),
                Font = new Font("Arial", 10),
                TextAlign = ContentAlignment.MiddleLeft
            };

            nudParallelCount = new NumericUpDown
            {
                Location = new Point(230, 78),
                Size = new Size(80, 27),
                Minimum = 10,
                Maximum = 500,
                ReadOnly = true,
                Font = new Font("Arial", 10)
            };

            lblVariationRange = new Label
            {
                Text = "Диапазон варьирования: +-30%",
                Location = new Point(20, 115),
                Size = new Size(300, 30),
                Font = new Font("Arial", 10),
                ForeColor = Color.DarkBlue,
                TextAlign = ContentAlignment.MiddleLeft
            };

            lblSimulationTime = new Label
            {
                Text = $"Время моделирования: {ModelConstants.T} с",
                Location = new Point(20, 155),
                Size = new Size(250, 30),
                Font = new Font("Arial", 10),
                ForeColor = Color.DarkBlue,
                TextAlign = ContentAlignment.MiddleLeft
            };

            btnStartExperiment = new Button
            {
                Text = "Начать эксперимент",
                Location = new Point(150, 195),
                Size = new Size(160, 35),
             //   BackColor = Color.LightGreen,
                Font = new Font("Arial", 11, FontStyle.Bold),
                Enabled = false,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnStartExperiment.Click += BtnStartExperiment_Click;

            grpInput.Controls.AddRange(new Control[] {
                lblLastName, txtLastName, lblParallelInfo, nudParallelCount,
                lblVariationRange, lblSimulationTime, btnStartExperiment
            });

            // Группа результатов
            grpResults = new GroupBox
            {
                Text = "Матрица планирования",
                Location = new Point(12, 275),
                Size = new Size(650, 600),
                Font = new Font("Arial", 10, FontStyle.Bold)
            };

            dgvPlanningMatrix = new DataGridView
            {
                Location = new Point(10, 30),
                Size = new Size(630, 440),
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                ReadOnly = true,
                RowHeadersVisible = true,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Color.White,
                Font = new Font("Arial", 9),
                BorderStyle = BorderStyle.Fixed3D
            };

            // Настройка колонок таблицы
            dgvPlanningMatrix.Columns.Add("Order", "№");
            dgvPlanningMatrix.Columns.Add("X1", "P (выч)");
            dgvPlanningMatrix.Columns.Add("X2", "A (выч)");
            dgvPlanningMatrix.Columns.Add("X3", "M (выч)");
            dgvPlanningMatrix.Columns.Add("P_Value", "P");
            dgvPlanningMatrix.Columns.Add("A_Value", "A");
            dgvPlanningMatrix.Columns.Add("M_Value", "M");
            dgvPlanningMatrix.Columns.Add("Y_Mean", "X2");

            dgvPlanningMatrix.Columns["Order"].Width = 40;
            dgvPlanningMatrix.Columns["X1"].Width = 50;
            dgvPlanningMatrix.Columns["X2"].Width = 50;
            dgvPlanningMatrix.Columns["X3"].Width = 50;
            dgvPlanningMatrix.Columns["P_Value"].Width = 90;
            dgvPlanningMatrix.Columns["A_Value"].Width = 90;
            dgvPlanningMatrix.Columns["M_Value"].Width = 90;
            dgvPlanningMatrix.Columns["Y_Mean"].Width = 80;

            progressBar = new ProgressBar
            {
                Location = new Point(10, 480),
                Size = new Size(630, 25),
                Minimum = 0,
                Maximum = 100,
                Style = ProgressBarStyle.Continuous
            };

            lblStatus = new Label
            {
                Location = new Point(10, 512),
                Size = new Size(630, 25),
                Font = new Font("Arial", 9),
                ForeColor = Color.DarkGreen,
                Text = "Готов к работе",
                TextAlign = ContentAlignment.MiddleCenter
            };

            btnSaveResults = new Button
            {
                Text = "Сохранить результаты",
                Location = new Point(225, 540),
                Size = new Size(200, 35),
               // BackColor = Color.LightBlue,
                Font = new Font("Arial", 11, FontStyle.Bold),
                Enabled = false,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnSaveResults.Click += BtnSaveResults_Click;

            grpResults.Controls.AddRange(new Control[] {
                dgvPlanningMatrix, progressBar, lblStatus, btnSaveResults
            });

            // Группа лога
            grpLog = new GroupBox
            {
                Text = "Лог",
                Location = new Point(670, 12),
                Size = new Size(600, 860),
                Font = new Font("Arial", 10, FontStyle.Bold)
            };

            txtLog = new RichTextBox
            {
                Location = new Point(10, 30),
                Size = new Size(580, 805),
                ReadOnly = true,
                BackColor = Color.Black,
                ForeColor = Color.LightGreen,
                Font = new Font("Arial", 10),
                WordWrap = true,
                BorderStyle = BorderStyle.Fixed3D
            };

            grpLog.Controls.Add(txtLog);

            // Добавляем все группы на форму
            this.Controls.AddRange(new Control[] { grpInput, grpResults, grpLog });

            // Настройка диалога сохранения
            saveFileDialog = new SaveFileDialog
            {
                Filter = "CSV файлы (*.csv)|*.csv|Все файлы (*.*)|*.*",
                DefaultExt = "csv",
                FileName = $"experiment_results_{DateTime.Now:yyyyMMdd_HHmmss}.csv"
            };

            // Таймер для прогресса
            progressTimer = new System.Windows.Forms.Timer();
            progressTimer.Interval = 100;
            progressTimer.Tick += ProgressTimer_Tick;
        }
    }
}