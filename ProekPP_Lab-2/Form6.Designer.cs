namespace PR2
{
    partial class Form6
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
            this.label1 = new System.Windows.Forms.Label();
            this.lblCurrentIndex = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.txtInput = new System.Windows.Forms.TextBox();
            this.btnAdd = new System.Windows.Forms.Button();
            this.progressBar = new System.Windows.Forms.ProgressBar();
            this.lblProgress = new System.Windows.Forms.Label();
            this.gbArray = new System.Windows.Forms.GroupBox();
            this.dgvArray = new System.Windows.Forms.DataGridView();
            this.IndexColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ValueColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.gbResult = new System.Windows.Forms.GroupBox();
            this.panelSum = new System.Windows.Forms.Panel();
            this.label3 = new System.Windows.Forms.Label();
            this.txtSum = new System.Windows.Forms.TextBox();
            this.lblSumInfo = new System.Windows.Forms.Label();
            this.gbControls = new System.Windows.Forms.GroupBox();
            this.btnCalculate = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            this.gbInput.SuspendLayout();
            this.gbArray.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvArray)).BeginInit();
            this.gbResult.SuspendLayout();
            this.panelSum.SuspendLayout();
            this.gbControls.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Location = new System.Drawing.Point(20, 10);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(226, 13);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "СУММА ЭЛЕМЕНТОВ МАССИВА (10 чисел)";
            // 
            // gbInput
            // 
            this.gbInput.Controls.Add(this.lblProgress);
            this.gbInput.Controls.Add(this.progressBar);
            this.gbInput.Controls.Add(this.btnAdd);
            this.gbInput.Controls.Add(this.txtInput);
            this.gbInput.Controls.Add(this.label2);
            this.gbInput.Controls.Add(this.lblCurrentIndex);
            this.gbInput.Controls.Add(this.label1);
            this.gbInput.Location = new System.Drawing.Point(20, 50);
            this.gbInput.Name = "gbInput";
            this.gbInput.Size = new System.Drawing.Size(490, 120);
            this.gbInput.TabIndex = 1;
            this.gbInput.TabStop = false;
            this.gbInput.Text = "Ввод элементов массива";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(20, 25);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(147, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "Введите число для индекса";
            // 
            // lblCurrentIndex
            // 
            this.lblCurrentIndex.AutoSize = true;
            this.lblCurrentIndex.Location = new System.Drawing.Point(165, 25);
            this.lblCurrentIndex.Name = "lblCurrentIndex";
            this.lblCurrentIndex.Size = new System.Drawing.Size(13, 13);
            this.lblCurrentIndex.TabIndex = 1;
            this.lblCurrentIndex.Text = "0";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(175, 25);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(10, 13);
            this.label2.TabIndex = 2;
            this.label2.Text = ":";
            // 
            // txtInput
            // 
            this.txtInput.Location = new System.Drawing.Point(190, 22);
            this.txtInput.Name = "txtInput";
            this.txtInput.Size = new System.Drawing.Size(100, 20);
            this.txtInput.TabIndex = 3;
            // 
            // btnAdd
            // 
            this.btnAdd.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnAdd.Location = new System.Drawing.Point(300, 20);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(100, 25);
            this.btnAdd.TabIndex = 4;
            this.btnAdd.Text = "Добавить";
            this.btnAdd.UseVisualStyleBackColor = false;
            // 
            // progressBar
            // 
            this.progressBar.Location = new System.Drawing.Point(20, 60);
            this.progressBar.Maximum = 10;
            this.progressBar.Name = "progressBar";
            this.progressBar.Size = new System.Drawing.Size(450, 20);
            this.progressBar.Step = 1;
            this.progressBar.TabIndex = 5;
            // 
            // lblProgress
            // 
            this.lblProgress.AutoSize = true;
            this.lblProgress.Location = new System.Drawing.Point(20, 85);
            this.lblProgress.Name = "lblProgress";
            this.lblProgress.Size = new System.Drawing.Size(92, 13);
            this.lblProgress.TabIndex = 6;
            this.lblProgress.Text = "Введено: 0 из 10";
            // 
            // gbArray
            // 
            this.gbArray.Controls.Add(this.dgvArray);
            this.gbArray.Location = new System.Drawing.Point(20, 180);
            this.gbArray.Name = "gbArray";
            this.gbArray.Size = new System.Drawing.Size(490, 100);
            this.gbArray.TabIndex = 2;
            this.gbArray.TabStop = false;
            this.gbArray.Text = "Введенные элементы";
            // 
            // dgvArray
            // 
            this.dgvArray.AllowUserToAddRows = false;
            this.dgvArray.AllowUserToDeleteRows = false;
            this.dgvArray.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvArray.BackgroundColor = System.Drawing.SystemColors.ActiveCaption;
            this.dgvArray.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvArray.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.IndexColumn,
            this.ValueColumn});
            this.dgvArray.Location = new System.Drawing.Point(5, 20);
            this.dgvArray.Name = "dgvArray";
            this.dgvArray.ReadOnly = true;
            this.dgvArray.RowHeadersVisible = false;
            this.dgvArray.Size = new System.Drawing.Size(465, 70);
            this.dgvArray.TabIndex = 0;
            // 
            // IndexColumn
            // 
            this.IndexColumn.HeaderText = "Индекс";
            this.IndexColumn.Name = "IndexColumn";
            this.IndexColumn.ReadOnly = true;
            // 
            // ValueColumn
            // 
            this.ValueColumn.HeaderText = "Значение";
            this.ValueColumn.Name = "ValueColumn";
            this.ValueColumn.ReadOnly = true;
            // 
            // gbResult
            // 
            this.gbResult.Controls.Add(this.panelSum);
            this.gbResult.Location = new System.Drawing.Point(20, 290);
            this.gbResult.Name = "gbResult";
            this.gbResult.Size = new System.Drawing.Size(490, 80);
            this.gbResult.TabIndex = 3;
            this.gbResult.TabStop = false;
            this.gbResult.Text = "Результат";
            // 
            // panelSum
            // 
            this.panelSum.Controls.Add(this.lblSumInfo);
            this.panelSum.Controls.Add(this.txtSum);
            this.panelSum.Controls.Add(this.label3);
            this.panelSum.Location = new System.Drawing.Point(10, 20);
            this.panelSum.Name = "panelSum";
            this.panelSum.Size = new System.Drawing.Size(465, 50);
            this.panelSum.TabIndex = 0;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(10, 5);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(128, 13);
            this.label3.TabIndex = 0;
            this.label3.Text = "Сумма всех элементов:";
            // 
            // txtSum
            // 
            this.txtSum.Location = new System.Drawing.Point(180, 2);
            this.txtSum.Name = "txtSum";
            this.txtSum.ReadOnly = true;
            this.txtSum.Size = new System.Drawing.Size(100, 20);
            this.txtSum.TabIndex = 1;
            this.txtSum.Text = "0";
            // 
            // lblSumInfo
            // 
            this.lblSumInfo.AutoSize = true;
            this.lblSumInfo.Location = new System.Drawing.Point(290, 8);
            this.lblSumInfo.Name = "lblSumInfo";
            this.lblSumInfo.Size = new System.Drawing.Size(159, 13);
            this.lblSumInfo.TabIndex = 2;
            this.lblSumInfo.Text = "(дождитесь ввода всех чисел)";
            // 
            // gbControls
            // 
            this.gbControls.Controls.Add(this.btnClose);
            this.gbControls.Controls.Add(this.btnClear);
            this.gbControls.Controls.Add(this.btnCalculate);
            this.gbControls.Location = new System.Drawing.Point(20, 380);
            this.gbControls.Name = "gbControls";
            this.gbControls.Size = new System.Drawing.Size(490, 60);
            this.gbControls.TabIndex = 4;
            this.gbControls.TabStop = false;
            this.gbControls.Text = "Управление";
            // 
            // btnCalculate
            // 
            this.btnCalculate.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(255)))), ((int)(((byte)(128)))));
            this.btnCalculate.Enabled = false;
            this.btnCalculate.Location = new System.Drawing.Point(80, 20);
            this.btnCalculate.Name = "btnCalculate";
            this.btnCalculate.Size = new System.Drawing.Size(140, 25);
            this.btnCalculate.TabIndex = 0;
            this.btnCalculate.Text = "Вычислить сумму";
            this.btnCalculate.UseVisualStyleBackColor = false;
            // 
            // btnClear
            // 
            this.btnClear.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(128)))));
            this.btnClear.Location = new System.Drawing.Point(240, 20);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(100, 25);
            this.btnClear.TabIndex = 1;
            this.btnClear.Text = "Очистить";
            this.btnClear.UseVisualStyleBackColor = false;
            // 
            // btnClose
            // 
            this.btnClose.BackColor = System.Drawing.Color.Red;
            this.btnClose.Location = new System.Drawing.Point(360, 20);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(100, 25);
            this.btnClose.TabIndex = 2;
            this.btnClose.Text = "Закрыть";
            this.btnClose.UseVisualStyleBackColor = false;
            // 
            // Form6
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.gbControls);
            this.Controls.Add(this.gbResult);
            this.Controls.Add(this.gbArray);
            this.Controls.Add(this.gbInput);
            this.Controls.Add(this.lblTitle);
            this.Name = "Form6";
            this.Text = "Сумма элементов массива";
            this.Load += new System.EventHandler(this.Form6_Load);
            this.gbInput.ResumeLayout(false);
            this.gbInput.PerformLayout();
            this.gbArray.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvArray)).EndInit();
            this.gbResult.ResumeLayout(false);
            this.panelSum.ResumeLayout(false);
            this.panelSum.PerformLayout();
            this.gbControls.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.GroupBox gbInput;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.TextBox txtInput;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label lblCurrentIndex;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lblProgress;
        private System.Windows.Forms.ProgressBar progressBar;
        private System.Windows.Forms.GroupBox gbArray;
        private System.Windows.Forms.DataGridView dgvArray;
        private System.Windows.Forms.DataGridViewTextBoxColumn IndexColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn ValueColumn;
        private System.Windows.Forms.GroupBox gbResult;
        private System.Windows.Forms.Panel panelSum;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label lblSumInfo;
        private System.Windows.Forms.TextBox txtSum;
        private System.Windows.Forms.GroupBox gbControls;
        private System.Windows.Forms.Button btnCalculate;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Button btnClear;
    }
}