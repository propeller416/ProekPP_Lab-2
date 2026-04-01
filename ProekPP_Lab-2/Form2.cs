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
    public partial class Form2 : Form
    {
        private int[] numbers = new int[10];
        private int count = 0;
        public Form2()
        {
            InitializeComponent();
            this.btnAdd.Click += btnAdd_Click;
            this.btnShift.Click += btnShift_Click;
            this.btnClear.Click += btnClear_Click;
            this.btnClose.Click += btnClose_Click;
        }
        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (count < 10)
            {
                if (int.TryParse(txtInput.Text, out int num))
                {
                    numbers[count] = num;
                    count++;
                    lstNumbers.Items.Clear();
                    for (int i = 0; i < count; i++)
                    {
                        lstNumbers.Items.Add($"numbers[{i}] = {numbers[i]}");
                    }
                    UpdateOriginalArray();
                    txtInput.Clear();
                    txtInput.Focus();

                    if (count == 10)
                    {
                        MessageBox.Show("Достигнут максимум (10 элементов)!", "Информация");
                    }
                }
                else
                {
                    MessageBox.Show("Пожалуйста, введите целое число!", "Ошибка");
                }
            }
            else
            {
                MessageBox.Show("Массив заполнен (максимум 10 элементов)!", "Предупреждение");
            }
        }
        private void UpdateOriginalArray()
        {
            if (count > 0)
            {
                string arrayText = "";
                for (int i = 0; i < count; i++)
                {
                    arrayText += numbers[i];
                    if (i < count - 1) arrayText += ", ";
                }
                txtOriginalArray.Text = $"[ {arrayText} ]";
            }
            else
            {
                txtOriginalArray.Text = "[ массив пуст ]";
            }
        }
        private void btnShift_Click(object sender, EventArgs e)
        {
            if (count == 0)
            {
                MessageBox.Show("Массив пуст! Добавьте элементы.", "Предупреждение");
                return;
            }
            int[] shiftedArray = new int[count];
            Array.Copy(numbers, shiftedArray, count);
            if (count > 1)
            {
                int lastElement = shiftedArray[count - 1];
                for (int i = count - 1; i > 0; i--)
                {
                    shiftedArray[i] = shiftedArray[i - 1];
                }
                shiftedArray[0] = lastElement;
            }
            string resultText = "";
            for (int i = 0; i < count; i++)
            {
                resultText += shiftedArray[i];
                if (i < count - 1) resultText += ", ";
            }
            txtResultArray.Text = $"[ {resultText} ]";
            UpdateOriginalArray();
        }
        private void btnClear_Click(object sender, EventArgs e)
        {
            count = 0;
            numbers = new int[10];
            lstNumbers.Items.Clear();
            txtOriginalArray.Text = "[ массив пуст ]";
            txtResultArray.Clear();
            txtInput.Clear();
            txtInput.Focus();
        }
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void Form2_Load(object sender, EventArgs e)
        {

        }
    }
}