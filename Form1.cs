using System;
using System.Windows.Forms;

namespace Pr_18
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnExit_Click(object sender, EventArgs e) //кнопка выход
        {
            Environment.Exit(0);
        }

        private void textBox1_MouseHover(object sender, EventArgs e) //поле ввода
        {
            toolTip1.SetToolTip(textBox1, "Введите число");
        }

        private void выходToolStripMenuItem_Click(object sender, EventArgs e)
        {
            btnExit_Click(sender, e);
        }

        private void оПрограммеToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form2 newForm = new Form2();
            newForm.Show();
        }

        private void очиститьToolStripMenuItem_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
            textBox3.Clear();
        }

        private void textBox3_MouseHover(object sender, EventArgs e)
        {
            toolTip2.SetToolTip(textBox3, "Нажмите на кнопку 'Вычислить' чтобы получить результат :)");
        }

        private void button1_Click(object sender, EventArgs e) //кнопка вычислить
        {
            try
            {
                double x, temp1, temp2, temp3, temp4, temp5, temp6, k;
                x = Convert.ToDouble(textBox1.Text);
                temp1 = Math.Sqrt(Math.Exp((3.76 * x + 3) / 2));
                temp2 = 2 * x + 1.96;
                temp3 = Math.Pow(x, 3) - 2 * Math.Log(1) * x;
                temp4 = 2 * Math.Cos(temp2 / temp3);
                temp5 = 4.75 * x - 2.5 * Math.Pow(x, 2) + 1;
                temp6 = Math.Atan(Math.Pow((temp4 / temp5), 2));
                k = Math.Round((temp6 - temp1), 3);
                textBox3.Text = k.ToString();
            }
            catch (FormatException) // обработка ошибки ввода
            {
                MessageBox.Show("Вы ввели неправильные данные!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBox1.Clear();
                //textBox3.Clear();
            }
            catch (DivideByZeroException)
            {
                MessageBox.Show("Нельзя делить на ноль!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBox1.Clear();
            }
            catch (Exception) // обработка всех ошибок
            {
                MessageBox.Show("Что-то пошло не так.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBox1.Clear();
            }
        }

        private void программаРасчетыToolStripMenuItem_Click(object sender, EventArgs e)
        {
            button1_Click(sender, e);
        }
    }
}
