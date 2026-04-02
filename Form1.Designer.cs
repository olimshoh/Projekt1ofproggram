namespace Projekt1ofproggram
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.TextBox txtInput;
        private System.Windows.Forms.TextBox txtOutput;
        private System.Windows.Forms.GroupBox groupBoxParity;
        private System.Windows.Forms.RadioButton rbEven;
        private System.Windows.Forms.RadioButton rbOdd;
        private System.Windows.Forms.RadioButton rbBoth;
        private System.Windows.Forms.GroupBox groupBoxLength;
        private System.Windows.Forms.CheckBox cbMinLength;
        private System.Windows.Forms.CheckBox cbMaxLength;
        private System.Windows.Forms.Button btnProcess;
        private System.Windows.Forms.Label lblInput;
        private System.Windows.Forms.Label lblResult;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.txtInput = new System.Windows.Forms.TextBox();
            this.txtOutput = new System.Windows.Forms.TextBox();
            this.groupBoxParity = new System.Windows.Forms.GroupBox();
            this.rbEven = new System.Windows.Forms.RadioButton();
            this.rbOdd = new System.Windows.Forms.RadioButton();
            this.rbBoth = new System.Windows.Forms.RadioButton();
            this.groupBoxLength = new System.Windows.Forms.GroupBox();
            this.cbMinLength = new System.Windows.Forms.CheckBox();
            this.cbMaxLength = new System.Windows.Forms.CheckBox();
            this.btnProcess = new System.Windows.Forms.Button();
            this.lblInput = new System.Windows.Forms.Label();
            this.lblResult = new System.Windows.Forms.Label();
            this.groupBoxParity.SuspendLayout();
            this.groupBoxLength.SuspendLayout();
            this.SuspendLayout();

            // lblInput
            this.lblInput.AutoSize = true;
            this.lblInput.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblInput.Location = new System.Drawing.Point(12, 15);
            this.lblInput.Name = "lblInput";
            this.lblInput.Size = new System.Drawing.Size(138, 15);
            this.lblInput.Text = "Введите строку из слов:";

            // txtInput
            this.txtInput.Location = new System.Drawing.Point(12, 38);
            this.txtInput.Multiline = true;
            this.txtInput.Name = "txtInput";
            this.txtInput.Size = new System.Drawing.Size(360, 70);
            this.txtInput.TabIndex = 1;
            this.txtInput.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);

            // groupBoxParity
            this.groupBoxParity.Controls.Add(this.rbEven);
            this.groupBoxParity.Controls.Add(this.rbOdd);
            this.groupBoxParity.Controls.Add(this.rbBoth);
            this.groupBoxParity.Location = new System.Drawing.Point(12, 118);
            this.groupBoxParity.Name = "groupBoxParity";
            this.groupBoxParity.Size = new System.Drawing.Size(360, 100);
            this.groupBoxParity.TabIndex = 2;
            this.groupBoxParity.TabStop = false;
            this.groupBoxParity.Text = "Выберите слова по порядковому номеру:";

            // rbEven
            this.rbEven.AutoSize = true;
            this.rbEven.Checked = true;
            this.rbEven.Location = new System.Drawing.Point(10, 25);
            this.rbEven.Name = "rbEven";
            this.rbEven.Size = new System.Drawing.Size(66, 17);
            this.rbEven.TabIndex = 0;
            this.rbEven.TabStop = true;
            this.rbEven.Text = "Четные";
            this.rbEven.UseVisualStyleBackColor = true;

            // rbOdd
            this.rbOdd.AutoSize = true;
            this.rbOdd.Location = new System.Drawing.Point(10, 50);
            this.rbOdd.Name = "rbOdd";
            this.rbOdd.Size = new System.Drawing.Size(77, 17);
            this.rbOdd.TabIndex = 1;
            this.rbOdd.Text = "Нечетные";
            this.rbOdd.UseVisualStyleBackColor = true;

            // rbBoth
            this.rbBoth.AutoSize = true;
            this.rbBoth.Location = new System.Drawing.Point(10, 75);
            this.rbBoth.Name = "rbBoth";
            this.rbBoth.Size = new System.Drawing.Size(137, 17);
            this.rbBoth.TabIndex = 2;
            this.rbBoth.Text = "Четные и нечетные";
            this.rbBoth.UseVisualStyleBackColor = true;

            // groupBoxLength
            this.groupBoxLength.Controls.Add(this.cbMinLength);
            this.groupBoxLength.Controls.Add(this.cbMaxLength);
            this.groupBoxLength.Location = new System.Drawing.Point(12, 228);
            this.groupBoxLength.Name = "groupBoxLength";
            this.groupBoxLength.Size = new System.Drawing.Size(360, 70);
            this.groupBoxLength.TabIndex = 3;
            this.groupBoxLength.TabStop = false;
            this.groupBoxLength.Text = "Выберите тип длины:";

            // cbMinLength
            this.cbMinLength.AutoSize = true;
            this.cbMinLength.Checked = true;
            this.cbMinLength.CheckState = System.Windows.Forms.CheckState.Checked;
            this.cbMinLength.Location = new System.Drawing.Point(10, 25);
            this.cbMinLength.Name = "cbMinLength";
            this.cbMinLength.Size = new System.Drawing.Size(125, 17);
            this.cbMinLength.TabIndex = 0;
            this.cbMinLength.Text = "Минимальная длина";
            this.cbMinLength.UseVisualStyleBackColor = true;

            // cbMaxLength
            this.cbMaxLength.AutoSize = true;
            this.cbMaxLength.Location = new System.Drawing.Point(160, 25);
            this.cbMaxLength.Name = "cbMaxLength";
            this.cbMaxLength.Size = new System.Drawing.Size(131, 17);
            this.cbMaxLength.TabIndex = 1;
            this.cbMaxLength.Text = "Максимальная длина";
            this.cbMaxLength.UseVisualStyleBackColor = true;

            // lblResult
            this.lblResult.AutoSize = true;
            this.lblResult.Location = new System.Drawing.Point(12, 313);
            this.lblResult.Name = "lblResult";
            this.lblResult.Size = new System.Drawing.Size(54, 13);
            this.lblResult.Text = "Результат:";

            // txtOutput
            this.txtOutput.BackColor = System.Drawing.Color.White;
            this.txtOutput.Location = new System.Drawing.Point(12, 333);
            this.txtOutput.Name = "txtOutput";
            this.txtOutput.ReadOnly = true;
            this.txtOutput.Size = new System.Drawing.Size(360, 20);
            this.txtOutput.TabIndex = 5;
            this.txtOutput.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);

            // btnProcess
            this.btnProcess.Location = new System.Drawing.Point(12, 370);
            this.btnProcess.Name = "btnProcess";
            this.btnProcess.Size = new System.Drawing.Size(360, 35);
            this.btnProcess.TabIndex = 4;
            this.btnProcess.Text = "Обработать";
            this.btnProcess.UseVisualStyleBackColor = true;
            this.btnProcess.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.btnProcess.Click += new System.EventHandler(this.BtnProcess_Click);

            // Form1
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(384, 420);
            this.Controls.Add(this.txtOutput);
            this.Controls.Add(this.lblResult);
            this.Controls.Add(this.btnProcess);
            this.Controls.Add(this.groupBoxLength);
            this.Controls.Add(this.groupBoxParity);
            this.Controls.Add(this.txtInput);
            this.Controls.Add(this.lblInput);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Обработка строки - определение длины слов";
            this.groupBoxParity.ResumeLayout(false);
            this.groupBoxParity.PerformLayout();
            this.groupBoxLength.ResumeLayout(false);
            this.groupBoxLength.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}