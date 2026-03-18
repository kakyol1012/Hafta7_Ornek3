namespace Hafta7_Ornek3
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
            rbKirmizi = new RadioButton();
            rbMavi = new RadioButton();
            rbYesil = new RadioButton();
            panel1 = new Panel();
            checkBox2 = new CheckBox();
            checkBox1 = new CheckBox();
            panel2 = new Panel();
            groupBox1 = new GroupBox();
            checkBox5 = new CheckBox();
            checkBox4 = new CheckBox();
            checkBox3 = new CheckBox();
            listBox1 = new ListBox();
            textBox1 = new TextBox();
            button1 = new Button();
            panel1.SuspendLayout();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // rbKirmizi
            // 
            rbKirmizi.AutoSize = true;
            rbKirmizi.Font = new Font("Segoe UI", 18F);
            rbKirmizi.Location = new Point(70, 65);
            rbKirmizi.Name = "rbKirmizi";
            rbKirmizi.Size = new Size(104, 36);
            rbKirmizi.TabIndex = 0;
            rbKirmizi.TabStop = true;
            rbKirmizi.Text = "Kırmıız";
            rbKirmizi.UseVisualStyleBackColor = true;
            rbKirmizi.CheckedChanged += rbKirmizi_CheckedChanged;
            // 
            // rbMavi
            // 
            rbMavi.AutoSize = true;
            rbMavi.Font = new Font("Segoe UI", 18F);
            rbMavi.Location = new Point(70, 112);
            rbMavi.Name = "rbMavi";
            rbMavi.Size = new Size(87, 36);
            rbMavi.TabIndex = 1;
            rbMavi.TabStop = true;
            rbMavi.Text = "MAvi";
            rbMavi.UseVisualStyleBackColor = true;
            rbMavi.CheckedChanged += rbMavi_CheckedChanged;
            // 
            // rbYesil
            // 
            rbYesil.AutoSize = true;
            rbYesil.Font = new Font("Segoe UI", 18F);
            rbYesil.Location = new Point(70, 154);
            rbYesil.Name = "rbYesil";
            rbYesil.Size = new Size(78, 36);
            rbYesil.TabIndex = 2;
            rbYesil.TabStop = true;
            rbYesil.Text = "Yeşil";
            rbYesil.UseVisualStyleBackColor = true;
            rbYesil.CheckedChanged += rbYesil_CheckedChanged;
            // 
            // panel1
            // 
            panel1.Controls.Add(checkBox2);
            panel1.Controls.Add(checkBox1);
            panel1.Location = new Point(282, 68);
            panel1.Name = "panel1";
            panel1.Size = new Size(363, 164);
            panel1.TabIndex = 3;
            // 
            // checkBox2
            // 
            checkBox2.AutoSize = true;
            checkBox2.Location = new Point(116, 72);
            checkBox2.Name = "checkBox2";
            checkBox2.Size = new Size(82, 19);
            checkBox2.TabIndex = 1;
            checkBox2.Text = "checkBox2";
            checkBox2.UseVisualStyleBackColor = true;
            // 
            // checkBox1
            // 
            checkBox1.AutoSize = true;
            checkBox1.Location = new Point(118, 40);
            checkBox1.Name = "checkBox1";
            checkBox1.Size = new Size(82, 19);
            checkBox1.TabIndex = 0;
            checkBox1.Text = "checkBox1";
            checkBox1.UseVisualStyleBackColor = true;
            // 
            // panel2
            // 
            panel2.Location = new Point(36, 48);
            panel2.Name = "panel2";
            panel2.Size = new Size(200, 182);
            panel2.TabIndex = 4;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(checkBox5);
            groupBox1.Controls.Add(checkBox4);
            groupBox1.Controls.Add(checkBox3);
            groupBox1.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 162);
            groupBox1.Location = new Point(36, 294);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(200, 166);
            groupBox1.TabIndex = 5;
            groupBox1.TabStop = false;
            groupBox1.Text = "groupBox1";
            // 
            // checkBox5
            // 
            checkBox5.AutoSize = true;
            checkBox5.Location = new Point(30, 107);
            checkBox5.Name = "checkBox5";
            checkBox5.Size = new Size(113, 36);
            checkBox5.TabIndex = 9;
            checkBox5.Text = "DEFTER";
            checkBox5.UseVisualStyleBackColor = true;
            checkBox5.CheckedChanged += checkBox5_CheckedChanged;
            // 
            // checkBox4
            // 
            checkBox4.AutoSize = true;
            checkBox4.Location = new Point(30, 77);
            checkBox4.Name = "checkBox4";
            checkBox4.Size = new Size(84, 36);
            checkBox4.TabIndex = 9;
            checkBox4.Text = "SİLGİ";
            checkBox4.UseVisualStyleBackColor = true;
            checkBox4.CheckedChanged += checkBox4_CheckedChanged;
            // 
            // checkBox3
            // 
            checkBox3.AutoSize = true;
            checkBox3.Location = new Point(30, 42);
            checkBox3.Name = "checkBox3";
            checkBox3.Size = new Size(107, 36);
            checkBox3.TabIndex = 9;
            checkBox3.Text = "KALEM";
            checkBox3.UseVisualStyleBackColor = true;
            checkBox3.CheckedChanged += checkBox3_CheckedChanged;
            // 
            // listBox1
            // 
            listBox1.Font = new Font("Segoe UI", 18F);
            listBox1.FormattingEnabled = true;
            listBox1.Location = new Point(282, 300);
            listBox1.Name = "listBox1";
            listBox1.Size = new Size(363, 196);
            listBox1.TabIndex = 6;
            // 
            // textBox1
            // 
            textBox1.Font = new Font("Segoe UI", 18F);
            textBox1.Location = new Point(694, 303);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(154, 39);
            textBox1.TabIndex = 7;
            // 
            // button1
            // 
            button1.Font = new Font("Segoe UI", 18F);
            button1.Location = new Point(694, 371);
            button1.Name = "button1";
            button1.Size = new Size(154, 66);
            button1.TabIndex = 8;
            button1.Text = "Ekle";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(899, 525);
            Controls.Add(button1);
            Controls.Add(textBox1);
            Controls.Add(listBox1);
            Controls.Add(groupBox1);
            Controls.Add(panel1);
            Controls.Add(rbYesil);
            Controls.Add(rbMavi);
            Controls.Add(rbKirmizi);
            Controls.Add(panel2);
            Name = "Form1";
            Text = "Form1";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private RadioButton rbKirmizi;
        private RadioButton rbMavi;
        private RadioButton rbYesil;
        private Panel panel1;
        private Panel panel2;
        private CheckBox checkBox2;
        private CheckBox checkBox1;
        private GroupBox groupBox1;
        private ListBox listBox1;
        private TextBox textBox1;
        private Button button1;
        private CheckBox checkBox5;
        private CheckBox checkBox4;
        private CheckBox checkBox3;
    }
}
