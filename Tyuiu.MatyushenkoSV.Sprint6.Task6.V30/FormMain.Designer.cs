namespace Tyuiu.MatyushenkoSV.Sprint6.Task6.V30;

partial class FormMain
{
    private void InitializeComponent()
    {
        groupCondition = new GroupBox();
        labelCondition = new Label();
        groupInput = new GroupBox();
        groupOutput = new GroupBox();
        textBoxIn = new TextBox();
        textBoxOut = new TextBox();
        buttonHelp = new Button();
        buttonOpen = new Button();
        groupCondition.SuspendLayout();
        groupInput.SuspendLayout();
        groupOutput.SuspendLayout();
        SuspendLayout();

        groupCondition.Name = "groupCondition";
        groupCondition.Controls.Add(labelCondition);
        groupCondition.Location = new Point(12, 12);
        groupCondition.Size = new Size(836, 65);
        groupCondition.Text = "Условие";

        labelCondition.Name = "labelCondition";
        labelCondition.Location = new Point(12, 25);
        labelCondition.AutoSize = true;
        labelCondition.Text = "Откройте текстовый файл. Соберите четвёртые слова строк в одну строку.";

        groupInput.Name = "groupInput";
        groupInput.Controls.Add(textBoxIn);
        groupInput.Location = new Point(12, 89);
        groupInput.Size = new Size(412, 270);
        groupInput.Text = "Ввод данных";

        groupOutput.Name = "groupOutput";
        groupOutput.Controls.Add(textBoxOut);
        groupOutput.Location = new Point(436, 89);
        groupOutput.Size = new Size(412, 270);
        groupOutput.Text = "Вывод данных";

        textBoxIn.Name = "textBoxIn";
        textBoxIn.Location = new Point(12, 24);
        textBoxIn.Size = new Size(388, 234);
        textBoxIn.Multiline = true;
        textBoxIn.ReadOnly = true;
        textBoxIn.ScrollBars = ScrollBars.Both;
        textBoxIn.WordWrap = false;

        textBoxOut.Name = "textBoxOut";
        textBoxOut.Location = new Point(12, 24);
        textBoxOut.Size = new Size(388, 234);
        textBoxOut.Multiline = true;
        textBoxOut.ReadOnly = true;
        textBoxOut.ScrollBars = ScrollBars.Both;
        textBoxOut.WordWrap = false;

        buttonHelp.Name = "buttonHelp";
        buttonHelp.Location = new Point(12, 371);
        buttonHelp.Size = new Size(40, 32);
        buttonHelp.Text = "?";
        buttonHelp.AccessibleName = "Справка";
        buttonHelp.Click += HelpClick;

        buttonOpen.Name = "buttonOpen";
        buttonOpen.Location = new Point(680, 371);
        buttonOpen.Size = new Size(168, 32);
        buttonOpen.Text = "Открыть файл…";
        buttonOpen.Click += OpenClick;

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
        Text = "Спринт 6 | Таск 6 | Вариант 30 | Матюшенко С. В.";
        groupCondition.ResumeLayout(false);
        groupCondition.PerformLayout();
        groupInput.ResumeLayout(false);
        groupInput.PerformLayout();
        groupOutput.ResumeLayout(false);
        groupOutput.PerformLayout();
        ResumeLayout(false);
    }

    private GroupBox groupCondition;
    private Label labelCondition;
    private GroupBox groupInput;
    private GroupBox groupOutput;
    private TextBox textBoxIn;
    private TextBox textBoxOut;
    private Button buttonHelp;
    private Button buttonOpen;
}
