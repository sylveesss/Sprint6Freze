using System;
using System.Drawing;
using System.Windows.Forms;
using Tyuiu.FrezeTK.Sprint6.Review.V12.Lib;

namespace Tyuiu.FrezeTK.Sprint6.Review.V12
{
    public partial class FormMain_FTK : Form
    {
        private readonly DataService ds = new DataService();
        private int[,] currentMatrix;

        public FormMain_FTK()
        {
            InitializeComponent();
        }

        private void buttonGenerateMatrix_FTK_Click(object sender, EventArgs e)
        {
            try
            {
                int n = Convert.ToInt32(textBoxRowsN_FTK.Text.Trim());
                int m = Convert.ToInt32(textBoxColsM_FTK.Text.Trim());
                int n1 = Convert.ToInt32(textBoxRangeStartN1_FTK.Text.Trim());
                int n2 = Convert.ToInt32(textBoxRangeEndN2_FTK.Text.Trim());

                currentMatrix = ds.GenerateMatrix(n, m, n1, n2);
                DisplayMatrix(currentMatrix);
                textBoxResult_FTK.Clear();
            }
            catch (FormatException)
            {
                MessageBox.Show("Введите корректные целые числа для N, M, n1 и n2.", "Ошибка ввода", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (OverflowException)
            {
                MessageBox.Show("Введено слишком большое или слишком маленькое число.", "Ошибка ввода", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Ошибка проверки интервала", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonCalculate_FTK_Click(object sender, EventArgs e)
        {
            try
            {
                int n = Convert.ToInt32(textBoxRowsN_FTK.Text.Trim());
                int m = Convert.ToInt32(textBoxColsM_FTK.Text.Trim());
                int n1 = Convert.ToInt32(textBoxRangeStartN1_FTK.Text.Trim());
                int n2 = Convert.ToInt32(textBoxRangeEndN2_FTK.Text.Trim());
                int c = Convert.ToInt32(textBoxColumnC_FTK.Text.Trim());
                int k = Convert.ToInt32(textBoxStartIndexK_FTK.Text.Trim());
                int l = Convert.ToInt32(textBoxEndIndexL_FTK.Text.Trim());

                if (currentMatrix == null || currentMatrix.GetLength(0) != n || currentMatrix.GetLength(1) != m)
                {
                    currentMatrix = ds.GenerateMatrix(n, m, n1, n2);
                    DisplayMatrix(currentMatrix);
                }

                int result = ds.GetMatrix(currentMatrix, n1, n2, c, k, l);
                textBoxResult_FTK.Text = result.ToString();
                HighlightCountedCells(c, k, l);
            }
            catch (FormatException)
            {
                MessageBox.Show("Все параметры должны быть целыми числами.", "Ошибка ввода", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (OverflowException)
            {
                MessageBox.Show("Введено слишком большое или слишком маленькое число.", "Ошибка ввода", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Ошибка проверки данных", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DisplayMatrix(int[,] matrix)
        {
            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);

            dataGridViewMatrix_FTK.Rows.Clear();
            dataGridViewMatrix_FTK.Columns.Clear();
            dataGridViewMatrix_FTK.ColumnCount = cols;
            dataGridViewMatrix_FTK.RowCount = rows;

            for (int j = 0; j < cols; j++)
            {
                dataGridViewMatrix_FTK.Columns[j].HeaderText = j.ToString();
                dataGridViewMatrix_FTK.Columns[j].Width = 48;
                dataGridViewMatrix_FTK.Columns[j].SortMode = DataGridViewColumnSortMode.NotSortable;
            }

            for (int i = 0; i < rows; i++)
            {
                dataGridViewMatrix_FTK.Rows[i].HeaderCell.Value = i.ToString();
                for (int j = 0; j < cols; j++)
                {
                    dataGridViewMatrix_FTK.Rows[i].Cells[j].Value = matrix[i, j];
                    dataGridViewMatrix_FTK.Rows[i].Cells[j].Style.BackColor = Color.White;
                }
            }
        }

        private void HighlightCountedCells(int c, int k, int l)
        {
            for (int i = 0; i < dataGridViewMatrix_FTK.RowCount; i++)
            {
                for (int j = 0; j < dataGridViewMatrix_FTK.ColumnCount; j++)
                {
                    dataGridViewMatrix_FTK.Rows[i].Cells[j].Style.BackColor = Color.White;
                }
            }

            for (int i = k; i <= l; i++)
            {
                if (i % 2 != 0)
                {
                    dataGridViewMatrix_FTK.Rows[i].Cells[c].Style.BackColor = Color.LightGreen;
                }
            }
        }

        private void buttonHelp_FTK_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
                "Спринт ревью 6 | Вариант 12\n" +
                "Выполнил: Фрезе Т. К. | ИБКСб-26-1\n\n" +
                "1. Задайте N, M, n1, n2 и нажмите «Сгенерировать матрицу».\n" +
                "2. Укажите столбец C и диапазон строк [K; L] (нумерация с 0).\n" +
                "3. Нажмите «Выполнить расчёт» — подсчитанные ячейки подсветятся зелёным.",
                "О программе",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }
    }
}