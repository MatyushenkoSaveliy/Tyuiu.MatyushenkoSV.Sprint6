namespace Tyuiu.MatyushenkoSV.Sprint6.Task2.V18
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormMain));
            groupBox1 = new GroupBox();
            textBox1 = new TextBox();
            pictureBox1 = new PictureBox();
            groupBox2 = new GroupBox();
            label1 = new Label();
            textBoxStartStep_MSV = new TextBox();
            label2 = new Label();
            textBoxStopStep_MSV = new TextBox();
            buttonHelp_MSV = new Button();
            buttonDone_MSV = new Button();
            groupBox3 = new GroupBox();
            dataGridViewFunction_MSV = new DataGridView();
            Column1 = new DataGridViewTextBoxColumn();
            Column2 = new DataGridViewTextBoxColumn();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            groupBox2.SuspendLayout();
            groupBox3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewFunction_MSV).BeginInit();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(pictureBox1);
            groupBox1.Controls.Add(textBox1);
            groupBox1.Location = new Point(12, 12);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(776, 129);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Условие";
            // 
            // textBox1
            // 
            textBox1.Location = new Point(10, 30);
            textBox1.Multiline = true;
            textBox1.Name = "textBox1";
            textBox1.ReadOnly = true;
            textBox1.Size = new Size(421, 88);
            textBox1.TabIndex = 0;
            textBox1.Text = "Написать программу, которая выводит таблицу значений функции F(x) на диапазоне [-5; 5] с шагом 1. При делении на ноль вернуть 0. Значения занести в DataGridView и округлить до двух знаков.";
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(437, 30);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(333, 50);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 1;
            pictureBox1.TabStop = false;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(textBoxStopStep_MSV);
            groupBox2.Controls.Add(label2);
            groupBox2.Controls.Add(textBoxStartStep_MSV);
            groupBox2.Controls.Add(label1);
            groupBox2.Location = new Point(22, 147);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(421, 199);
            groupBox2.TabIndex = 1;
            groupBox2.TabStop = false;
            groupBox2.Text = "Ввод данных";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(15, 33);
            label1.Name = "label1";
            label1.Size = new Size(72, 15);
            label1.TabIndex = 0;
            label1.Text = "Старт шага:";
            // 
            // textBoxStartStep_MSV
            // 
            textBoxStartStep_MSV.Location = new Point(17, 62);
            textBoxStartStep_MSV.Name = "textBoxStartStep_MSV";
            textBoxStartStep_MSV.Size = new Size(82, 23);
            textBoxStartStep_MSV.TabIndex = 1;
            textBoxStartStep_MSV.Text = "-5";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(133, 35);
            label2.Name = "label2";
            label2.Size = new Size(75, 15);
            label2.TabIndex = 2;
            label2.Text = "Конец шага:";
            // 
            // textBoxStopStep_MSV
            // 
            textBoxStopStep_MSV.Location = new Point(133, 62);
            textBoxStopStep_MSV.Name = "textBoxStopStep_MSV";
            textBoxStopStep_MSV.Size = new Size(100, 23);
            textBoxStopStep_MSV.TabIndex = 3;
            textBoxStopStep_MSV.Text = "5";
            // 
            // buttonHelp_MSV
            // 
            buttonHelp_MSV.BackColor = Color.DodgerBlue;
            buttonHelp_MSV.Location = new Point(22, 353);
            buttonHelp_MSV.Name = "buttonHelp_MSV";
            buttonHelp_MSV.Size = new Size(109, 66);
            buttonHelp_MSV.TabIndex = 2;
            buttonHelp_MSV.Text = "Справка";
            buttonHelp_MSV.UseVisualStyleBackColor = false;
            // 
            // buttonDone_MSV
            // 
            buttonDone_MSV.BackColor = Color.Green;
            buttonDone_MSV.Location = new Point(146, 353);
            buttonDone_MSV.Name = "buttonDone_MSV";
            buttonDone_MSV.Size = new Size(109, 66);
            buttonDone_MSV.TabIndex = 3;
            buttonDone_MSV.Text = "Выполнить";
            buttonDone_MSV.UseVisualStyleBackColor = false;
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(dataGridViewFunction_MSV);
            groupBox3.Location = new Point(465, 147);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(317, 291);
            groupBox3.TabIndex = 4;
            groupBox3.TabStop = false;
            groupBox3.Text = "Вывод данных";
            // 
            // dataGridViewFunction_MSV
            // 
            dataGridViewFunction_MSV.AllowUserToAddRows = false;
            dataGridViewFunction_MSV.AllowUserToResizeRows = false;
            dataGridViewFunction_MSV.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewFunction_MSV.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewFunction_MSV.Columns.AddRange(new DataGridViewColumn[] { Column1, Column2 });
            dataGridViewFunction_MSV.Location = new Point(22, 22);
            dataGridViewFunction_MSV.Name = "dataGridViewFunction_MSV";
            dataGridViewFunction_MSV.ReadOnly = true;
            dataGridViewFunction_MSV.Size = new Size(219, 249);
            dataGridViewFunction_MSV.TabIndex = 0;
            // 
            // Column1
            // 
            Column1.HeaderText = "X";
            Column1.Name = "Column1";
            Column1.ReadOnly = true;
            // 
            // Column2
            // 
            Column2.HeaderText = "f(x)";
            Column2.Name = "Column2";
            Column2.ReadOnly = true;
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(groupBox3);
            Controls.Add(buttonDone_MSV);
            Controls.Add(buttonHelp_MSV);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "FormMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Спринт 6 | Таск 2 | Вариант 18 | Матюшенко С. В.";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            groupBox3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridViewFunction_MSV).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private TextBox textBox1;
        private PictureBox pictureBox1;
        private GroupBox groupBox2;
        private TextBox textBoxStopStep_MSV;
        private Label label2;
        private TextBox textBoxStartStep_MSV;
        private Label label1;
        private Button buttonHelp_MSV;
        private Button buttonDone_MSV;
        private GroupBox groupBox3;
        private DataGridView dataGridViewFunction_MSV;
        private DataGridViewTextBoxColumn Column1;
        private DataGridViewTextBoxColumn Column2;
    }
}
