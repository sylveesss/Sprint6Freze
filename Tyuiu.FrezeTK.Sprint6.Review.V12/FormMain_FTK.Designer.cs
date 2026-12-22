namespace Tyuiu.FrezeTK.Sprint6.Review.V12
{
    partial class FormMain_FTK
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.groupBoxTask_FTK = new System.Windows.Forms.GroupBox();
            this.labelTaskDescription_FTK = new System.Windows.Forms.Label();
            this.groupBoxParams_FTK = new System.Windows.Forms.GroupBox();
            this.labelRowsN_FTK = new System.Windows.Forms.Label();
            this.textBoxRowsN_FTK = new System.Windows.Forms.TextBox();
            this.labelColsM_FTK = new System.Windows.Forms.Label();
            this.textBoxColsM_FTK = new System.Windows.Forms.TextBox();
            this.labelRangeStartN1_FTK = new System.Windows.Forms.Label();
            this.textBoxRangeStartN1_FTK = new System.Windows.Forms.TextBox();
            this.labelRangeEndN2_FTK = new System.Windows.Forms.Label();
            this.textBoxRangeEndN2_FTK = new System.Windows.Forms.TextBox();
            this.labelColumnC_FTK = new System.Windows.Forms.Label();
            this.textBoxColumnC_FTK = new System.Windows.Forms.TextBox();
            this.labelStartIndexK_FTK = new System.Windows.Forms.Label();
            this.textBoxStartIndexK_FTK = new System.Windows.Forms.TextBox();
            this.labelEndIndexL_FTK = new System.Windows.Forms.Label();
            this.textBoxEndIndexL_FTK = new System.Windows.Forms.TextBox();
            this.groupBoxMatrix_FTK = new System.Windows.Forms.GroupBox();
            this.dataGridViewMatrix_FTK = new System.Windows.Forms.DataGridView();
            this.groupBoxResult_FTK = new System.Windows.Forms.GroupBox();
            this.textBoxResult_FTK = new System.Windows.Forms.TextBox();
            this.buttonGenerateMatrix_FTK = new System.Windows.Forms.Button();
            this.buttonCalculate_FTK = new System.Windows.Forms.Button();
            this.buttonHelp_FTK = new System.Windows.Forms.Button();
            this.toolTipMain_FTK = new System.Windows.Forms.ToolTip(this.components);

            this.groupBoxTask_FTK.SuspendLayout();
            this.groupBoxParams_FTK.SuspendLayout();
            this.groupBoxMatrix_FTK.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewMatrix_FTK)).BeginInit();
            this.groupBoxResult_FTK.SuspendLayout();
            this.SuspendLayout();

            this.groupBoxTask_FTK.Controls.Add(this.labelTaskDescription_FTK);
            this.groupBoxTask_FTK.Location = new System.Drawing.Point(12, 10);
            this.groupBoxTask_FTK.Name = "groupBoxTask_FTK";
            this.groupBoxTask_FTK.Size = new System.Drawing.Size(696, 62);
            this.groupBoxTask_FTK.TabIndex = 0;
            this.groupBoxTask_FTK.TabStop = false;
            this.groupBoxTask_FTK.Text = "Условие (Вариант 12)";

            this.labelTaskDescription_FTK.Location = new System.Drawing.Point(12, 20);
            this.labelTaskDescription_FTK.Name = "labelTaskDescription_FTK";
            this.labelTaskDescription_FTK.Size = new System.Drawing.Size(672, 34);
            this.labelTaskDescription_FTK.TabIndex = 0;
            this.labelTaskDescription_FTK.Text = "Массив N×M (N>1, M>1) заполняется случайными числами [n1; n2], каждый 4-й элемент в строке — сумма трёх предыдущих. Найти количество элементов с нечётными номерами строк от K до L включительно (с нуля) в столбце C.";

            this.groupBoxParams_FTK.Controls.Add(this.textBoxEndIndexL_FTK);
            this.groupBoxParams_FTK.Controls.Add(this.labelEndIndexL_FTK);
            this.groupBoxParams_FTK.Controls.Add(this.textBoxStartIndexK_FTK);
            this.groupBoxParams_FTK.Controls.Add(this.labelStartIndexK_FTK);
            this.groupBoxParams_FTK.Controls.Add(this.textBoxColumnC_FTK);
            this.groupBoxParams_FTK.Controls.Add(this.labelColumnC_FTK);
            this.groupBoxParams_FTK.Controls.Add(this.textBoxRangeEndN2_FTK);
            this.groupBoxParams_FTK.Controls.Add(this.labelRangeEndN2_FTK);
            this.groupBoxParams_FTK.Controls.Add(this.textBoxRangeStartN1_FTK);
            this.groupBoxParams_FTK.Controls.Add(this.labelRangeStartN1_FTK);
            this.groupBoxParams_FTK.Controls.Add(this.textBoxColsM_FTK);
            this.groupBoxParams_FTK.Controls.Add(this.labelColsM_FTK);
            this.groupBoxParams_FTK.Controls.Add(this.textBoxRowsN_FTK);
            this.groupBoxParams_FTK.Controls.Add(this.labelRowsN_FTK);
            this.groupBoxParams_FTK.Location = new System.Drawing.Point(12, 80);
            this.groupBoxParams_FTK.Name = "groupBoxParams_FTK";
            this.groupBoxParams_FTK.Size = new System.Drawing.Size(230, 266);
            this.groupBoxParams_FTK.TabIndex = 1;
            this.groupBoxParams_FTK.TabStop = false;
            this.groupBoxParams_FTK.Text = "Входные параметры";

            this.labelRowsN_FTK.AutoSize = true;
            this.labelRowsN_FTK.Location = new System.Drawing.Point(12, 29);
            this.labelRowsN_FTK.Name = "labelRowsN_FTK";
            this.labelRowsN_FTK.Text = "Строки (N > 1):";
            this.textBoxRowsN_FTK.Location = new System.Drawing.Point(138, 26);
            this.textBoxRowsN_FTK.Name = "textBoxRowsN_FTK";
            this.textBoxRowsN_FTK.Size = new System.Drawing.Size(76, 23);
            this.textBoxRowsN_FTK.TabIndex = 0;
            this.textBoxRowsN_FTK.Text = "5";
            this.toolTipMain_FTK.SetToolTip(this.textBoxRowsN_FTK, "Количество строк матрицы (целое число больше 1)");

            this.labelColsM_FTK.AutoSize = true;
            this.labelColsM_FTK.Location = new System.Drawing.Point(12, 63);
            this.labelColsM_FTK.Name = "labelColsM_FTK";
            this.labelColsM_FTK.Text = "Столбцы (M > 1):";
            this.textBoxColsM_FTK.Location = new System.Drawing.Point(138, 60);
            this.textBoxColsM_FTK.Name = "textBoxColsM_FTK";
            this.textBoxColsM_FTK.Size = new System.Drawing.Size(76, 23);
            this.textBoxColsM_FTK.TabIndex = 1;
            this.textBoxColsM_FTK.Text = "6";
            this.toolTipMain_FTK.SetToolTip(this.textBoxColsM_FTK, "Количество столбцов матрицы (целое число больше 1)");

            this.labelRangeStartN1_FTK.AutoSize = true;
            this.labelRangeStartN1_FTK.Location = new System.Drawing.Point(12, 97);
            this.labelRangeStartN1_FTK.Name = "labelRangeStartN1_FTK";
            this.labelRangeStartN1_FTK.Text = "От (n1):";
            this.textBoxRangeStartN1_FTK.Location = new System.Drawing.Point(138, 94);
            this.textBoxRangeStartN1_FTK.Name = "textBoxRangeStartN1_FTK";
            this.textBoxRangeStartN1_FTK.Size = new System.Drawing.Size(76, 23);
            this.textBoxRangeStartN1_FTK.TabIndex = 2;
            this.textBoxRangeStartN1_FTK.Text = "-5";
            this.toolTipMain_FTK.SetToolTip(this.textBoxRangeStartN1_FTK, "Нижняя граница случайных чисел (n1 < n2)");

            this.labelRangeEndN2_FTK.AutoSize = true;
            this.labelRangeEndN2_FTK.Location = new System.Drawing.Point(12, 131);
            this.labelRangeEndN2_FTK.Name = "labelRangeEndN2_FTK";
            this.labelRangeEndN2_FTK.Text = "До (n2):";
            this.textBoxRangeEndN2_FTK.Location = new System.Drawing.Point(138, 128);
            this.textBoxRangeEndN2_FTK.Name = "textBoxRangeEndN2_FTK";
            this.textBoxRangeEndN2_FTK.Size = new System.Drawing.Size(76, 23);
            this.textBoxRangeEndN2_FTK.TabIndex = 3;
            this.textBoxRangeEndN2_FTK.Text = "10";
            this.toolTipMain_FTK.SetToolTip(this.textBoxRangeEndN2_FTK, "Верхняя граница случайных чисел (включительно)");

            this.labelColumnC_FTK.AutoSize = true;
            this.labelColumnC_FTK.Location = new System.Drawing.Point(12, 165);
            this.labelColumnC_FTK.Name = "labelColumnC_FTK";
            this.labelColumnC_FTK.Text = "Столбец (C):";
            this.textBoxColumnC_FTK.Location = new System.Drawing.Point(138, 162);
            this.textBoxColumnC_FTK.Name = "textBoxColumnC_FTK";
            this.textBoxColumnC_FTK.Size = new System.Drawing.Size(76, 23);
            this.textBoxColumnC_FTK.TabIndex = 4;
            this.textBoxColumnC_FTK.Text = "2";
            this.toolTipMain_FTK.SetToolTip(this.textBoxColumnC_FTK, "Индекс столбца от 0 до M - 1");

            this.labelStartIndexK_FTK.AutoSize = true;
            this.labelStartIndexK_FTK.Location = new System.Drawing.Point(12, 199);
            this.labelStartIndexK_FTK.Name = "labelStartIndexK_FTK";
            this.labelStartIndexK_FTK.Text = "Строка от (K):";
            this.textBoxStartIndexK_FTK.Location = new System.Drawing.Point(138, 196);
            this.textBoxStartIndexK_FTK.Name = "textBoxStartIndexK_FTK";
            this.textBoxStartIndexK_FTK.Size = new System.Drawing.Size(76, 23);
            this.textBoxStartIndexK_FTK.TabIndex = 5;
            this.textBoxStartIndexK_FTK.Text = "0";
            this.toolTipMain_FTK.SetToolTip(this.textBoxStartIndexK_FTK, "Начальный индекс строки (с 0)");

            this.labelEndIndexL_FTK.AutoSize = true;
            this.labelEndIndexL_FTK.Location = new System.Drawing.Point(12, 233);
            this.labelEndIndexL_FTK.Name = "labelEndIndexL_FTK";
            this.labelEndIndexL_FTK.Text = "Строка до (L):";
            this.textBoxEndIndexL_FTK.Location = new System.Drawing.Point(138, 230);
            this.textBoxEndIndexL_FTK.Name = "textBoxEndIndexL_FTK";
            this.textBoxEndIndexL_FTK.Size = new System.Drawing.Size(76, 23);
            this.textBoxEndIndexL_FTK.TabIndex = 6;
            this.textBoxEndIndexL_FTK.Text = "4";
            this.toolTipMain_FTK.SetToolTip(this.textBoxEndIndexL_FTK, "Конечный индекс строки (K <= L < N)");

            this.groupBoxMatrix_FTK.Controls.Add(this.dataGridViewMatrix_FTK);
            this.groupBoxMatrix_FTK.Location = new System.Drawing.Point(254, 80);
            this.groupBoxMatrix_FTK.Name = "groupBoxMatrix_FTK";
            this.groupBoxMatrix_FTK.Size = new System.Drawing.Size(454, 266);
            this.groupBoxMatrix_FTK.TabIndex = 2;
            this.groupBoxMatrix_FTK.TabStop = false;
            this.groupBoxMatrix_FTK.Text = "Матрица";

            this.dataGridViewMatrix_FTK.AllowUserToAddRows = false;
            this.dataGridViewMatrix_FTK.AllowUserToDeleteRows = false;
            this.dataGridViewMatrix_FTK.AllowUserToResizeRows = false;
            this.dataGridViewMatrix_FTK.ColumnHeadersVisible = true;
            this.dataGridViewMatrix_FTK.Location = new System.Drawing.Point(10, 22);
            this.dataGridViewMatrix_FTK.Name = "dataGridViewMatrix_FTK";
            this.dataGridViewMatrix_FTK.ReadOnly = true;
            this.dataGridViewMatrix_FTK.RowHeadersVisible = true;
            this.dataGridViewMatrix_FTK.RowHeadersWidth = 50;
            this.dataGridViewMatrix_FTK.Size = new System.Drawing.Size(434, 234);
            this.dataGridViewMatrix_FTK.TabIndex = 0;

            this.groupBoxResult_FTK.Controls.Add(this.textBoxResult_FTK);
            this.groupBoxResult_FTK.Location = new System.Drawing.Point(12, 354);
            this.groupBoxResult_FTK.Name = "groupBoxResult_FTK";
            this.groupBoxResult_FTK.Size = new System.Drawing.Size(230, 62);
            this.groupBoxResult_FTK.TabIndex = 3;
            this.groupBoxResult_FTK.TabStop = false;
            this.groupBoxResult_FTK.Text = "Результат (количество)";

            this.textBoxResult_FTK.Location = new System.Drawing.Point(12, 24);
            this.textBoxResult_FTK.Name = "textBoxResult_FTK";
            this.textBoxResult_FTK.ReadOnly = true;
            this.textBoxResult_FTK.Size = new System.Drawing.Size(202, 23);
            this.textBoxResult_FTK.TabIndex = 0;

            this.buttonGenerateMatrix_FTK.Location = new System.Drawing.Point(254, 368);
            this.buttonGenerateMatrix_FTK.Name = "buttonGenerateMatrix_FTK";
            this.buttonGenerateMatrix_FTK.Size = new System.Drawing.Size(190, 44);
            this.buttonGenerateMatrix_FTK.TabIndex = 4;
            this.buttonGenerateMatrix_FTK.Text = "Сгенерировать матрицу";
            this.buttonGenerateMatrix_FTK.UseVisualStyleBackColor = true;
            this.toolTipMain_FTK.SetToolTip(this.buttonGenerateMatrix_FTK, "Создать новую случайную матрицу N×M");
            this.buttonGenerateMatrix_FTK.Click += new System.EventHandler(this.buttonGenerateMatrix_FTK_Click);

            this.buttonCalculate_FTK.Location = new System.Drawing.Point(454, 368);
            this.buttonCalculate_FTK.Name = "buttonCalculate_FTK";
            this.buttonCalculate_FTK.Size = new System.Drawing.Size(190, 44);
            this.buttonCalculate_FTK.TabIndex = 5;
            this.buttonCalculate_FTK.Text = "Выполнить расчёт";
            this.buttonCalculate_FTK.UseVisualStyleBackColor = true;
            this.toolTipMain_FTK.SetToolTip(this.buttonCalculate_FTK, "Посчитать элементы с нечётными номерами строк от K до L в столбце C");
            this.buttonCalculate_FTK.Click += new System.EventHandler(this.buttonCalculate_FTK_Click);

            this.buttonHelp_FTK.Location = new System.Drawing.Point(654, 368);
            this.buttonHelp_FTK.Name = "buttonHelp_FTK";
            this.buttonHelp_FTK.Size = new System.Drawing.Size(54, 44);
            this.buttonHelp_FTK.TabIndex = 6;
            this.buttonHelp_FTK.Text = "?";
            this.buttonHelp_FTK.UseVisualStyleBackColor = true;
            this.toolTipMain_FTK.SetToolTip(this.buttonHelp_FTK, "Справка о программе");
            this.buttonHelp_FTK.Click += new System.EventHandler(this.buttonHelp_FTK_Click);

            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(720, 428);
            this.Controls.Add(this.buttonHelp_FTK);
            this.Controls.Add(this.buttonCalculate_FTK);
            this.Controls.Add(this.buttonGenerateMatrix_FTK);
            this.Controls.Add(this.groupBoxResult_FTK);
            this.Controls.Add(this.groupBoxMatrix_FTK);
            this.Controls.Add(this.groupBoxParams_FTK);
            this.Controls.Add(this.groupBoxTask_FTK);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "FormMain_FTK";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Спринт ревью 6 | Вариант 12 | Фрезе Т. К. | ИБКСб-26-1";

            this.groupBoxTask_FTK.ResumeLayout(false);
            this.groupBoxParams_FTK.ResumeLayout(false);
            this.groupBoxParams_FTK.PerformLayout();
            this.groupBoxMatrix_FTK.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewMatrix_FTK)).EndInit();
            this.groupBoxResult_FTK.ResumeLayout(false);
            this.groupBoxResult_FTK.PerformLayout();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.GroupBox groupBoxTask_FTK;
        private System.Windows.Forms.Label labelTaskDescription_FTK;
        private System.Windows.Forms.GroupBox groupBoxParams_FTK;
        private System.Windows.Forms.Label labelRowsN_FTK;
        private System.Windows.Forms.TextBox textBoxRowsN_FTK;
        private System.Windows.Forms.Label labelColsM_FTK;
        private System.Windows.Forms.TextBox textBoxColsM_FTK;
        private System.Windows.Forms.Label labelRangeStartN1_FTK;
        private System.Windows.Forms.TextBox textBoxRangeStartN1_FTK;
        private System.Windows.Forms.Label labelRangeEndN2_FTK;
        private System.Windows.Forms.TextBox textBoxRangeEndN2_FTK;
        private System.Windows.Forms.Label labelColumnC_FTK;
        private System.Windows.Forms.TextBox textBoxColumnC_FTK;
        private System.Windows.Forms.Label labelStartIndexK_FTK;
        private System.Windows.Forms.TextBox textBoxStartIndexK_FTK;
        private System.Windows.Forms.Label labelEndIndexL_FTK;
        private System.Windows.Forms.TextBox textBoxEndIndexL_FTK;
        private System.Windows.Forms.GroupBox groupBoxMatrix_FTK;
        private System.Windows.Forms.DataGridView dataGridViewMatrix_FTK;
        private System.Windows.Forms.GroupBox groupBoxResult_FTK;
        private System.Windows.Forms.TextBox textBoxResult_FTK;
        private System.Windows.Forms.Button buttonGenerateMatrix_FTK;
        private System.Windows.Forms.Button buttonCalculate_FTK;
        private System.Windows.Forms.Button buttonHelp_FTK;
        private System.Windows.Forms.ToolTip toolTipMain_FTK;
    }
}