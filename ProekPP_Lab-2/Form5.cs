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
    public partial class Form5 : Form
    {
        private int[] numbers;
        private Random random = new Random();
        public Form5()
        {
            InitializeComponent();
            this.btnCreate.Click += btnCreate_Click;
            this.btnFind.Click += btnFind_Click;
            this.btnClear.Click += btnClear_Click;
            this.btnClose.Click += btnClose_Click;
        }
        private void btnCreate_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtSize.Text, out int size))
            {
                MessageBox.Show("Пожалуйста, введите целое число!",
                    "Ошибка ввода", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSize.Clear();
                txtSize.Focus();
                return;
            }
            if (size <= 0)
            {
                MessageBox.Show("Размер массива должен быть положительным числом!",
                    "Ошибка ввода", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSize.Clear();
                txtSize.Focus();
                return;
            }
            if (size > 50)
            {
                DialogResult result = MessageBox.Show(
                    "Размер массива больше 50. Отображение может быть неудобным. Продолжить?",
                    "Предупреждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (result == DialogResult.No)
                    return;
            }
            numbers = new int[size];
            for (int i = 0; i < size; i++)
            {
                numbers[i] = random.Next(1, 101);
            }
            DisplayArray();
            lblArrayInfo.Text = $"Размер массива: {size} элементов";
            btnFind.Enabled = true;
            ClearResults();
        }
        private void DisplayArray()
        {
            if (numbers == null || numbers.Length == 0)
            {
                txtArray.Text = "";
                return;
            }
            string arrayText = "";
            for (int i = 0; i < numbers.Length; i++)
            {
                arrayText += numbers[i];
                if (i < numbers.Length - 1)
                    arrayText += ", ";
                if ((i + 1) % 15 == 0 && i < numbers.Length - 1)
                    arrayText += "\r\n";
            }
            txtArray.Text = arrayText;
            lblFirstLast.Text = $"Первый элемент: {numbers[0]} | Последний элемент: {numbers[numbers.Length - 1]}";
        }
        private void btnFind_Click(object sender, EventArgs e)
        {
            if (numbers == null || numbers.Length == 0)
            {
                MessageBox.Show("Сначала создайте массив!",
                    "Предупреждение", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            int maxValue = numbers[0];
            int minValue = numbers[0];
            int maxIndex = 0;
            int minIndex = 0;
            for (int i = 1; i < numbers.Length; i++)
            {
                if (numbers[i] > maxValue)
                {
                    maxValue = numbers[i];
                    maxIndex = i;
                }
                if (numbers[i] < minValue)
                {
                    minValue = numbers[i];
                    minIndex = i;
                }
            }
            txtMaxValue.Text = maxValue.ToString();
            txtMaxIndex.Text = maxIndex.ToString();
            txtMinValue.Text = minValue.ToString();
            txtMinIndex.Text = minIndex.ToString();
            lblMaxPosition.Text = $"позиция: {maxIndex + 1} из {numbers.Length}";
            lblMinPosition.Text = $"позиция: {minIndex + 1} из {numbers.Length}";
            if (maxIndex == 0)
                MessageBox.Show("Максимальный элемент находится в начале массива!",
                    "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
            else if (maxIndex == numbers.Length - 1)
                MessageBox.Show("Максимальный элемент находится в конце массива!",
                    "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
            if (minIndex == 0)
                MessageBox.Show("Минимальный элемент находится в начале массива!",
                    "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
            else if (minIndex == numbers.Length - 1)
                MessageBox.Show("Минимальный элемент находится в конце массива!",
                    "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        private void ClearResults()
        {
            txtMaxValue.Clear();
            txtMaxIndex.Clear();
            txtMinValue.Clear();
            txtMinIndex.Clear();
            lblMaxPosition.Text = "(позиция в массиве)";
            lblMinPosition.Text = "(позиция в массиве)";
        }
        private void btnClear_Click(object sender, EventArgs e)
        {
            txtSize.Clear();
            txtArray.Clear();
            lblArrayInfo.Text = "Размер массива: 0";
            lblFirstLast.Text = "Первый элемент: — | Последний элемент: —";
            ClearResults();
            numbers = null;
            btnFind.Enabled = false;
            txtSize.Focus();
        }
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.Enter && txtSize.Focused)
            {
                btnCreate.PerformClick();
                return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }
        private void Form5_Load(object sender, EventArgs e)
        {

        }
    }
}