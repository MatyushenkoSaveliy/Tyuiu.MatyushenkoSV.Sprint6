namespace Tyuiu.MatyushenkoSV.Sprint6.Task7.V14;

partial class FormMain
{
    private void InitializeComponent()
    {
        groupCondition = new GroupBox();
        labelCondition = new Label();
        groupInput = new GroupBox();
        groupOutput = new GroupBox();
        dataGridViewIn = new DataGridView();
        dataGridViewOut = new DataGridView();
        buttonHelp = new Button();
        buttonOpen = new Button();
        groupCondition.SuspendLayout();
        groupInput.SuspendLayout();
        groupOutput.SuspendLayout();
        buttonSave = new Button();
        ((System.ComponentModel.ISupportInitialize)dataGridViewIn).BeginInit();
        ((System.ComponentModel.ISupportInitialize)dataGridViewOut).BeginInit();
        SuspendLayout();

        groupCondition.Name = "groupCondition";
        groupCondition.Controls.Add(labelCondition);
        groupCondition.Location = new Point(12, 12);
        groupCondition.Size = new Size(836, 65);
        groupCondition.Text = "Условие";

        labelCondition.Name = "labelCondition";
        labelCondition.Location = new Point(12, 25);
        labelCondition.AutoSize = true;
        labelCondition.Text = "Заменить чётные числа во второй строке матрицы на 44 и сохранить результат в CSV.";

        groupInput.Name = "groupInput";
        groupInput.Controls.Add(dataGridViewIn);
        groupInput.Location = new Point(12, 89);
        groupInput.Size = new Size(412, 270);
        groupInput.Text = "Исходная матрица";

        groupOutput.Name = "groupOutput";
        groupOutput.Controls.Add(dataGridViewOut);
        groupOutput.Location = new Point(436, 89);
        groupOutput.Size = new Size(412, 270);
        groupOutput.Text = "Результат";

        dataGridViewIn.Name = "dataGridViewIn";
        dataGridViewIn.Location = new Point(12, 24);
        dataGridViewIn.Size = new Size(388, 234);
        dataGridViewIn.ReadOnly = true;

        dataGridViewOut.Name = "dataGridViewOut";
        dataGridViewOut.Location = new Point(12, 24);
        dataGridViewOut.Size = new Size(388, 234);
        dataGridViewOut.ReadOnly = true;

        buttonHelp.Name = "buttonHelp";
        buttonHelp.Location = new Point(12, 371);
        buttonHelp.Size = new Size(40, 32);
        buttonHelp.Text = "?";
        buttonHelp.AccessibleName = "Справка";
        buttonHelp.Click += HelpClick;

        buttonOpen.Name = "buttonOpen";
        buttonOpen.Location = new Point(486, 371);
        buttonOpen.Size = new Size(168, 32);
        buttonOpen.Text = "Открыть файл…";
        buttonOpen.Click += OpenClick;

        dataGridViewIn.AllowUserToAddRows = false;
        dataGridViewIn.AllowUserToDeleteRows = false;
        dataGridViewIn.ColumnHeadersVisible = false;
        dataGridViewIn.RowHeadersVisible = false;
        dataGridViewIn.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dataGridViewOut.AllowUserToAddRows = false;
        dataGridViewOut.AllowUserToDeleteRows = false;
        dataGridViewOut.ColumnHeadersVisible = false;
        dataGridViewOut.RowHeadersVisible = false;
        dataGridViewOut.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        buttonSave.Name = "buttonSave";
        buttonSave.Location = new Point(680, 371);
        buttonSave.Size = new Size(168, 32);
        buttonSave.Text = "Сохранить…";
        buttonSave.Enabled = false;
        buttonSave.Click += SaveClick;
        Controls.Add(buttonSave);
        AcceptButton = buttonOpen;
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(860, 415);
        Controls.Add(groupCondition);
        Controls.Add(groupInput);
        Controls.Add(groupOutput);
        Controls.Add(buttonHelp);
        Controls.Add(buttonOpen);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        Name = "FormMain";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Спринт 6 | Таск 7 | Вариант 14 | Матюшенко С. В.";
        groupCondition.ResumeLayout(false);
        groupCondition.PerformLayout();
        groupInput.ResumeLayout(false);
        groupInput.PerformLayout();
        groupOutput.ResumeLayout(false);
        groupOutput.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)dataGridViewIn).EndInit();
        ((System.ComponentModel.ISupportInitialize)dataGridViewOut).EndInit();
        ResumeLayout(false);
    }

    private GroupBox groupCondition;
    private Label labelCondition;
    private GroupBox groupInput;
    private GroupBox groupOutput;
    private DataGridView dataGridViewIn;
    private DataGridView dataGridViewOut;
    private Button buttonHelp;
    private Button buttonOpen;
    private Button buttonSave;
}
