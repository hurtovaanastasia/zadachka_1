using System;
using System.Windows.Forms;

namespace zadachka_1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            TextBox[] textBoxes =
            {
                textBox1, textBox2, textBox3, textBox4, textBox5,
                textBox6, textBox7, textBox8, textBox9, textBox10
            };

            int[] array = new int[10];
            int sum = 0;

            for (int i = 0; i < textBoxes.Length; i++)
            {
                if (!int.TryParse(textBoxes[i].Text, out array[i]))
                {
                    MessageBox.Show("Введите только целые числа!");
                    return;
                }

                sum += array[i];
            }

            // Вывод массива (если нужен)
            string arrayString = "[";
            for (int i = 0; i < array.Length; i++)
            {
                arrayString += array[i];
                if (i < array.Length - 1) arrayString += ", ";
            }
            arrayString += "]";

            // Можно создать label12 для вывода массива или просто выводить сумму
            // label12.Text = "Ваш массив: " + arrayString;
            label13.Text = "Сумма элементов массива: " + sum;
        }
    }
}