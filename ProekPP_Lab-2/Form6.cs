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
    public partial class Form6 : Form
    {
        private int[] numbers = new int[10];
        private int count = 0;
        public Form6()
        {
            InitializeComponent();
            this.btnAdd.Click += btnAdd_Click;
            this.btnCalculate.Click += btnCalculate_Click;
            this.btnClear.Click += btnClear_Click;
            this.btnClose.Click += btnClose_Click;
            SetupDataGridView();
            UpdateProgress();
        }
        private void SetupDataGridView()
        {
            dgvArray.Columns.Clear();
            DataGridViewTextBoxColumn indexColumn = new DataGridViewTextBoxColumn();
            indexColumn.Name = "IndexColumn";
            indexColumn.HeaderText = "Индекс";
            indexColumn.Width = 100;
            indexColumn.ReadOnly = true;
            DataGridViewTextBoxColumn valueColumn = new DataGridViewTextBoxColumn();
            valueColumn.Name = "ValueColumn";
            valueColumn.HeaderText = "Значение";
            valueColumn.Width = 100;
            valueColumn.ReadOnly = true;
            dgvArray.Columns.Add(indexColumn);
            dgvArray.Columns.Add(valueColumn);
        }
        private void UpdateProgress()
        {
            progressBar.Value = count;
            lblProgress.Text = $"Введено: {count} из 10";
            lblCurrentIndex.Text = count.ToString();
            if (count == 10)
            {
                btnAdd.Enabled = false;
                txtInput.Enabled = false;
                btnCalculate.Enabled = true;
                lblSumInfo.Text = "готово к вычислению!";
            }
        }
        private void UpdateDataGridView()
        {
            dgvArray.Rows.Clear();
            for (int i = 0; i < count; i++)
            {
                dgvArray.Rows.Add(i, numbers[i]);
            }
        }
        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (count >= 10)
            {
                MessageBox.Show("Уже введены все 10 чисел! Нажмите 'ВЫЧИСЛИТЬ СУММУ'.",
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
            UpdateProgress();
            UpdateDataGridView();
            txtInput.Clear();
            txtInput.Focus();
            if (count == 10)
            {
                MessageBox.Show("Введены все 10 чисел! Теперь можно вычислить сумму.",
                    "Готово", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
        private void btnCalculate_Click(object sender, EventArgs e)
        {
            if (count < 10)
            {
                MessageBox.Show($"Введено только {count} чисел из 10! Нужно ввести все 10.",
                    "Предупреждение", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            int sum = 0;
            for (int i = 0; i < 10; i++)
            {
                sum += numbers[i];
            }
            txtSum.Text = sum.ToString();
            string message = $"Сумма всех элементов массива: {sum}\n\n";
            message += "Элементы массива:\n";
            for (int i = 0; i < 10; i++)
            {
                message += $"numbers[{i}] = {numbers[i]}\n";
            }
            MessageBox.Show(message, "Результат вычислений",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        private void btnClear_Click(object sender, EventArgs e)
        {
            numbers = new int[10];
            count = 0;
            txtInput.Clear();
            txtInput.Enabled = true;
            txtSum.Text = "0";
            btnAdd.Enabled = true;
            btnCalculate.Enabled = false;
            UpdateProgress();
            dgvArray.Rows.Clear();
            lblSumInfo.Text = "(дождитесь ввода всех чисел)";
            txtInput.Focus();
        }
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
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
        private void Form6_Load(object sender, EventArgs e)
        {

        }
    }
}