using System;
using System.Windows.Forms;
using Tyuiu.MatyushenkoSV.Sprint6.Task2.V18.Lib;

namespace Tyuiu.MatyushenkoSV.Sprint6.Task2.V18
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

                double[] valueArray = ds.GetMassFunction(startStep, stopStep);
                int len = valueArray.Length;

                dataGridViewFunction_MSV.Rows.Clear();

                for (int i = 0; i < len; i++)
                {
                    dataGridViewFunction_MSV.Rows.Add(Convert.ToString(startStep), Convert.ToString(valueArray[i]));
                    startStep++;
                }
            }
            catch
            {
                MessageBox.Show("Введены неверные данные", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonHelp_MSV_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Таск 2 выполнил студент группы ИИПб-26-1 Матюшенко Савелий Владимирович", "Сообщение", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}