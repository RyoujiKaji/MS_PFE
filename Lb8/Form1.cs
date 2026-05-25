using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using System.IO;

namespace Lb8
{
    public partial class Form1 : Form
    {
        private ActiveExperiment experiment;
        private List<ExperimentRun> experimentResults;
        private int currentExperimentIndex;
        private bool isExperimentRunning;

        public Form1()
        {
            InitializeComponent();
        }

        private void TxtLastName_TextChanged(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(txtLastName.Text))
            {
                int parallelCount = txtLastName.Text.Length * 10;
                nudParallelCount.Value = parallelCount;
                btnStartExperiment.Enabled = true;
            }
            else
            {
                nudParallelCount.Value = 10;
                btnStartExperiment.Enabled = false;
            }
        }

        private async void BtnStartExperiment_Click(object sender, EventArgs e)
        {
            if (isExperimentRunning) return;

            try
            {
                AddLog($"Установлено число параллельных испытаний: m = {txtLastName.Text.Length} x 10 = {nudParallelCount.Value}", Color.Cyan);

                isExperimentRunning = true;
                btnStartExperiment.Enabled = false;
                btnSaveResults.Enabled = false;
                txtLastName.Enabled = false;
                dgvPlanningMatrix.Rows.Clear();
                AddLog("", Color.Yellow);
                AddLog("НАЧАЛО ЭКСПЕРИМЕНТА", Color.Yellow);
                AddLog("", Color.Yellow);
                AddLog($"Фамилия: {txtLastName.Text}", Color.White);
                AddLog($"Число параллельных испытаний: {nudParallelCount.Value}", Color.Cyan);
                AddLog($"Диапазон варьирования факторов: +-30%", Color.Cyan);
                AddLog($"Время моделирования: {ModelConstants.T} с", Color.Cyan);
                AddLog("", Color.White);

                // Создаем эксперимент
                experiment = new ActiveExperiment((int)nudParallelCount.Value);
                experiment.SetLogger(AddLog); // Устанавливаем логгер

                // Запускаем эксперимент асинхронно
                experimentResults = await System.Threading.Tasks.Task.Run(() => experiment.RunFullExperiment());

                // Отображаем результаты
                DisplayResults(experimentResults);
                progressBar.Value = 100;
                lblStatus.Text = "Эксперимент завершен успешно!";
                lblStatus.ForeColor = Color.Green;
                btnSaveResults.Enabled = true;

                AddLog("", Color.White);
                AddLog("", Color.Yellow);
                AddLog("ЭКСПЕРИМЕНТ ЗАВЕРШЕН", Color.Yellow);
                AddLog("", Color.Yellow);
                AddLog("Матрица планирования построена. Результаты отображены в таблице.", Color.White);
                AddLog("Для сохранения результатов нажмите кнопку 'Сохранить результаты'", Color.Cyan);
            }
            catch (Exception ex)
            {
                AddLog($"ОШИБКА: {ex.Message}", Color.Red);
                MessageBox.Show($"Ошибка при проведении эксперимента: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                lblStatus.Text = "Ошибка при проведении эксперимента";
                lblStatus.ForeColor = Color.Red;
            }
            finally
            {
                isExperimentRunning = false;
                btnStartExperiment.Enabled = true;
                txtLastName.Enabled = true;
                progressTimer.Stop();
            }
        }

        private void ProgressTimer_Tick(object sender, EventArgs e)
        {
            if (progressBar.Value < progressBar.Maximum - 10)
            {
                progressBar.Value += 10;
            }
        }

        private void DisplayResults(List<ExperimentRun> results)
        {
            dgvPlanningMatrix.Rows.Clear();

            foreach (var run in results)
            {
                dgvPlanningMatrix.Rows.Add(
                    run.OriginalOrder,
                    run.X1,
                    run.X2,
                    run.X3,
                    run.P_value.ToString("F2"),
                    run.A_value.ToString("F4"),
                    run.M_value.ToString("F2"),
                    run.X2_mean.ToString("F2")
                );

                // Цвет строк в зависимости от значения Y
                if (run.X2_mean > 500)
                {
                    dgvPlanningMatrix.Rows[dgvPlanningMatrix.Rows.Count - 1].DefaultCellStyle.BackColor = Color.LightGreen;
                }
                else if (run.X2_mean > 200)
                {
                    dgvPlanningMatrix.Rows[dgvPlanningMatrix.Rows.Count - 1].DefaultCellStyle.BackColor = Color.LightYellow;
                }
                else
                {
                    dgvPlanningMatrix.Rows[dgvPlanningMatrix.Rows.Count - 1].DefaultCellStyle.BackColor = Color.LightPink;
                }
            }
        }

        private void BtnSaveResults_Click(object sender, EventArgs e)
        {
            if (experimentResults == null || experimentResults.Count == 0)
            {
                MessageBox.Show("Нет результатов для сохранения. Сначала проведите эксперимент.",
                    "Предупреждение", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    experiment.SaveToCsv(saveFileDialog.FileName, experimentResults);
                    AddLog($"", Color.White);
                    AddLog($"Результаты сохранены в файл: {saveFileDialog.FileName}", Color.Green);
                    MessageBox.Show($"Результаты успешно сохранены!\n\nФайл: {saveFileDialog.FileName}",
                        "Сохранение", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при сохранении: {ex.Message}", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    AddLog($"Ошибка сохранения: {ex.Message}", Color.Red);
                }
            }
        }

        private void AddLog(string message, Color color)
        {
            if (txtLog.InvokeRequired)
            {
                txtLog.Invoke(new Action(() => AddLog(message, color)));
                return;
            }

            txtLog.SelectionStart = txtLog.TextLength;
            txtLog.SelectionLength = 0;
            txtLog.SelectionColor = color;
            txtLog.AppendText(message + Environment.NewLine);
            txtLog.ScrollToCaret();
        }
    }
}