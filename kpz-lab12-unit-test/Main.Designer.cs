namespace kpz_lab12_unit_test
{
    partial class Main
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
            this.tbString = new System.Windows.Forms.TextBox();
            this.lString = new System.Windows.Forms.Label();
            this.lIntegerCount = new System.Windows.Forms.Label();
            this.tbIntegerCount = new System.Windows.Forms.TextBox();
            this.btnCountInteger = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // tbString
            // 
            this.tbString.Location = new System.Drawing.Point(64, 71);
            this.tbString.Name = "tbString";
            this.tbString.Size = new System.Drawing.Size(298, 20);
            this.tbString.TabIndex = 0;
            // 
            // lString
            // 
            this.lString.AutoSize = true;
            this.lString.Location = new System.Drawing.Point(61, 55);
            this.lString.Name = "lString";
            this.lString.Size = new System.Drawing.Size(34, 13);
            this.lString.TabIndex = 1;
            this.lString.Text = "String";
            // 
            // lIntegerCount
            // 
            this.lIntegerCount.AutoSize = true;
            this.lIntegerCount.Location = new System.Drawing.Point(61, 97);
            this.lIntegerCount.Name = "lIntegerCount";
            this.lIntegerCount.Size = new System.Drawing.Size(45, 13);
            this.lIntegerCount.TabIndex = 3;
            this.lIntegerCount.Text = "Integers";
            // 
            // tbIntegerCount
            // 
            this.tbIntegerCount.Location = new System.Drawing.Point(64, 113);
            this.tbIntegerCount.Name = "tbIntegerCount";
            this.tbIntegerCount.ReadOnly = true;
            this.tbIntegerCount.Size = new System.Drawing.Size(298, 20);
            this.tbIntegerCount.TabIndex = 2;
            // 
            // btnCountInteger
            // 
            this.btnCountInteger.Location = new System.Drawing.Point(64, 139);
            this.btnCountInteger.Name = "btnCountInteger";
            this.btnCountInteger.Size = new System.Drawing.Size(298, 23);
            this.btnCountInteger.TabIndex = 4;
            this.btnCountInteger.Text = "Count";
            this.btnCountInteger.UseVisualStyleBackColor = true;
            this.btnCountInteger.Click += new System.EventHandler(this.btnCountInteger_Click);
            // 
            // Main
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(429, 233);
            this.Controls.Add(this.btnCountInteger);
            this.Controls.Add(this.lIntegerCount);
            this.Controls.Add(this.tbIntegerCount);
            this.Controls.Add(this.lString);
            this.Controls.Add(this.tbString);
            this.Name = "Main";
            this.Text = "Count Integer";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox tbString;
        private System.Windows.Forms.Label lString;
        private System.Windows.Forms.Label lIntegerCount;
        private System.Windows.Forms.TextBox tbIntegerCount;
        private System.Windows.Forms.Button btnCountInteger;
    }
}

