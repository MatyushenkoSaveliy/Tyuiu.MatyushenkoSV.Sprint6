namespace Tyuiu.MatyushenkoSV.Sprint6.Task0.V29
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
            pictureBox1 = new PictureBox();
            textBox1 = new TextBox();
            groupBox2 = new GroupBox();
            textBoxVarX_MSV = new TextBox();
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
            groupBox1.Controls.Add(pictureBox1);
            groupBox1.Location = new Point(12, 12);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(776, 74);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Условие";
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(113, 18);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(99, 56);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 1;
            pictureBox1.TabStop = false;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(12, 92);
            textBox1.Multiline = true;
            textBox1.Name = "textBox1";
            textBox1.ReadOnly = true;
            textBox1.Size = new Size(776, 24);
            textBox1.TabIndex = 0;
            textBox1.Text = "Дано выражение вычислить его значение при x = 3, результат вывести в TextBox. Округлить до трёх знаков после запятой.";
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(textBoxVarX_MSV);
            groupBox2.Controls.Add(label1);
            groupBox2.Location = new Point(12, 132);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(200, 100);
            groupBox2.TabIndex = 1;
            groupBox2.TabStop = false;
            groupBox2.Text = "Ввод данных";
            // 
            // textBoxVarX_MSV
            // 
            textBoxVarX_MSV.Location = new Point(11, 45);
            textBoxVarX_MSV.Name = "textBoxVarX_MSV";
            textBoxVarX_MSV.Size = new Size(100, 23);
            textBoxVarX_MSV.TabIndex = 1;
            textBoxVarX_MSV.Text = "3";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(6, 19);
            label1.Name = "label1";
            label1.Size = new Size(89, 15);
            label1.TabIndex = 0;
            label1.Text = "Переменная X:";
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(textBoxResult_MSV);
            groupBox3.Location = new Point(230, 132);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(161, 100);
            groupBox3.TabIndex = 2;
            groupBox3.TabStop = false;
            groupBox3.Text = "Результат";
            // 
            // textBoxResult_MSV
            // 
            textBoxResult_MSV.Location = new Point(6, 45);
            textBoxResult_MSV.Name = "textBoxResult_MSV";
            textBoxResult_MSV.ReadOnly = true;
            textBoxResult_MSV.Size = new Size(100, 23);
            textBoxResult_MSV.TabIndex = 0;
            // 
            // buttonDone_MSV
            // 
            buttonDone_MSV.Location = new Point(57, 315);
            buttonDone_MSV.Name = "buttonDone_MSV";
            buttonDone_MSV.Size = new Size(95, 23);
            buttonDone_MSV.TabIndex = 3;
            buttonDone_MSV.Text = "Выполнить";
            buttonDone_MSV.UseVisualStyleBackColor = true;
            buttonDone_MSV.Click += buttonDone_MSV_Click;
            // 
            // buttonHelp_MSV
            // 
            buttonHelp_MSV.Location = new Point(271, 315);
            buttonHelp_MSV.Name = "buttonHelp_MSV";
            buttonHelp_MSV.Size = new Size(75, 23);
            buttonHelp_MSV.TabIndex = 4;
            buttonHelp_MSV.Text = "?";
            buttonHelp_MSV.UseVisualStyleBackColor = true;
            buttonHelp_MSV.Click += buttonHelp_MSV_Click;
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(buttonHelp_MSV);
            Controls.Add(buttonDone_MSV);
            Controls.Add(groupBox3);
            Controls.Add(groupBox2);
            Controls.Add(textBox1);
            Controls.Add(groupBox1);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "FormMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Спринт 6 | Таск 0 | Вариант 29 | Матюшенко С. В.";
            groupBox1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox groupBox1;
        private TextBox textBox1;
        private PictureBox pictureBox1;
        private GroupBox groupBox2;
        private TextBox textBoxVarX_MSV;
        private Label label1;
        private GroupBox groupBox3;
        private TextBox textBoxResult_MSV;
        private Button buttonDone_MSV;
        private Button buttonHelp_MSV;
    }
}
