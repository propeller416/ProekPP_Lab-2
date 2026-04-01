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
    public partial class Form4 : Form
    {
        private int[] numbers = new int[15];
        private Random random = new Random();
        public Form4()
        {
            InitializeComponent();
            this.btnGenerate.Click += btnGenerate_Click;
            this.btnClear.Click += btnClear_Click;
            this.btnClose.Click += btnClose_Click;
        }
        private void btnGenerate_Click(object sender, EventArgs e)
        {
            for (int i = 0; i < 15; i++)
            {
                numbers[i] = random.Next(10, 51);
            }
            DisplayArray();
            CountEvenOdd();
        }
        private void DisplayArray()
        {
            string arrayText = "";
            for (int i = 0; i < 15; i++)
            {
                arrayText += numbers[i];
                if (i < 14) arrayText += ", ";
            }
            txtArray.Text = arrayText;
        }
        private void CountEvenOdd()
        {
            int evenCount = 0;
            int oddCount = 0;
            string evenNumbers = "";
            string oddNumbers = "";
            foreach (int num in numbers)
            {
                if (num % 2 == 0)
                {
                    evenCount++;
                    evenNumbers += num + " ";
                }
                else
                {
                    oddCount++;
                    oddNumbers += num + " ";
                }
            }
            lblEvenCount.Text = $"Количество: {evenCount}";
            lblOddCount.Text = $"Количество: {oddCount}";
            lblEvenNumbers.Text = evenCount > 0 ? $"Числа: {evenNumbers}" : "Числа: нет";
            lblOddNumbers.Text = oddCount > 0 ? $"Числа: {oddNumbers}" : "Числа: нет";
        }
        private void btnClear_Click(object sender, EventArgs e)
        {
            numbers = new int[15];
            txtArray.Clear();
            lblEvenCount.Text = "Количество: 0";
            lblOddCount.Text = "Количество: 0";
            lblEvenNumbers.Text = "Числа: ";
            lblOddNumbers.Text = "Числа: ";
        }
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void Form4_Load(object sender, EventArgs e)
        {

        }
    }
}