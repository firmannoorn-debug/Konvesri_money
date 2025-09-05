namespace Konversi_Money
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            txtbox = new TextBox();
            cmboutput = new ComboBox();
            txthasil = new TextBox();
            lbl2 = new Label();
            btnconvert = new Button();
            cmbinput = new ComboBox();
            lblnominal = new Label();
            SuspendLayout();
            // 
            // txtbox
            // 
            txtbox.Location = new Point(214, 115);
            txtbox.Name = "txtbox";
            txtbox.Size = new Size(273, 27);
            txtbox.TabIndex = 0;
            txtbox.TextChanged += txtbox_TextChanged;
            // 
            // cmboutput
            // 
            cmboutput.FormattingEnabled = true;
            cmboutput.Items.AddRange(new object[] { "EUR", "USD", "IDR" });
            cmboutput.Location = new Point(420, 193);
            cmboutput.Name = "cmboutput";
            cmboutput.Size = new Size(151, 28);
            cmboutput.TabIndex = 2;
            cmboutput.SelectedIndexChanged += cmdbox_SelectedIndexChanged;
            // 
            // txthasil
            // 
            txthasil.Location = new Point(196, 239);
            txthasil.Multiline = true;
            txthasil.Name = "txthasil";
            txthasil.Size = new Size(306, 70);
            txthasil.TabIndex = 3;
            txthasil.TextChanged += txthasil_TextChanged;
            // 
            // lbl2
            // 
            lbl2.AutoSize = true;
            lbl2.BackColor = Color.LavenderBlush;
            lbl2.Location = new Point(304, 196);
            lbl2.Name = "lbl2";
            lbl2.Size = new Size(101, 20);
            lbl2.TabIndex = 5;
            lbl2.Text = "Ke mata uang";
            // 
            // btnconvert
            // 
            btnconvert.Location = new Point(261, 339);
            btnconvert.Name = "btnconvert";
            btnconvert.Size = new Size(156, 51);
            btnconvert.TabIndex = 6;
            btnconvert.Text = "Convert";
            btnconvert.UseVisualStyleBackColor = true;
            btnconvert.Click += btnconvert_Click;
            // 
            // cmbinput
            // 
            cmbinput.FormattingEnabled = true;
            cmbinput.Items.AddRange(new object[] { "UER", "IDR", "USD" });
            cmbinput.Location = new Point(133, 193);
            cmbinput.Name = "cmbinput";
            cmbinput.Size = new Size(151, 28);
            cmbinput.TabIndex = 7;
            cmbinput.SelectedIndexChanged += comboBox1_SelectedIndexChanged;
            // 
            // lblnominal
            // 
            lblnominal.AutoSize = true;
            lblnominal.Location = new Point(214, 82);
            lblnominal.Name = "lblnominal";
            lblnominal.Size = new Size(105, 20);
            lblnominal.TabIndex = 8;
            lblnominal.Text = "Nominal Uang";
            lblnominal.Click += label1_Click_1;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.DarkOrchid;
            ClientSize = new Size(876, 485);
            Controls.Add(lblnominal);
            Controls.Add(cmbinput);
            Controls.Add(btnconvert);
            Controls.Add(lbl2);
            Controls.Add(txthasil);
            Controls.Add(cmboutput);
            Controls.Add(txtbox);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtbox;
        private ComboBox cmboutput;
        private TextBox txthasil;
        private Label lbl2;
        private Button btnconvert;
        private ComboBox cmbinput;
        private Label lblnominal;
    }
}
