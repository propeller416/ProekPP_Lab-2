using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
namespace PR2
{
    public partial class Form1 : Form
    {
        private int[] numbers = new int[10];
        private int count = 0;
        public Form1()
        {
            InitializeComponent();
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            this.btnCalculate.Click += new System.EventHandler(this.btnCalculate_Click);
        }
        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (count < 10)
            {
                if (int.TryParse(txtInput.Text, out int num))
                {
                    numbers[count] = num;
                    count++;
                    lblInfo.Text = $"Введите число (осталось: {10 - count}):";
                    lstNumbers.Items.Add(num);
                    txtInput.Clear();
                    txtInput.Focus();
                    if (count == 10)
                    {
                        btnAdd.Enabled = false;
                        txtInput.Enabled = false;
                        MessageBox.Show("Все 10 чисел введены! Можно подсчитать дубликаты.", "Готово");
                    }
                }
                else
                {
                    MessageBox.Show("Пожалуйста, введите целое число!", "Ошибка");
                }
            }
        }
        private void btnCalculate_Click(object sender, EventArgs e)
        {
            if (count < 10)
            {
                MessageBox.Show($"Введено только {count} чисел из 10!", "Предупреждение");
                return;
            }
            lstResults.Items.Clear();
            lstResults.Items.Add("РЕЗУЛЬТАТЫ ПОДСЧЕТА:");
            lstResults.Items.Add("-------------------");
            bool[] processed = new bool[10];
            for (int i = 0; i < 10; i++)
            {
                if (!processed[i])
                {
                    int duplicates = 0;

                    for (int j = 0; j < 10; j++)
                    {
                        if (numbers[i] == numbers[j])
                        {
                            duplicates++;
                        }
                    }
                    for (int j = 0; j < 10; j++)
                    {
                        if (numbers[i] == numbers[j])
                        {
                            processed[j] = true;
                        }
                    }
                    string word = duplicates == 1 ? "раз" : "раза";
                    lstResults.Items.Add($"Число {numbers[i]} встречается {duplicates} {word}");
                }
            }
        }
        private void Form1_Load(object sender, EventArgs e)
        {

        }
        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btnTask2_Click(object sender, EventArgs e)
        {
            Form2 form2 = new Form2();
            form2.Show();
        }

        private void btnTask4_Click(object sender, EventArgs e)
        {
            Form3 form3 = new Form3();
            form3.Show();
        }

        private void btnTask3_Click(object sender, EventArgs e)
        {
            Form4 form4 = new Form4();
            form4.Show();
        }

        private void btnTask5_Click(object sender, EventArgs e)
        {
            Form5 form5 = new Form5();
            form5.Show();
        }

        private void btnTask6_Click(object sender, EventArgs e)
        {
            Form6 form6 = new Form6();
            form6.Show();
        }
    }
}