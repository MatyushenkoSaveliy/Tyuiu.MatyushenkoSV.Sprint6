namespace Tyuiu.MatyushenkoSV.Sprint6.Task5.V23;

partial class FormMain
{
    private void InitializeComponent()
    {
        groupBoxCondition_MSV = new GroupBox();
        labelCondition_MSV = new Label();
        groupBoxResult_MSV = new GroupBox();
        dataGridViewResult_MSV = new DataGridView();
        columnNumber_MSV = new DataGridViewTextBoxColumn();
        columnValue_MSV = new DataGridViewTextBoxColumn();
        groupBoxGraph_MSV = new GroupBox();
        panelGraph_MSV = new Panel();
        buttonHelp_MSV = new Button();
        buttonDone_MSV = new Button();
        labelStatus_MSV = new Label();
        groupBoxCondition_MSV.SuspendLayout();
        groupBoxResult_MSV.SuspendLayout();
        groupBoxGraph_MSV.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dataGridViewResult_MSV).BeginInit();
        SuspendLayout();

        // groupBoxCondition_MSV
        groupBoxCondition_MSV.Name = "groupBoxCondition_MSV";
        groupBoxCondition_MSV.Controls.Add(labelCondition_MSV);
        groupBoxCondition_MSV.Location = new Point(12, 12);
        groupBoxCondition_MSV.Size = new Size(306, 115);
        groupBoxCondition_MSV.Text = "Условие";

        // labelCondition_MSV
        labelCondition_MSV.Name = "labelCondition_MSV";
        labelCondition_MSV.Location = new Point(12, 24);
        labelCondition_MSV.Size = new Size(282, 80);
        labelCondition_MSV.Text = "Откройте InPutDataFileTask5V23.txt. Вывести в таблицу все числа меньше нуля, округлить до трёх знаков и построить диаграмму.";

        // groupBoxResult_MSV
        groupBoxResult_MSV.Name = "groupBoxResult_MSV";
        groupBoxResult_MSV.Controls.Add(dataGridViewResult_MSV);
        groupBoxResult_MSV.Location = new Point(12, 139);
        groupBoxResult_MSV.Size = new Size(306, 289);
        groupBoxResult_MSV.Text = "Вывод данных";

        // dataGridViewResult_MSV
        dataGridViewResult_MSV.Name = "dataGridViewResult_MSV";
        dataGridViewResult_MSV.Location = new Point(12, 24);
        dataGridViewResult_MSV.Size = new Size(282, 253);
        dataGridViewResult_MSV.ReadOnly = true;
        dataGridViewResult_MSV.AllowUserToAddRows = false;
        dataGridViewResult_MSV.AllowUserToDeleteRows = false;
        dataGridViewResult_MSV.RowHeadersVisible = false;
        dataGridViewResult_MSV.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dataGridViewResult_MSV.Columns.AddRange(columnNumber_MSV, columnValue_MSV);
        columnNumber_MSV.Name = "columnNumber_MSV";
        columnNumber_MSV.HeaderText = "№";
        columnNumber_MSV.SortMode = DataGridViewColumnSortMode.NotSortable;
        columnValue_MSV.Name = "columnValue_MSV";
        columnValue_MSV.HeaderText = "Значение";
        columnValue_MSV.SortMode = DataGridViewColumnSortMode.NotSortable;
        columnValue_MSV.DefaultCellStyle = new DataGridViewCellStyle { Format = "F3" };

        // groupBoxGraph_MSV
        groupBoxGraph_MSV.Name = "groupBoxGraph_MSV";
        groupBoxGraph_MSV.Controls.Add(panelGraph_MSV);
        groupBoxGraph_MSV.Location = new Point(330, 12);
        groupBoxGraph_MSV.Size = new Size(546, 416);
        groupBoxGraph_MSV.Text = "Диаграмма отрицательных чисел";

        // panelGraph_MSV
        panelGraph_MSV.Name = "panelGraph_MSV";
        panelGraph_MSV.BackColor = Color.White;
        panelGraph_MSV.Location = new Point(12, 24);
        panelGraph_MSV.Size = new Size(522, 380);
        panelGraph_MSV.Paint += GraphPaint;

        // buttonHelp_MSV
        buttonHelp_MSV.Name = "buttonHelp_MSV";
        buttonHelp_MSV.AccessibleName = "Справка";
        buttonHelp_MSV.Location = new Point(12, 440);
        buttonHelp_MSV.Size = new Size(40, 32);
        buttonHelp_MSV.TabIndex = 0;
        buttonHelp_MSV.Text = "?";
        buttonHelp_MSV.Click += HelpClick;
        buttonHelp_MSV.UseVisualStyleBackColor = true;

        // buttonDone_MSV
        buttonDone_MSV.Name = "buttonDone_MSV";
        buttonDone_MSV.Location = new Point(704, 440);
        buttonDone_MSV.Size = new Size(172, 32);
        buttonDone_MSV.TabIndex = 1;
        buttonDone_MSV.Text = "Открыть файл…";
        buttonDone_MSV.Click += OpenClick;
        buttonDone_MSV.UseVisualStyleBackColor = true;

        // labelStatus_MSV
        labelStatus_MSV.Name = "labelStatus_MSV";
        labelStatus_MSV.Location = new Point(65, 448);
        labelStatus_MSV.Size = new Size(590, 23);
        labelStatus_MSV.Text = "Откройте файл со списком чисел";

        // FormMain
        AcceptButton = buttonDone_MSV;
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(888, 484);
        Controls.Add(groupBoxCondition_MSV);
        Controls.Add(groupBoxResult_MSV);
        Controls.Add(groupBoxGraph_MSV);
        Controls.Add(buttonHelp_MSV);
        Controls.Add(buttonDone_MSV);
        Controls.Add(labelStatus_MSV);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        Name = "FormMain";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Спринт 6 | Таск 5 | Вариант 23 | Матюшенко С. В.";
        groupBoxCondition_MSV.ResumeLayout(false);
        groupBoxResult_MSV.ResumeLayout(false);
        groupBoxResult_MSV.PerformLayout();
        groupBoxGraph_MSV.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)dataGridViewResult_MSV).EndInit();
        ResumeLayout(false);
    }

    private GroupBox groupBoxCondition_MSV;
    private Label labelCondition_MSV;
    private GroupBox groupBoxResult_MSV;
    private DataGridView dataGridViewResult_MSV;
    private DataGridViewTextBoxColumn columnNumber_MSV;
    private DataGridViewTextBoxColumn columnValue_MSV;
    private GroupBox groupBoxGraph_MSV;
    private Panel panelGraph_MSV;
    private Button buttonHelp_MSV;
    private Button buttonDone_MSV;
    private Label labelStatus_MSV;
}
