using System;
using System.Windows.Forms;
using Tyuiu.MatyushenkoSV.Sprint6.Task1.V12.Lib;

namespace Tyuiu.MatyushenkoSV.Sprint6.Task1.V12
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
            buttonDone_MSV.Click += buttonDone_MSV_Click;
            buttonHelp_MSV.Click += buttonHelp_MSV_Click;
        }

        DataService ds = new DataService();

        private void buttonDone_MSV_Click(object sender, EventArgs e)
        {
            try
            {
                int startStep = Convert.ToInt32(textBoxStartStep_MSV.Text);
                int stopStep = Convert.ToInt32(textBoxStopStep_MSV.Text);

                int len = ds.GetMassFunction(startStep, stopStep).Length;
                double[] valueArray = ds.GetMassFunction(startStep, stopStep);

                textBoxResult_MSV.Text = "";
                textBoxResult_MSV.AppendText("+----------+----------+" + Environment.NewLine);
                textBoxResult_MSV.AppendText("|    X     |   f(x)   |" + Environment.NewLine);
                textBoxResult_MSV.AppendText("+----------+----------+" + Environment.NewLine);

                for (int i = 0; i <= len - 1; i++)
                {
                    string strLine = String.Format("|{0,5:d}     |  {1, 6:f2}  |", startStep, valueArray[i]);
                    textBoxResult_MSV.AppendText(strLine + Environment.NewLine);
                    startStep++;
                }

                textBoxResult_MSV.AppendText("+----------+----------+" + Environment.NewLine);
            }
            catch
            {
                MessageBox.Show("Введены неверные данные", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonHelp_MSV_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Таск 1 выполнил студент группы ИИПб-26-1 Матюшенко Савелий Владимирович", "Сообщение", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}