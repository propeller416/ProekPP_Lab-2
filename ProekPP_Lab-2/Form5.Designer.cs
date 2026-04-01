namespace PR2
{
    partial class Form5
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
            this.lblRange = new System.Windows.Forms.Label();
            this.btnCreate = new System.Windows.Forms.Button();
            this.txtSize = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.gbArray = new System.Windows.Forms.GroupBox();
            this.lblArrayInfo = new System.Windows.Forms.Label();
            this.txtArray = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.gbResults = new System.Windows.Forms.GroupBox();
            this.panelMin = new System.Windows.Forms.Panel();
            this.lblMinPosition = new System.Windows.Forms.Label();
            this.txtMinIndex = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.txtMinValue = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.panelMax = new System.Windows.Forms.Panel();
            this.lblMaxPosition = new System.Windows.Forms.Label();
            this.txtMaxIndex = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.txtMaxValue = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.gbInfo = new System.Windows.Forms.GroupBox();
            this.lblFirstLast = new System.Windows.Forms.Label();
            this.panelButtons = new System.Windows.Forms.Panel();
            this.btnClose = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.btnFind = new System.Windows.Forms.Button();
            this.gbInput.SuspendLayout();
            this.gbArray.SuspendLayout();
            this.gbResults.SuspendLayout();
            this.panelMin.SuspendLayout();
            this.panelMax.SuspendLayout();
            this.gbInfo.SuspendLayout();
            this.panelButtons.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Location = new System.Drawing.Point(20, 10);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(318, 13);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "ПОИСК МАКСИМАЛЬНОГО И МИНИМАЛЬНОГО ЭЛЕМЕНТА";
            // 
            // gbInput
            // 
            this.gbInput.Controls.Add(this.lblRange);
            this.gbInput.Controls.Add(this.btnCreate);
            this.gbInput.Controls.Add(this.txtSize);
            this.gbInput.Controls.Add(this.label1);
            this.gbInput.Location = new System.Drawing.Point(20, 50);
            this.gbInput.Name = "gbInput";
            this.gbInput.Size = new System.Drawing.Size(540, 80);
            this.gbInput.TabIndex = 1;
            this.gbInput.TabStop = false;
            this.gbInput.Text = "Ввод размера массива";
            // 
            // lblRange
            // 
            this.lblRange.AutoSize = true;
            this.lblRange.Location = new System.Drawing.Point(420, 25);
            this.lblRange.Name = "lblRange";
            this.lblRange.Size = new System.Drawing.Size(94, 13);
            this.lblRange.TabIndex = 3;
            this.lblRange.Text = "(диапазон: 1-100)";
            // 
            // btnCreate
            // 
            this.btnCreate.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnCreate.Location = new System.Drawing.Point(270, 20);
            this.btnCreate.Name = "btnCreate";
            this.btnCreate.Size = new System.Drawing.Size(140, 25);
            this.btnCreate.TabIndex = 2;
            this.btnCreate.Text = "Создать массив";
            this.btnCreate.UseVisualStyleBackColor = false;
            // 
            // txtSize
            // 
            this.txtSize.Location = new System.Drawing.Point(170, 22);
            this.txtSize.Name = "txtSize";
            this.txtSize.Size = new System.Drawing.Size(80, 20);
            this.txtSize.TabIndex = 1;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(10, 25);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(151, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "Введите размер массива N:";
            // 
            // gbArray
            // 
            this.gbArray.Controls.Add(this.lblArrayInfo);
            this.gbArray.Controls.Add(this.txtArray);
            this.gbArray.Controls.Add(this.label2);
            this.gbArray.Location = new System.Drawing.Point(20, 140);
            this.gbArray.Name = "gbArray";
            this.gbArray.Size = new System.Drawing.Size(540, 100);
            this.gbArray.TabIndex = 2;
            this.gbArray.TabStop = false;
            this.gbArray.Text = "Сгенерированный массив";
            // 
            // lblArrayInfo
            // 
            this.lblArrayInfo.AutoSize = true;
            this.lblArrayInfo.Location = new System.Drawing.Point(10, 70);
            this.lblArrayInfo.Name = "lblArrayInfo";
            this.lblArrayInfo.Size = new System.Drawing.Size(105, 13);
            this.lblArrayInfo.TabIndex = 2;
            this.lblArrayInfo.Text = "Размер массива: 0";
            // 
            // txtArray
            // 
            this.txtArray.Location = new System.Drawing.Point(10, 45);
            this.txtArray.Name = "txtArray";
            this.txtArray.ReadOnly = true;
            this.txtArray.Size = new System.Drawing.Size(515, 20);
            this.txtArray.TabIndex = 1;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(10, 25);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(109, 13);
            this.label2.TabIndex = 0;
            this.label2.Text = "Элементы массива:";
            // 
            // gbResults
            // 
            this.gbResults.Controls.Add(this.panelMin);
            this.gbResults.Controls.Add(this.panelMax);
            this.gbResults.Location = new System.Drawing.Point(20, 250);
            this.gbResults.Name = "gbResults";
            this.gbResults.Size = new System.Drawing.Size(540, 150);
            this.gbResults.TabIndex = 3;
            this.gbResults.TabStop = false;
            this.gbResults.Text = "Результаты поиска";
            // 
            // panelMin
            // 
            this.panelMin.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.panelMin.Controls.Add(this.lblMinPosition);
            this.panelMin.Controls.Add(this.txtMinIndex);
            this.panelMin.Controls.Add(this.label8);
            this.panelMin.Controls.Add(this.txtMinValue);
            this.panelMin.Controls.Add(this.label7);
            this.panelMin.Controls.Add(this.label6);
            this.panelMin.Location = new System.Drawing.Point(280, 25);
            this.panelMin.Name = "panelMin";
            this.panelMin.Size = new System.Drawing.Size(240, 110);
            this.panelMin.TabIndex = 1;
            // 
            // lblMinPosition
            // 
            this.lblMinPosition.AutoSize = true;
            this.lblMinPosition.Location = new System.Drawing.Point(10, 85);
            this.lblMinPosition.Name = "lblMinPosition";
            this.lblMinPosition.Size = new System.Drawing.Size(111, 13);
            this.lblMinPosition.TabIndex = 5;
            this.lblMinPosition.Text = "(позиция в массиве)";
            // 
            // txtMinIndex
            // 
            this.txtMinIndex.Location = new System.Drawing.Point(80, 57);
            this.txtMinIndex.Name = "txtMinIndex";
            this.txtMinIndex.ReadOnly = true;
            this.txtMinIndex.Size = new System.Drawing.Size(60, 20);
            this.txtMinIndex.TabIndex = 4;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(10, 60);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(48, 13);
            this.label8.TabIndex = 3;
            this.label8.Text = "Индекс:";
            // 
            // txtMinValue
            // 
            this.txtMinValue.Location = new System.Drawing.Point(80, 32);
            this.txtMinValue.Name = "txtMinValue";
            this.txtMinValue.ReadOnly = true;
            this.txtMinValue.Size = new System.Drawing.Size(60, 20);
            this.txtMinValue.TabIndex = 2;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(10, 35);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(58, 13);
            this.label7.TabIndex = 1;
            this.label7.Text = "Значение:";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(10, 10);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(126, 13);
            this.label6.TabIndex = 0;
            this.label6.Text = "Минимальный элемент";
            // 
            // panelMax
            // 
            this.panelMax.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.panelMax.Controls.Add(this.lblMaxPosition);
            this.panelMax.Controls.Add(this.txtMaxIndex);
            this.panelMax.Controls.Add(this.label5);
            this.panelMax.Controls.Add(this.txtMaxValue);
            this.panelMax.Controls.Add(this.label4);
            this.panelMax.Controls.Add(this.label3);
            this.panelMax.Location = new System.Drawing.Point(20, 25);
            this.panelMax.Name = "panelMax";
            this.panelMax.Size = new System.Drawing.Size(240, 110);
            this.panelMax.TabIndex = 0;
            // 
            // lblMaxPosition
            // 
            this.lblMaxPosition.AutoSize = true;
            this.lblMaxPosition.Location = new System.Drawing.Point(10, 85);
            this.lblMaxPosition.Name = "lblMaxPosition";
            this.lblMaxPosition.Size = new System.Drawing.Size(111, 13);
            this.lblMaxPosition.TabIndex = 5;
            this.lblMaxPosition.Text = "(позиция в массиве)";
            // 
            // txtMaxIndex
            // 
            this.txtMaxIndex.Location = new System.Drawing.Point(80, 57);
            this.txtMaxIndex.MinimumSize = new System.Drawing.Size(60, 20);
            this.txtMaxIndex.Name = "txtMaxIndex";
            this.txtMaxIndex.ReadOnly = true;
            this.txtMaxIndex.Size = new System.Drawing.Size(60, 20);
            this.txtMaxIndex.TabIndex = 4;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(10, 60);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(48, 13);
            this.label5.TabIndex = 3;
            this.label5.Text = "Индекс:";
            // 
            // txtMaxValue
            // 
            this.txtMaxValue.Location = new System.Drawing.Point(80, 32);
            this.txtMaxValue.Name = "txtMaxValue";
            this.txtMaxValue.ReadOnly = true;
            this.txtMaxValue.Size = new System.Drawing.Size(60, 20);
            this.txtMaxValue.TabIndex = 2;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(10, 35);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(58, 13);
            this.label4.TabIndex = 1;
            this.label4.Text = "Значение:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(10, 10);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(132, 13);
            this.label3.TabIndex = 0;
            this.label3.Text = "Максимальный элемент";
            // 
            // gbInfo
            // 
            this.gbInfo.Controls.Add(this.lblFirstLast);
            this.gbInfo.Location = new System.Drawing.Point(20, 410);
            this.gbInfo.Name = "gbInfo";
            this.gbInfo.Size = new System.Drawing.Size(540, 50);
            this.gbInfo.TabIndex = 4;
            this.gbInfo.TabStop = false;
            this.gbInfo.Text = "Дополнительная информация";
            // 
            // lblFirstLast
            // 
            this.lblFirstLast.AutoSize = true;
            this.lblFirstLast.Location = new System.Drawing.Point(20, 20);
            this.lblFirstLast.Name = "lblFirstLast";
            this.lblFirstLast.Size = new System.Drawing.Size(227, 13);
            this.lblFirstLast.TabIndex = 0;
            this.lblFirstLast.Text = "Первый элемент: — | Последний элемент: —";
            // 
            // panelButtons
            // 
            this.panelButtons.Controls.Add(this.btnClose);
            this.panelButtons.Controls.Add(this.btnClear);
            this.panelButtons.Controls.Add(this.btnFind);
            this.panelButtons.Location = new System.Drawing.Point(20, 470);
            this.panelButtons.Name = "panelButtons";
            this.panelButtons.Size = new System.Drawing.Size(540, 40);
            this.panelButtons.TabIndex = 5;
            // 
            // btnClose
            // 
            this.btnClose.BackColor = System.Drawing.Color.Red;
            this.btnClose.Location = new System.Drawing.Point(410, 5);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(100, 30);
            this.btnClose.TabIndex = 2;
            this.btnClose.Text = "Закрыть";
            this.btnClose.UseVisualStyleBackColor = false;
            // 
            // btnClear
            // 
            this.btnClear.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(128)))));
            this.btnClear.Location = new System.Drawing.Point(290, 5);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(100, 30);
            this.btnClear.TabIndex = 1;
            this.btnClear.Text = "Очистить";
            this.btnClear.UseVisualStyleBackColor = false;
            // 
            // btnFind
            // 
            this.btnFind.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(255)))), ((int)(((byte)(128)))));
            this.btnFind.Enabled = false;
            this.btnFind.Location = new System.Drawing.Point(120, 5);
            this.btnFind.Name = "btnFind";
            this.btnFind.Size = new System.Drawing.Size(150, 30);
            this.btnFind.TabIndex = 0;
            this.btnFind.Text = "Найти мин и макс";
            this.btnFind.UseVisualStyleBackColor = false;
            // 
            // Form5
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.ClientSize = new System.Drawing.Size(804, 521);
            this.Controls.Add(this.panelButtons);
            this.Controls.Add(this.gbInfo);
            this.Controls.Add(this.gbResults);
            this.Controls.Add(this.gbArray);
            this.Controls.Add(this.gbInput);
            this.Controls.Add(this.lblTitle);
            this.Name = "Form5";
            this.Text = "Поиск максимума и минимума";
            this.Load += new System.EventHandler(this.Form5_Load);
            this.gbInput.ResumeLayout(false);
            this.gbInput.PerformLayout();
            this.gbArray.ResumeLayout(false);
            this.gbArray.PerformLayout();
            this.gbResults.ResumeLayout(false);
            this.panelMin.ResumeLayout(false);
            this.panelMin.PerformLayout();
            this.panelMax.ResumeLayout(false);
            this.panelMax.PerformLayout();
            this.gbInfo.ResumeLayout(false);
            this.gbInfo.PerformLayout();
            this.panelButtons.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.GroupBox gbInput;
        private System.Windows.Forms.Label lblRange;
        private System.Windows.Forms.Button btnCreate;
        private System.Windows.Forms.TextBox txtSize;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.GroupBox gbArray;
        private System.Windows.Forms.Label lblArrayInfo;
        private System.Windows.Forms.TextBox txtArray;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.GroupBox gbResults;
        private System.Windows.Forms.Panel panelMax;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtMaxIndex;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txtMaxValue;
        private System.Windows.Forms.Label lblMaxPosition;
        private System.Windows.Forms.Panel panelMin;
        private System.Windows.Forms.TextBox txtMinIndex;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.TextBox txtMinValue;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label lblMinPosition;
        private System.Windows.Forms.GroupBox gbInfo;
        private System.Windows.Forms.Label lblFirstLast;
        private System.Windows.Forms.Panel panelButtons;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Button btnFind;
    }
}