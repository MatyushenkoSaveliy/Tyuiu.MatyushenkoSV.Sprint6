namespace Tyuiu.MatyushenkoSV.Sprint6.Task1.V12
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
            textBoxStopStep_MSV = new TextBox();
            textBoxStartStep_MSV = new TextBox();
            label2 = new Label();
            label1 = new Label();
            groupBox3 = new GroupBox();
            textBoxResult_MSV = new TextBox();
            buttonDone_MSV = new Button();
            buttonHelp_MSV = new Button();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            groupBox2.SuspendLayout();
            groupBox3.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(textBox1);
            groupBox1.Location = new Point(5, 11);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(978, 114);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Условие";
            // 
            // textBox1
            // 
            textBox1.Location = new Point(7, 23);
            textBox1.Multiline = true;
            textBox1.Name = "textBox1";
            textBox1.ReadOnly = true;
            textBox1.Size = new Size(381, 73);
            textBox1.TabIndex = 1;
            textBox1.Text = "Написать программу, которая выводит таблицу значений функции F(x) на диапазоне [-5; 5] с шагом 1. При делении на ноль вернуть 0. Округлить до двух знаков.";
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(399, 6);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(357, 113);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 2;
            pictureBox1.TabStop = false;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(textBoxStopStep_MSV);
            groupBox2.Controls.Add(textBoxStartStep_MSV);
            groupBox2.Controls.Add(label2);
            groupBox2.Controls.Add(label1);
            groupBox2.Location = new Point(12, 131);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(260, 107);
            groupBox2.TabIndex = 1;
            groupBox2.TabStop = false;
            groupBox2.Text = "Ввод данных";
            // 
            // textBoxStopStep_MSV
            // 
            textBoxStopStep_MSV.Location = new Point(143, 62);
            textBoxStopStep_MSV.Name = "textBoxStopStep_MSV";
            textBoxStopStep_MSV.Size = new Size(85, 22);
            textBoxStopStep_MSV.TabIndex = 3;
            textBoxStopStep_MSV.Text = "5";
            // 
            // textBoxStartStep_MSV
            // 
            textBoxStartStep_MSV.Location = new Point(11, 62);
            textBoxStartStep_MSV.Name = "textBoxStartStep_MSV";
            textBoxStartStep_MSV.Size = new Size(77, 22);
            textBoxStartStep_MSV.TabIndex = 2;
            textBoxStartStep_MSV.Text = "-5";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(143, 32);
            label2.Name = "label2";
            label2.Size = new Size(95, 16);
            label2.TabIndex = 1;
            label2.Text = "Конец шага:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(7, 32);
            label1.Name = "label1";
            label1.Size = new Size(95, 16);
            label1.TabIndex = 0;
            label1.Text = "Старт шага:";
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(textBoxResult_MSV);
            groupBox3.Location = new Point(399, 131);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(361, 236);
            groupBox3.TabIndex = 2;
            groupBox3.TabStop = false;
            groupBox3.Text = "Результат:";
            // 
            // textBoxResult_MSV
            // 
            textBoxResult_MSV.Font = new Font("Consolas", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 204);
            textBoxResult_MSV.Location = new Point(6, 23);
            textBoxResult_MSV.Multiline = true;
            textBoxResult_MSV.Name = "textBoxResult_MSV";
            textBoxResult_MSV.ReadOnly = true;
            textBoxResult_MSV.ScrollBars = ScrollBars.Vertical;
            textBoxResult_MSV.Size = new Size(349, 198);
            textBoxResult_MSV.TabIndex = 0;
            // 
            // buttonDone_MSV
            // 
            buttonDone_MSV.BackColor = Color.Green;
            buttonDone_MSV.Location = new Point(19, 277);
            buttonDone_MSV.Name = "buttonDone_MSV";
            buttonDone_MSV.Size = new Size(102, 75);
            buttonDone_MSV.TabIndex = 3;
            buttonDone_MSV.Text = "Выполнить";
            buttonDone_MSV.UseVisualStyleBackColor = false;
            // 
            // buttonHelp_MSV
            // 
            buttonHelp_MSV.BackColor = Color.DodgerBlue;
            buttonHelp_MSV.ForeColor = SystemColors.ControlText;
            buttonHelp_MSV.Location = new Point(155, 277);
            buttonHelp_MSV.Name = "buttonHelp_MSV";
            buttonHelp_MSV.Size = new Size(96, 75);
            buttonHelp_MSV.TabIndex = 4;
            buttonHelp_MSV.Text = "Справка";
            buttonHelp_MSV.UseVisualStyleBackColor = false;
            buttonHelp_MSV.Click += buttonHelp_MSV_Click;
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(8F, 16F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(768, 375);
            Controls.Add(pictureBox1);
            Controls.Add(buttonHelp_MSV);
            Controls.Add(buttonDone_MSV);
            Controls.Add(groupBox3);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Font = new Font("Courier New", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 204);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "FormMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Спринт 6 | Таск 1 | Вариант 12 | Матюшенко С. В.";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private TextBox textBox1;
        private PictureBox pictureBox1;
        private GroupBox groupBox2;
        private TextBox textBoxStopStep_MSV;
        private TextBox textBoxStartStep_MSV;
        private Label label2;
        private Label label1;
        private GroupBox groupBox3;
        private TextBox textBoxResult_MSV;
        private Button buttonDone_MSV;
        private Button buttonHelp_MSV;
    }
}
