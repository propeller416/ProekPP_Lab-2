namespace PR2
{
    partial class Form2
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
            this.lstNumbers = new System.Windows.Forms.ListBox();
            this.btnAdd = new System.Windows.Forms.Button();
            this.txtInput = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.gbDisplay = new System.Windows.Forms.GroupBox();
            this.txtResultArray = new System.Windows.Forms.TextBox();
            this.lblResultTitle = new System.Windows.Forms.Label();
            this.txtOriginalArray = new System.Windows.Forms.TextBox();
            this.lblOriginalTitle = new System.Windows.Forms.Label();
            this.gbControls = new System.Windows.Forms.GroupBox();
            this.btnClose = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.btnShift = new System.Windows.Forms.Button();
            this.gbInput.SuspendLayout();
            this.gbDisplay.SuspendLayout();
            this.gbControls.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Location = new System.Drawing.Point(20, 10);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(233, 13);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "ЦИКЛИЧЕСКИЙ СДВИГ МАССИВА ВПРАВО";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // gbInput
            // 
            this.gbInput.Controls.Add(this.lstNumbers);
            this.gbInput.Controls.Add(this.btnAdd);
            this.gbInput.Controls.Add(this.txtInput);
            this.gbInput.Controls.Add(this.label1);
            this.gbInput.Location = new System.Drawing.Point(20, 40);
            this.gbInput.Name = "gbInput";
            this.gbInput.Size = new System.Drawing.Size(440, 100);
            this.gbInput.TabIndex = 1;
            this.gbInput.TabStop = false;
            this.gbInput.Text = "Ввод элементов массива";
            // 
            // lstNumbers
            // 
            this.lstNumbers.FormattingEnabled = true;
            this.lstNumbers.Location = new System.Drawing.Point(10, 55);
            this.lstNumbers.Name = "lstNumbers";
            this.lstNumbers.Size = new System.Drawing.Size(100, 17);
            this.lstNumbers.TabIndex = 3;
            // 
            // btnAdd
            // 
            this.btnAdd.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnAdd.Location = new System.Drawing.Point(210, 20);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(75, 25);
            this.btnAdd.TabIndex = 2;
            this.btnAdd.Text = "Добавить";
            this.btnAdd.UseVisualStyleBackColor = false;
            // 
            // txtInput
            // 
            this.txtInput.Location = new System.Drawing.Point(100, 22);
            this.txtInput.Name = "txtInput";
            this.txtInput.Size = new System.Drawing.Size(100, 20);
            this.txtInput.TabIndex = 1;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(10, 25);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(84, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "Введите число:";
            // 
            // gbDisplay
            // 
            this.gbDisplay.Controls.Add(this.txtResultArray);
            this.gbDisplay.Controls.Add(this.lblResultTitle);
            this.gbDisplay.Controls.Add(this.txtOriginalArray);
            this.gbDisplay.Controls.Add(this.lblOriginalTitle);
            this.gbDisplay.Location = new System.Drawing.Point(20, 150);
            this.gbDisplay.Name = "gbDisplay";
            this.gbDisplay.Size = new System.Drawing.Size(440, 140);
            this.gbDisplay.TabIndex = 2;
            this.gbDisplay.TabStop = false;
            this.gbDisplay.Text = "Массивы";
            // 
            // txtResultArray
            // 
            this.txtResultArray.Location = new System.Drawing.Point(10, 90);
            this.txtResultArray.Name = "txtResultArray";
            this.txtResultArray.ReadOnly = true;
            this.txtResultArray.Size = new System.Drawing.Size(415, 20);
            this.txtResultArray.TabIndex = 3;
            // 
            // lblResultTitle
            // 
            this.lblResultTitle.AutoSize = true;
            this.lblResultTitle.Location = new System.Drawing.Point(10, 70);
            this.lblResultTitle.Name = "lblResultTitle";
            this.lblResultTitle.Size = new System.Drawing.Size(100, 13);
            this.lblResultTitle.TabIndex = 2;
            this.lblResultTitle.Text = "Результат сдвига:";
            // 
            // txtOriginalArray
            // 
            this.txtOriginalArray.Location = new System.Drawing.Point(10, 40);
            this.txtOriginalArray.Name = "txtOriginalArray";
            this.txtOriginalArray.ReadOnly = true;
            this.txtOriginalArray.Size = new System.Drawing.Size(415, 20);
            this.txtOriginalArray.TabIndex = 1;
            // 
            // lblOriginalTitle
            // 
            this.lblOriginalTitle.AutoSize = true;
            this.lblOriginalTitle.Location = new System.Drawing.Point(10, 20);
            this.lblOriginalTitle.Name = "lblOriginalTitle";
            this.lblOriginalTitle.Size = new System.Drawing.Size(102, 13);
            this.lblOriginalTitle.TabIndex = 0;
            this.lblOriginalTitle.Text = "Исходный массив:";
            // 
            // gbControls
            // 
            this.gbControls.Controls.Add(this.btnClose);
            this.gbControls.Controls.Add(this.btnClear);
            this.gbControls.Controls.Add(this.btnShift);
            this.gbControls.Location = new System.Drawing.Point(20, 296);
            this.gbControls.Name = "gbControls";
            this.gbControls.Size = new System.Drawing.Size(440, 60);
            this.gbControls.TabIndex = 3;
            this.gbControls.TabStop = false;
            this.gbControls.Text = "Управление";
            // 
            // btnClose
            // 
            this.btnClose.BackColor = System.Drawing.Color.Red;
            this.btnClose.Location = new System.Drawing.Point(310, 20);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(100, 30);
            this.btnClose.TabIndex = 2;
            this.btnClose.Text = "Закрыть";
            this.btnClose.UseVisualStyleBackColor = false;
            // 
            // btnClear
            // 
            this.btnClear.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(128)))));
            this.btnClear.Location = new System.Drawing.Point(190, 20);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(100, 30);
            this.btnClear.TabIndex = 1;
            this.btnClear.Text = "Очистить всё";
            this.btnClear.UseVisualStyleBackColor = false;
            // 
            // btnShift
            // 
            this.btnShift.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(255)))), ((int)(((byte)(128)))));
            this.btnShift.Location = new System.Drawing.Point(20, 20);
            this.btnShift.Name = "btnShift";
            this.btnShift.Size = new System.Drawing.Size(150, 30);
            this.btnShift.TabIndex = 0;
            this.btnShift.Text = "Сдвинуть вправо";
            this.btnShift.UseVisualStyleBackColor = false;
            // 
            // Form2
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.gbControls);
            this.Controls.Add(this.gbDisplay);
            this.Controls.Add(this.gbInput);
            this.Controls.Add(this.lblTitle);
            this.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.Name = "Form2";
            this.Text = "Сдвиг элементов";
            this.Load += new System.EventHandler(this.Form2_Load);
            this.gbInput.ResumeLayout(false);
            this.gbInput.PerformLayout();
            this.gbDisplay.ResumeLayout(false);
            this.gbDisplay.PerformLayout();
            this.gbControls.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.GroupBox gbInput;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ListBox lstNumbers;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.TextBox txtInput;
        private System.Windows.Forms.GroupBox gbDisplay;
        private System.Windows.Forms.Label lblOriginalTitle;
        private System.Windows.Forms.TextBox txtResultArray;
        private System.Windows.Forms.Label lblResultTitle;
        private System.Windows.Forms.TextBox txtOriginalArray;
        private System.Windows.Forms.GroupBox gbControls;
        private System.Windows.Forms.Button btnShift;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Button btnClear;
    }
}