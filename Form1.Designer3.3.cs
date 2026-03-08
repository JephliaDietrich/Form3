namespace PracticeWork3._2
{
    partial class Form1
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
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.nudAmount1 = new System.Windows.Forms.NumericUpDown();
            this.calculate = new System.Windows.Forms.Button();
            this.Clear = new System.Windows.Forms.Button();
            this.txtResults = new System.Windows.Forms.TextBox();
            this.chkLight = new System.Windows.Forms.CheckBox();
            this.chkDark = new System.Windows.Forms.CheckBox();
            this.nudAmount2 = new System.Windows.Forms.NumericUpDown();
            this.label1 = new System.Windows.Forms.Label();
            this.txtPriceLight = new System.Windows.Forms.TextBox();
            this.txtPriceDark = new System.Windows.Forms.TextBox();
            ((System.ComponentModel.ISupportInitialize)(this.nudAmount1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudAmount2)).BeginInit();
            this.SuspendLayout();
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label2.Location = new System.Drawing.Point(59, 38);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(1111, 32);
            this.label2.TabIndex = 2;
            this.label2.Text = "Виберіть товар. При замовлені більше 20 одиниць товару, надається знижка - 15%";
            this.label2.Click += new System.EventHandler(this.label2_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label3.Location = new System.Drawing.Point(275, 127);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(96, 25);
            this.label3.TabIndex = 3;
            this.label3.Text = "Кількість";
            // 
            // nudAmount1
            // 
            this.nudAmount1.Location = new System.Drawing.Point(280, 188);
            this.nudAmount1.Name = "nudAmount1";
            this.nudAmount1.Size = new System.Drawing.Size(86, 22);
            this.nudAmount1.TabIndex = 4;
            this.nudAmount1.ValueChanged += new System.EventHandler(this.nudAmount_ValueChanged);
            // 
            // calculate
            // 
            this.calculate.Location = new System.Drawing.Point(374, 412);
            this.calculate.Name = "calculate";
            this.calculate.Size = new System.Drawing.Size(166, 56);
            this.calculate.TabIndex = 5;
            this.calculate.Text = "Розрахувати";
            this.calculate.UseVisualStyleBackColor = true;
            this.calculate.Click += new System.EventHandler(this.calculate_Click);
            // 
            // Clear
            // 
            this.Clear.Location = new System.Drawing.Point(657, 412);
            this.Clear.Name = "Clear";
            this.Clear.Size = new System.Drawing.Size(166, 56);
            this.Clear.TabIndex = 6;
            this.Clear.Text = "Очистити";
            this.Clear.UseVisualStyleBackColor = true;
            this.Clear.Click += new System.EventHandler(this.Clear_Click);
            // 
            // txtResults
            // 
            this.txtResults.Location = new System.Drawing.Point(769, 127);
            this.txtResults.Multiline = true;
            this.txtResults.Name = "txtResults";
            this.txtResults.Size = new System.Drawing.Size(382, 229);
            this.txtResults.TabIndex = 7;
            this.txtResults.TextChanged += new System.EventHandler(this.txtResults_TextChanged);
            // 
            // chkLight
            // 
            this.chkLight.AutoSize = true;
            this.chkLight.Font = new System.Drawing.Font("Microsoft Sans Serif", 19.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.chkLight.Location = new System.Drawing.Point(65, 171);
            this.chkLight.Name = "chkLight";
            this.chkLight.Size = new System.Drawing.Size(144, 43);
            this.chkLight.TabIndex = 8;
            this.chkLight.Text = "Світле";
            this.chkLight.UseVisualStyleBackColor = true;
            // 
            // chkDark
            // 
            this.chkDark.AutoSize = true;
            this.chkDark.Font = new System.Drawing.Font("Microsoft Sans Serif", 19.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.chkDark.Location = new System.Drawing.Point(65, 224);
            this.chkDark.Name = "chkDark";
            this.chkDark.Size = new System.Drawing.Size(141, 43);
            this.chkDark.TabIndex = 9;
            this.chkDark.Text = "Темне";
            this.chkDark.UseVisualStyleBackColor = true;
            // 
            // nudAmount2
            // 
            this.nudAmount2.Location = new System.Drawing.Point(280, 241);
            this.nudAmount2.Name = "nudAmount2";
            this.nudAmount2.Size = new System.Drawing.Size(86, 22);
            this.nudAmount2.TabIndex = 10;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label1.Location = new System.Drawing.Point(432, 123);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(233, 25);
            this.label1.TabIndex = 11;
            this.label1.Text = "Ціна за одиницю товару";
            // 
            // txtPriceLight
            // 
            this.txtPriceLight.Location = new System.Drawing.Point(481, 188);
            this.txtPriceLight.Name = "txtPriceLight";
            this.txtPriceLight.ReadOnly = true;
            this.txtPriceLight.Size = new System.Drawing.Size(116, 22);
            this.txtPriceLight.TabIndex = 12;
            // 
            // txtPriceDark
            // 
            this.txtPriceDark.Location = new System.Drawing.Point(481, 240);
            this.txtPriceDark.Name = "txtPriceDark";
            this.txtPriceDark.ReadOnly = true;
            this.txtPriceDark.Size = new System.Drawing.Size(116, 22);
            this.txtPriceDark.TabIndex = 13;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1195, 527);
            this.Controls.Add(this.txtPriceDark);
            this.Controls.Add(this.txtPriceLight);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.nudAmount2);
            this.Controls.Add(this.chkDark);
            this.Controls.Add(this.chkLight);
            this.Controls.Add(this.txtResults);
            this.Controls.Add(this.Clear);
            this.Controls.Add(this.calculate);
            this.Controls.Add(this.nudAmount1);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Name = "Form1";
            this.Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)(this.nudAmount1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudAmount2)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.NumericUpDown nudAmount1;
        private System.Windows.Forms.Button calculate;
        private System.Windows.Forms.Button Clear;
        private System.Windows.Forms.TextBox txtResults;
        private System.Windows.Forms.CheckBox chkLight;
        private System.Windows.Forms.CheckBox chkDark;
        private System.Windows.Forms.NumericUpDown nudAmount2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtPriceLight;
        private System.Windows.Forms.TextBox txtPriceDark;
    }
}

