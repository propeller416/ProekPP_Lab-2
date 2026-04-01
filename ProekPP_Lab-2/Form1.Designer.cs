namespace PR2
{
    partial class Form1
    {
        /// <summary>
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором форм Windows

        /// <summary>
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            this.lblInfo = new System.Windows.Forms.Label();
            this.lblEntered = new System.Windows.Forms.Label();
            this.lblResultTitle = new System.Windows.Forms.Label();
            this.txtInput = new System.Windows.Forms.TextBox();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnCalculate = new System.Windows.Forms.Button();
            this.lstNumbers = new System.Windows.Forms.ListBox();
            this.lstResults = new System.Windows.Forms.ListBox();
            this.btnTask2 = new System.Windows.Forms.Button();
            this.btnTask4 = new System.Windows.Forms.Button();
            this.btnTask3 = new System.Windows.Forms.Button();
            this.btnTask5 = new System.Windows.Forms.Button();
            this.btnTask6 = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lblInfo
            // 
            this.lblInfo.AutoSize = true;
            this.lblInfo.Location = new System.Drawing.Point(20, 20);
            this.lblInfo.Name = "lblInfo";
            this.lblInfo.Size = new System.Drawing.Size(158, 13);
            this.lblInfo.TabIndex = 0;
            this.lblInfo.Text = "Введите число (осталось: 10):";
            this.lblInfo.Click += new System.EventHandler(this.label1_Click);
            // 
            // lblEntered
            // 
            this.lblEntered.AutoSize = true;
            this.lblEntered.Location = new System.Drawing.Point(20, 120);
            this.lblEntered.Name = "lblEntered";
            this.lblEntered.Size = new System.Drawing.Size(99, 13);
            this.lblEntered.TabIndex = 1;
            this.lblEntered.Text = "Введенные числа:";
            // 
            // lblResultTitle
            // 
            this.lblResultTitle.AutoSize = true;
            this.lblResultTitle.Location = new System.Drawing.Point(20, 200);
            this.lblResultTitle.Name = "lblResultTitle";
            this.lblResultTitle.Size = new System.Drawing.Size(70, 13);
            this.lblResultTitle.TabIndex = 2;
            this.lblResultTitle.Text = "Результаты:";
            // 
            // txtInput
            // 
            this.txtInput.Location = new System.Drawing.Point(20, 45);
            this.txtInput.Name = "txtInput";
            this.txtInput.Size = new System.Drawing.Size(150, 20);
            this.txtInput.TabIndex = 3;
            // 
            // btnAdd
            // 
            this.btnAdd.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.btnAdd.Location = new System.Drawing.Point(180, 43);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(75, 25);
            this.btnAdd.TabIndex = 4;
            this.btnAdd.Text = "Добавить";
            this.btnAdd.UseVisualStyleBackColor = false;
            // 
            // btnCalculate
            // 
            this.btnCalculate.BackColor = System.Drawing.Color.LightGreen;
            this.btnCalculate.Location = new System.Drawing.Point(20, 80);
            this.btnCalculate.Name = "btnCalculate";
            this.btnCalculate.Size = new System.Drawing.Size(235, 30);
            this.btnCalculate.TabIndex = 5;
            this.btnCalculate.Text = "Подсчитать дубликаты";
            this.btnCalculate.UseVisualStyleBackColor = false;
            // 
            // lstNumbers
            // 
            this.lstNumbers.FormattingEnabled = true;
            this.lstNumbers.Location = new System.Drawing.Point(20, 140);
            this.lstNumbers.Name = "lstNumbers";
            this.lstNumbers.Size = new System.Drawing.Size(340, 43);
            this.lstNumbers.TabIndex = 6;
            // 
            // lstResults
            // 
            this.lstResults.FormattingEnabled = true;
            this.lstResults.Location = new System.Drawing.Point(20, 220);
            this.lstResults.Name = "lstResults";
            this.lstResults.Size = new System.Drawing.Size(340, 56);
            this.lstResults.TabIndex = 7;
            // 
            // btnTask2
            // 
            this.btnTask2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            this.btnTask2.Location = new System.Drawing.Point(20, 280);
            this.btnTask2.Name = "btnTask2";
            this.btnTask2.Size = new System.Drawing.Size(235, 30);
            this.btnTask2.TabIndex = 8;
            this.btnTask2.Text = "Задача 5: Сдвиг массива";
            this.btnTask2.UseVisualStyleBackColor = false;
            this.btnTask2.Click += new System.EventHandler(this.btnTask2_Click);
            // 
            // btnTask4
            // 
            this.btnTask4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.btnTask4.Location = new System.Drawing.Point(20, 316);
            this.btnTask4.Name = "btnTask4";
            this.btnTask4.Size = new System.Drawing.Size(235, 30);
            this.btnTask4.TabIndex = 9;
            this.btnTask4.Text = "Задача 4: Реверс массива";
            this.btnTask4.UseVisualStyleBackColor = false;
            this.btnTask4.Click += new System.EventHandler(this.btnTask4_Click);
            // 
            // btnTask3
            // 
            this.btnTask3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnTask3.Location = new System.Drawing.Point(20, 352);
            this.btnTask3.Name = "btnTask3";
            this.btnTask3.Size = new System.Drawing.Size(235, 30);
            this.btnTask3.TabIndex = 10;
            this.btnTask3.Text = "Задача 3: Четные и нечетные";
            this.btnTask3.UseVisualStyleBackColor = false;
            this.btnTask3.Click += new System.EventHandler(this.btnTask3_Click);
            // 
            // btnTask5
            // 
            this.btnTask5.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnTask5.Location = new System.Drawing.Point(20, 388);
            this.btnTask5.Name = "btnTask5";
            this.btnTask5.Size = new System.Drawing.Size(235, 30);
            this.btnTask5.TabIndex = 11;
            this.btnTask5.Text = "Задача 2: Поиск минимума и максимума";
            this.btnTask5.UseVisualStyleBackColor = false;
            this.btnTask5.Click += new System.EventHandler(this.btnTask5_Click);
            // 
            // btnTask6
            // 
            this.btnTask6.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btnTask6.Location = new System.Drawing.Point(20, 424);
            this.btnTask6.Name = "btnTask6";
            this.btnTask6.Size = new System.Drawing.Size(235, 30);
            this.btnTask6.TabIndex = 12;
            this.btnTask6.Text = "Задача 1: Сумма элементов";
            this.btnTask6.UseVisualStyleBackColor = false;
            this.btnTask6.Click += new System.EventHandler(this.btnTask6_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.ClientSize = new System.Drawing.Size(799, 471);
            this.Controls.Add(this.btnTask6);
            this.Controls.Add(this.btnTask5);
            this.Controls.Add(this.btnTask3);
            this.Controls.Add(this.btnTask4);
            this.Controls.Add(this.btnTask2);
            this.Controls.Add(this.lstResults);
            this.Controls.Add(this.lstNumbers);
            this.Controls.Add(this.btnCalculate);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.txtInput);
            this.Controls.Add(this.lblResultTitle);
            this.Controls.Add(this.lblEntered);
            this.Controls.Add(this.lblInfo);
            this.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.Name = "Form1";
            this.Text = "Подсчет дубликатов";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblInfo;
        private System.Windows.Forms.Label lblEntered;
        private System.Windows.Forms.Label lblResultTitle;
        private System.Windows.Forms.TextBox txtInput;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnCalculate;
        private System.Windows.Forms.ListBox lstNumbers;
        private System.Windows.Forms.ListBox lstResults;
        private System.Windows.Forms.Button btnTask2;
        private System.Windows.Forms.Button btnTask4;
        private System.Windows.Forms.Button btnTask3;
        private System.Windows.Forms.Button btnTask5;
        private System.Windows.Forms.Button btnTask6;
    }
}

