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
    public partial class Form3 : Form
    {
        private int[] numbers = new int[5];
        private int count = 0;
        public Form3()
        {
            InitializeComponent();
            this.btnAdd.Click += btnAdd_Click;
            this.btnReverse.Click += btnReverse_Click;
            this.btnClear.Click += btnClear_Click;
            this.btnClose.Click += btnClose_Click;
            UpdateCountLabel();
        }
        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (count >= 5)
            {
                MessageBox.Show("Уже введены все 5 чисел! Нажмите 'Очистить всё' для нового ввода.",
                    "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (!int.TryParse(txtInput.Text, out int num))
            {
                MessageBox.Show("Пожалуйста, введите целое число!",
                "Ошибка ввода", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtInput.Clear();
                txtInput.Focus();
                return;
            }
            numbers[count] = num;
            count++;
            UpdateCountLabel();
            UpdateOriginalArray();
            txtInput.Clear();
            txtInput.Focus();
            this.Text = $"Реверс массива - Добавлено: {count}/5 чисел";
            if (count == 5)
            {
                btnReverse.Enabled = true;
                this.Text = "Реверс массива - Все числа введены!";
                MessageBox.Show("Введены все 5 чисел! Теперь можно выполнить реверс.",
                    "Готово", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
        private void btnReverse_Click(object sender, EventArgs e)
        {
            if (count < 5)
            {
                MessageBox.Show($"Введено только {count} чисел из 5! Нужно ввести все 5.",
                    "Предупреждение", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            int[] reversedArray = new int[5];
            for (int i = 0; i < 5; i++)
            {
                reversedArray[i] = numbers[4 - i];
            }
            string arrayText = "[ ";
            for (int i = 0; i < 5; i++)
            {
                arrayText += reversedArray[i];
                if (i < 4) arrayText += ", ";
            }
            arrayText += " ]";
            txtReversedNew.Text = arrayText;
        }
        private void UpdateCountLabel()
        {
            lblCount.Text = $"Введено: {count}/5";
        }
        private void UpdateOriginalArray()
        {
            if (count == 0)
            {
                txtOriginalArray.Text = "[ массив пуст ]";
                return;
            }
            string arrayText = "[ ";
            for (int i = 0; i < count; i++)
            {
                arrayText += numbers[i];
                if (i < count - 1) arrayText += ", ";
            }
            arrayText += " ]";
            txtOriginalArray.Text = arrayText;
        }
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.Enter && txtInput.Focused)
            {
                btnAdd.PerformClick();
                return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void btnClear_Click(object sender, EventArgs e)
        {
            numbers = new int[5];
            count = 0;
            txtOriginalArray.Text = "[ массив пуст ]";
            txtReversedNew.Clear();
            txtReversedSame.Clear();
            txtInput.Clear();
            UpdateCountLabel();
            btnReverse.Enabled = false;
            this.Text = "Реверс массива";
            txtInput.Focus();
        }
        private void Form3_Load(object sender, EventArgs e)
        {
        }

        private void label3_Click(object sender, EventArgs e)
        {
        }
    }
}