namespace PR2
{
    partial class Form3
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
            this.gbInput = new System.Windows.Forms.GroupBox();
            this.lblCount = new System.Windows.Forms.Label();
            this.btnAdd = new System.Windows.Forms.Button();
            this.txtInput = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.gbArrays = new System.Windows.Forms.GroupBox();
            this.txtReversedSame = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.txtReversedNew = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.txtOriginalArray = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.gbControls = new System.Windows.Forms.GroupBox();
            this.btnClose = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.btnReverse = new System.Windows.Forms.Button();
            this.gbInput.SuspendLayout();
            this.gbArrays.SuspendLayout();
            this.gbControls.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Location = new System.Drawing.Point(20, 10);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(177, 13);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "РЕВЕРС МАССИВА (5 элементов)";
            // 
            // gbInput
            // 
            this.gbInput.Controls.Add(this.lblCount);
            this.gbInput.Controls.Add(this.btnAdd);
            this.gbInput.Controls.Add(this.txtInput);
            this.gbInput.Controls.Add(this.label1);
            this.gbInput.Location = new System.Drawing.Point(20, 50);
            this.gbInput.Name = "gbInput";
            this.gbInput.Size = new System.Drawing.Size(490, 90);
            this.gbInput.TabIndex = 1;
            this.gbInput.TabStop = false;
            this.gbInput.Text = "Ввод элементов массива";
            // 
            // lblCount
            // 
            this.lblCount.AutoSize = true;
            this.lblCount.Location = new System.Drawing.Point(330, 30);
            this.lblCount.Name = "lblCount";
            this.lblCount.Size = new System.Drawing.Size(73, 13);
            this.lblCount.TabIndex = 3;
            this.lblCount.Text = "Введено: 0/5";
            // 
            // btnAdd
            // 
            this.btnAdd.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnAdd.Location = new System.Drawing.Point(235, 25);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(90, 25);
            this.btnAdd.TabIndex = 2;
            this.btnAdd.Text = "Добавить";
            this.btnAdd.UseVisualStyleBackColor = false;
            // 
            // txtInput
            // 
            this.txtInput.Location = new System.Drawing.Point(100, 27);
            this.txtInput.Name = "txtInput";
            this.txtInput.Size = new System.Drawing.Size(120, 20);
            this.txtInput.TabIndex = 1;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(10, 30);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(84, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "Введите число:";
            // 
            // gbArrays
            // 
            this.gbArrays.Controls.Add(this.txtReversedSame);
            this.gbArrays.Controls.Add(this.label4);
            this.gbArrays.Controls.Add(this.txtReversedNew);
            this.gbArrays.Controls.Add(this.label3);
            this.gbArrays.Controls.Add(this.txtOriginalArray);
            this.gbArrays.Controls.Add(this.label2);
            this.gbArrays.Location = new System.Drawing.Point(20, 150);
            this.gbArrays.Name = "gbArrays";
            this.gbArrays.Size = new System.Drawing.Size(490, 163);
            this.gbArrays.TabIndex = 2;
            this.gbArrays.TabStop = false;
            this.gbArrays.Text = "Массивы";
            // 
            // txtReversedSame
            // 
            this.txtReversedSame.Location = new System.Drawing.Point(10, 135);
            this.txtReversedSame.Name = "txtReversedSame";
            this.txtReversedSame.ReadOnly = true;
            this.txtReversedSame.Size = new System.Drawing.Size(465, 20);
            this.txtReversedSame.TabIndex = 5;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(10, 115);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(159, 13);
            this.label4.TabIndex = 4;
            this.label4.Text = "Тот же массив (измененный):";
            // 
            // txtReversedNew
            // 
            this.txtReversedNew.Location = new System.Drawing.Point(10, 90);
            this.txtReversedNew.Name = "txtReversedNew";
            this.txtReversedNew.ReadOnly = true;
            this.txtReversedNew.Size = new System.Drawing.Size(465, 20);
            this.txtReversedNew.TabIndex = 3;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(10, 70);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(161, 13);
            this.label3.TabIndex = 2;
            this.label3.Text = "Реверсивный массив (новый):";
            this.label3.Click += new System.EventHandler(this.label3_Click);
            // 
            // txtOriginalArray
            // 
            this.txtOriginalArray.Location = new System.Drawing.Point(10, 45);
            this.txtOriginalArray.Name = "txtOriginalArray";
            this.txtOriginalArray.ReadOnly = true;
            this.txtOriginalArray.Size = new System.Drawing.Size(465, 20);
            this.txtOriginalArray.TabIndex = 1;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(10, 25);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(102, 13);
            this.label2.TabIndex = 0;
            this.label2.Text = "Исходный массив:";
            // 
            // gbControls
            // 
            this.gbControls.Controls.Add(this.btnClose);
            this.gbControls.Controls.Add(this.btnClear);
            this.gbControls.Controls.Add(this.btnReverse);
            this.gbControls.Location = new System.Drawing.Point(20, 319);
            this.gbControls.Name = "gbControls";
            this.gbControls.Size = new System.Drawing.Size(490, 70);
            this.gbControls.TabIndex = 3;
            this.gbControls.TabStop = false;
            this.gbControls.Text = "Управление";
            // 
            // btnClose
            // 
            this.btnClose.BackColor = System.Drawing.Color.Red;
            this.btnClose.Location = new System.Drawing.Point(300, 25);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(100, 30);
            this.btnClose.TabIndex = 2;
            this.btnClose.Text = "Закрыть";
            this.btnClose.UseVisualStyleBackColor = false;
            // 
            // btnClear
            // 
            this.btnClear.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(128)))));
            this.btnClear.Location = new System.Drawing.Point(180, 25);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(100, 30);
            this.btnClear.TabIndex = 1;
            this.btnClear.Text = "Очистить всё";
            this.btnClear.UseVisualStyleBackColor = false;
            // 
            // btnReverse
            // 
            this.btnReverse.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(255)))), ((int)(((byte)(128)))));
            this.btnReverse.Enabled = false;
            this.btnReverse.Location = new System.Drawing.Point(20, 25);
            this.btnReverse.Name = "btnReverse";
            this.btnReverse.Size = new System.Drawing.Size(140, 30);
            this.btnReverse.TabIndex = 0;
            this.btnReverse.Text = "Выполнить реверс";
            this.btnReverse.UseVisualStyleBackColor = false;
            // 
            // Form3
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.gbControls);
            this.Controls.Add(this.gbArrays);
            this.Controls.Add(this.gbInput);
            this.Controls.Add(this.lblTitle);
            this.Name = "Form3";
            this.Text = "Реверс массива";
            this.Load += new System.EventHandler(this.Form3_Load);
            this.gbInput.ResumeLayout(false);
            this.gbInput.PerformLayout();
            this.gbArrays.ResumeLayout(false);
            this.gbArrays.PerformLayout();
            this.gbControls.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.GroupBox gbInput;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.TextBox txtInput;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lblCount;
        private System.Windows.Forms.GroupBox gbArrays;
        private System.Windows.Forms.TextBox txtOriginalArray;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtReversedSame;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtReversedNew;
        private System.Windows.Forms.GroupBox gbControls;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Button btnReverse;
    }
}