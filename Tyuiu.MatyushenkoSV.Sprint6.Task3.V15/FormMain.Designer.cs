namespace Tyuiu.MatyushenkoSV.Sprint6.Task3.V15
{
    partial class FormMain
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

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            groupBox1 = new GroupBox();
            textBox1 = new TextBox();
            dataGridViewMatrix_MSV = new DataGridView();
            groupBox2 = new GroupBox();
            dataGridViewResult_MSV = new DataGridView();
            buttonHelp_MSV = new Button();
            buttonDone_MSV = new Button();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewMatrix_MSV).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewResult_MSV).BeginInit();
            SuspendLayout();

            // groupBox1
            groupBox1.Name = "groupBox1";
            groupBox1.Controls.Add(textBox1);
            groupBox1.Controls.Add(dataGridViewMatrix_MSV);
            groupBox1.Location = new Point(12, 12);
            groupBox1.Size = new Size(478, 208);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Условие";

            // textBox1
            textBox1.Name = "textBox1";
            textBox1.BorderStyle = BorderStyle.None;
            textBox1.Location = new Point(12, 24);
            textBox1.Multiline = true;
            textBox1.ReadOnly = true;
            textBox1.Size = new Size(215, 160);
            textBox1.TabStop = false;
            textBox1.Text = "Дана матрица 5 × 5. Отсортировать элементы третьего столбца по возрастанию. Результат вывести в таблицу.";

            // dataGridViewMatrix_MSV
            dataGridViewMatrix_MSV.Name = "dataGridViewMatrix_MSV";
            dataGridViewMatrix_MSV.AllowUserToAddRows = false;
            dataGridViewMatrix_MSV.AllowUserToDeleteRows = false;
            dataGridViewMatrix_MSV.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewMatrix_MSV.ColumnHeadersVisible = false;
            dataGridViewMatrix_MSV.Location = new Point(240, 24);
            dataGridViewMatrix_MSV.ReadOnly = true;
            dataGridViewMatrix_MSV.RowHeadersVisible = false;
            dataGridViewMatrix_MSV.Size = new Size(226, 172);
            dataGridViewMatrix_MSV.TabIndex = 1;

            // groupBox2
            groupBox2.Name = "groupBox2";
            groupBox2.Controls.Add(dataGridViewResult_MSV);
            groupBox2.Location = new Point(502, 12);
            groupBox2.Size = new Size(286, 208);
            groupBox2.TabIndex = 1;
            groupBox2.TabStop = false;
            groupBox2.Text = "Вывод данных";

            // dataGridViewResult_MSV
            dataGridViewResult_MSV.Name = "dataGridViewResult_MSV";
            dataGridViewResult_MSV.AllowUserToAddRows = false;
            dataGridViewResult_MSV.AllowUserToDeleteRows = false;
            dataGridViewResult_MSV.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewResult_MSV.ColumnHeadersVisible = false;
            dataGridViewResult_MSV.Location = new Point(12, 24);
            dataGridViewResult_MSV.ReadOnly = true;
            dataGridViewResult_MSV.RowHeadersVisible = false;
            dataGridViewResult_MSV.Size = new Size(262, 172);
            dataGridViewResult_MSV.TabIndex = 1;

            // buttonHelp_MSV
            buttonHelp_MSV.Name = "buttonHelp_MSV";
            buttonHelp_MSV.AccessibleName = "Справка";
            buttonHelp_MSV.Location = new Point(502, 232);
            buttonHelp_MSV.Size = new Size(36, 30);
            buttonHelp_MSV.TabIndex = 2;
            buttonHelp_MSV.Text = "?";
            buttonHelp_MSV.UseVisualStyleBackColor = true;
            buttonHelp_MSV.Click += buttonHelp_MSV_Click;

            // buttonDone_MSV
            buttonDone_MSV.Name = "buttonDone_MSV";
            buttonDone_MSV.Location = new Point(662, 232);
            buttonDone_MSV.Size = new Size(126, 30);
            buttonDone_MSV.TabIndex = 3;
            buttonDone_MSV.Text = "Выполнить";
            buttonDone_MSV.UseVisualStyleBackColor = true;
            buttonDone_MSV.Click += buttonDone_MSV_Click;

            // FormMain
            AcceptButton = buttonDone_MSV;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 275);
            Controls.Add(groupBox1);
            Controls.Add(groupBox2);
            Controls.Add(buttonHelp_MSV);
            Controls.Add(buttonDone_MSV);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "FormMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Спринт 6 | Таск 3 | Вариант 15 | Матюшенко С. В.";
            Load += FormMain_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridViewMatrix_MSV).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewResult_MSV).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private TextBox textBox1;
        private DataGridView dataGridViewMatrix_MSV;
        private GroupBox groupBox2;
        private DataGridView dataGridViewResult_MSV;
        private Button buttonHelp_MSV;
        private Button buttonDone_MSV;
    }
}
