namespace Tyuiu.MatyushenkoSV.Sprint6.Task4.V4;

partial class FormMain
{
    private void InitializeComponent()
    {
        groupBoxCondition_MSV = new GroupBox();
        labelCondition_MSV = new Label();
        groupBoxResult_MSV = new GroupBox();
        textBoxResult_MSV = new TextBox();
        groupBoxGraph_MSV = new GroupBox();
        panelGraph_MSV = new Panel();
        buttonHelp_MSV = new Button();
        buttonDone_MSV = new Button();
        buttonSave_MSV = new Button();
        groupBoxCondition_MSV.SuspendLayout();
        groupBoxResult_MSV.SuspendLayout();
        groupBoxGraph_MSV.SuspendLayout();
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
        labelCondition_MSV.Text = "F(x) = (2x + 6) / (cos(x) + x) − 3\r\nДиапазон [−5; 5], шаг 1. При делении на ноль вернуть 0. Округление до двух знаков.";

        // groupBoxResult_MSV
        groupBoxResult_MSV.Name = "groupBoxResult_MSV";
        groupBoxResult_MSV.Controls.Add(textBoxResult_MSV);
        groupBoxResult_MSV.Location = new Point(12, 139);
        groupBoxResult_MSV.Size = new Size(306, 289);
        groupBoxResult_MSV.Text = "Вывод данных";

        // textBoxResult_MSV
        textBoxResult_MSV.Name = "textBoxResult_MSV";
        textBoxResult_MSV.Font = new Font("Consolas", 10F);
        textBoxResult_MSV.Location = new Point(12, 24);
        textBoxResult_MSV.Size = new Size(282, 253);
        textBoxResult_MSV.Multiline = true;
        textBoxResult_MSV.ReadOnly = true;
        textBoxResult_MSV.ScrollBars = ScrollBars.Vertical;
        textBoxResult_MSV.WordWrap = false;

        // groupBoxGraph_MSV
        groupBoxGraph_MSV.Name = "groupBoxGraph_MSV";
        groupBoxGraph_MSV.Controls.Add(panelGraph_MSV);
        groupBoxGraph_MSV.Location = new Point(330, 12);
        groupBoxGraph_MSV.Size = new Size(546, 416);
        groupBoxGraph_MSV.Text = "График функции F(x)";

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
        buttonDone_MSV.Location = new Point(597, 440);
        buttonDone_MSV.Size = new Size(122, 32);
        buttonDone_MSV.TabIndex = 1;
        buttonDone_MSV.Text = "Выполнить";
        buttonDone_MSV.Click += CalculateClick;
        buttonDone_MSV.UseVisualStyleBackColor = true;

        // buttonSave_MSV
        buttonSave_MSV.Name = "buttonSave_MSV";
        buttonSave_MSV.Enabled = false;
        buttonSave_MSV.Location = new Point(731, 440);
        buttonSave_MSV.Size = new Size(145, 32);
        buttonSave_MSV.TabIndex = 2;
        buttonSave_MSV.Text = "Сохранить в файл";
        buttonSave_MSV.Click += SaveClick;
        buttonSave_MSV.UseVisualStyleBackColor = true;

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
        Controls.Add(buttonSave_MSV);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        Name = "FormMain";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Спринт 6 | Таск 4 | Вариант 4 | Матюшенко С. В.";
        groupBoxCondition_MSV.ResumeLayout(false);
        groupBoxResult_MSV.ResumeLayout(false);
        groupBoxResult_MSV.PerformLayout();
        groupBoxGraph_MSV.ResumeLayout(false);
        ResumeLayout(false);
    }

    private GroupBox groupBoxCondition_MSV;
    private Label labelCondition_MSV;
    private GroupBox groupBoxResult_MSV;
    private TextBox textBoxResult_MSV;
    private GroupBox groupBoxGraph_MSV;
    private Panel panelGraph_MSV;
    private Button buttonHelp_MSV;
    private Button buttonDone_MSV;
    private Button buttonSave_MSV;
}
