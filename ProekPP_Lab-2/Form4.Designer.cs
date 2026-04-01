namespace PR2
{
    partial class Form4
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.lblTitle = new System.Windows.Forms.Label();
            this.gbGenerate = new System.Windows.Forms.GroupBox();
            this.btnGenerate = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.gbArray = new System.Windows.Forms.GroupBox();
            this.txtArray = new System.Windows.Forms.TextBox();
            this.gbResults = new System.Windows.Forms.GroupBox();
            this.panelOdd = new System.Windows.Forms.Panel();
            this.lblOddNumbers = new System.Windows.Forms.Label();
            this.lblOddCount = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.panelEven = new System.Windows.Forms.Panel();
            this.lblEvenNumbers = new System.Windows.Forms.Label();
            this.lblEvenCount = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.gbControls = new System.Windows.Forms.GroupBox();
            this.btnClose = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.gbGenerate.SuspendLayout();
            this.gbArray.SuspendLayout();
            this.gbResults.SuspendLayout();
            this.panelOdd.SuspendLayout();
            this.panelEven.SuspendLayout();
            this.gbControls.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Location = new System.Drawing.Point(20, 10);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(228, 13);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "ПОДСЧЕТ ЧЕТНЫХ И НЕЧЕТНЫХ ЧИСЕЛ";
            // 
            // gbGenerate
            // 
            this.gbGenerate.Controls.Add(this.btnGenerate);
            this.gbGenerate.Controls.Add(this.label1);
            this.gbGenerate.Location = new System.Drawing.Point(20, 50);
            this.gbGenerate.Name = "gbGenerate";
            this.gbGenerate.Size = new System.Drawing.Size(440, 80);
            this.gbGenerate.TabIndex = 1;
            this.gbGenerate.TabStop = false;
            this.gbGenerate.Text = "Генерация массива";
            // 
            // btnGenerate
            // 
            this.btnGenerate.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnGenerate.Location = new System.Drawing.Point(10, 45);
            this.btnGenerate.Name = "btnGenerate";
            this.btnGenerate.Size = new System.Drawing.Size(200, 25);
            this.btnGenerate.TabIndex = 1;
            this.btnGenerate.Text = "Сгенерировать массив";
            this.btnGenerate.UseVisualStyleBackColor = false;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(10, 25);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(232, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "Массив из 15 случайных чисел (от 10 до 50):";
            // 
            // gbArray
            // 
            this.gbArray.Controls.Add(this.txtArray);
            this.gbArray.Cursor = System.Windows.Forms.Cursors.Arrow;
            this.gbArray.Location = new System.Drawing.Point(20, 140);
            this.gbArray.Name = "gbArray";
            this.gbArray.Size = new System.Drawing.Size(440, 80);
            this.gbArray.TabIndex = 2;
            this.gbArray.TabStop = false;
            this.gbArray.Text = "Сгенерированный массив";
            // 
            // txtArray
            // 
            this.txtArray.Location = new System.Drawing.Point(10, 25);
            this.txtArray.Name = "txtArray";
            this.txtArray.ReadOnly = true;
            this.txtArray.Size = new System.Drawing.Size(415, 20);
            this.txtArray.TabIndex = 0;
            // 
            // gbResults
            // 
            this.gbResults.Controls.Add(this.panelOdd);
            this.gbResults.Controls.Add(this.panelEven);
            this.gbResults.Location = new System.Drawing.Point(20, 230);
            this.gbResults.Name = "gbResults";
            this.gbResults.Size = new System.Drawing.Size(440, 100);
            this.gbResults.TabIndex = 3;
            this.gbResults.TabStop = false;
            this.gbResults.Text = "Результаты подсчета";
            // 
            // panelOdd
            // 
            this.panelOdd.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.panelOdd.Controls.Add(this.lblOddNumbers);
            this.panelOdd.Controls.Add(this.lblOddCount);
            this.panelOdd.Controls.Add(this.label3);
            this.panelOdd.Location = new System.Drawing.Point(225, 25);
            this.panelOdd.Name = "panelOdd";
            this.panelOdd.Size = new System.Drawing.Size(200, 60);
            this.panelOdd.TabIndex = 1;
            // 
            // lblOddNumbers
            // 
            this.lblOddNumbers.AutoSize = true;
            this.lblOddNumbers.Location = new System.Drawing.Point(10, 45);
            this.lblOddNumbers.Name = "lblOddNumbers";
            this.lblOddNumbers.Size = new System.Drawing.Size(42, 13);
            this.lblOddNumbers.TabIndex = 2;
            this.lblOddNumbers.Text = "Числа:";
            // 
            // lblOddCount
            // 
            this.lblOddCount.AutoSize = true;
            this.lblOddCount.Location = new System.Drawing.Point(10, 25);
            this.lblOddCount.Name = "lblOddCount";
            this.lblOddCount.Size = new System.Drawing.Size(78, 13);
            this.lblOddCount.TabIndex = 1;
            this.lblOddCount.Text = "Количество: 0";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(10, 5);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(89, 13);
            this.label3.TabIndex = 0;
            this.label3.Text = "Нечётные числа";
            // 
            // panelEven
            // 
            this.panelEven.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.panelEven.Controls.Add(this.lblEvenNumbers);
            this.panelEven.Controls.Add(this.lblEvenCount);
            this.panelEven.Controls.Add(this.label2);
            this.panelEven.Location = new System.Drawing.Point(10, 25);
            this.panelEven.Name = "panelEven";
            this.panelEven.Size = new System.Drawing.Size(200, 60);
            this.panelEven.TabIndex = 0;
            // 
            // lblEvenNumbers
            // 
            this.lblEvenNumbers.AutoSize = true;
            this.lblEvenNumbers.Location = new System.Drawing.Point(10, 45);
            this.lblEvenNumbers.Name = "lblEvenNumbers";
            this.lblEvenNumbers.Size = new System.Drawing.Size(42, 13);
            this.lblEvenNumbers.TabIndex = 2;
            this.lblEvenNumbers.Text = "Числа:";
            // 
            // lblEvenCount
            // 
            this.lblEvenCount.AutoSize = true;
            this.lblEvenCount.Location = new System.Drawing.Point(10, 25);
            this.lblEvenCount.Name = "lblEvenCount";
            this.lblEvenCount.Size = new System.Drawing.Size(78, 13);
            this.lblEvenCount.TabIndex = 1;
            this.lblEvenCount.Text = "Количество: 0";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(10, 5);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(78, 13);
            this.label2.TabIndex = 0;
            this.label2.Text = "Чётные числа";
            // 
            // gbControls
            // 
            this.gbControls.Controls.Add(this.btnClose);
            this.gbControls.Controls.Add(this.btnClear);
            this.gbControls.Location = new System.Drawing.Point(20, 340);
            this.gbControls.Name = "gbControls";
            this.gbControls.Size = new System.Drawing.Size(440, 60);
            this.gbControls.TabIndex = 4;
            this.gbControls.TabStop = false;
            this.gbControls.Text = "Управление";
            // 
            // btnClose
            // 
            this.btnClose.BackColor = System.Drawing.Color.Red;
            this.btnClose.Location = new System.Drawing.Point(230, 20);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(100, 25);
            this.btnClose.TabIndex = 1;
            this.btnClose.Text = "Закрыть";
            this.btnClose.UseVisualStyleBackColor = false;
            // 
            // btnClear
            // 
            this.btnClear.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(128)))));
            this.btnClear.Location = new System.Drawing.Point(120, 20);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(100, 25);
            this.btnClear.TabIndex = 0;
            this.btnClear.Text = "Очистить";
            this.btnClear.UseVisualStyleBackColor = false;
            // 
            // Form4
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.gbControls);
            this.Controls.Add(this.gbResults);
            this.Controls.Add(this.gbArray);
            this.Controls.Add(this.gbGenerate);
            this.Controls.Add(this.lblTitle);
            this.Name = "Form4";
            this.Text = "Подсчет четных и нечетных";
            this.Load += new System.EventHandler(this.Form4_Load);
            this.gbGenerate.ResumeLayout(false);
            this.gbGenerate.PerformLayout();
            this.gbArray.ResumeLayout(false);
            this.gbArray.PerformLayout();
            this.gbResults.ResumeLayout(false);
            this.panelOdd.ResumeLayout(false);
            this.panelOdd.PerformLayout();
            this.panelEven.ResumeLayout(false);
            this.panelEven.PerformLayout();
            this.gbControls.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.GroupBox gbGenerate;
        private System.Windows.Forms.Button btnGenerate;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.GroupBox gbArray;
        private System.Windows.Forms.TextBox txtArray;
        private System.Windows.Forms.GroupBox gbResults;
        private System.Windows.Forms.Panel panelEven;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label lblEvenCount;
        private System.Windows.Forms.Panel panelOdd;
        private System.Windows.Forms.Label lblOddNumbers;
        private System.Windows.Forms.Label lblOddCount;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label lblEvenNumbers;
        private System.Windows.Forms.GroupBox gbControls;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Button btnClear;
    }
}