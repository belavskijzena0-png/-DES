namespace WinFormsApp1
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
            label1 = new Label();
            textBox1 = new TextBox();
            button = new Button();
            textBox2 = new TextBox();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            button1 = new Button();
            label5 = new Label();
            label6 = new Label();
            textBox3 = new TextBox();
            label7 = new Label();
            button2 = new Button();
            label8 = new Label();
            label9 = new Label();
            label10 = new Label();
            button3 = new Button();
            label11 = new Label();
            SuspendLayout();
            // 
            // label1
            // 
            label1.BackColor = SystemColors.ButtonHighlight;
            label1.BorderStyle = BorderStyle.FixedSingle;
            label1.Font = new Font("Times New Roman", 7.8F, FontStyle.Regular, GraphicsUnit.Point, 204);
            label1.Location = new Point(241, 211);
            label1.Name = "label1";
            label1.Size = new Size(361, 197);
            label1.TabIndex = 0;
            // 
            // textBox1
            // 
            textBox1.Font = new Font("Times New Roman", 16.2F, FontStyle.Regular, GraphicsUnit.Point, 204);
            textBox1.Location = new Point(303, 73);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(255, 39);
            textBox1.TabIndex = 1;
            textBox1.Text = "DESlab10";
            // 
            // button
            // 
            button.BackColor = SystemColors.ActiveBorder;
            button.Location = new Point(350, 127);
            button.Name = "button";
            button.Size = new Size(162, 63);
            button.TabIndex = 2;
            button.Text = "Получить ключи";
            button.UseVisualStyleBackColor = false;
            button.Click += button_Click;
            // 
            // textBox2
            // 
            textBox2.Font = new Font("Times New Roman", 16.2F, FontStyle.Regular, GraphicsUnit.Point, 204);
            textBox2.Location = new Point(766, 73);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(255, 39);
            textBox2.TabIndex = 3;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Times New Roman", 16.2F, FontStyle.Regular, GraphicsUnit.Point, 204);
            label2.Location = new Point(323, 27);
            label2.Name = "label2";
            label2.Size = new Size(212, 33);
            label2.TabIndex = 4;
            label2.Text = "Исходный ключ:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Times New Roman", 16.2F, FontStyle.Regular, GraphicsUnit.Point, 204);
            label3.Location = new Point(734, 27);
            label3.Name = "label3";
            label3.Size = new Size(352, 33);
            label3.TabIndex = 5;
            label3.Text = "Введите номер ключа 1 - 16:";
            // 
            // label4
            // 
            label4.BackColor = SystemColors.ButtonHighlight;
            label4.BorderStyle = BorderStyle.FixedSingle;
            label4.Font = new Font("Times New Roman", 7.8F, FontStyle.Regular, GraphicsUnit.Point, 204);
            label4.Location = new Point(697, 211);
            label4.Name = "label4";
            label4.Size = new Size(361, 197);
            label4.TabIndex = 6;
            // 
            // button1
            // 
            button1.BackColor = SystemColors.ActiveBorder;
            button1.Location = new Point(808, 127);
            button1.Name = "button1";
            button1.Size = new Size(162, 63);
            button1.TabIndex = 7;
            button1.Text = "Получить ключ";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // label5
            // 
            label5.BackColor = SystemColors.ButtonHighlight;
            label5.BorderStyle = BorderStyle.FixedSingle;
            label5.Font = new Font("Times New Roman", 7.8F, FontStyle.Regular, GraphicsUnit.Point, 204);
            label5.Location = new Point(458, 474);
            label5.Name = "label5";
            label5.Size = new Size(361, 197);
            label5.TabIndex = 8;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Times New Roman", 16.2F, FontStyle.Regular, GraphicsUnit.Point, 204);
            label6.Location = new Point(469, 432);
            label6.Name = "label6";
            label6.Size = new Size(350, 33);
            label6.TabIndex = 9;
            label6.Text = "Промежуточные действия 1:";
            // 
            // textBox3
            // 
            textBox3.Font = new Font("Times New Roman", 16.2F, FontStyle.Regular, GraphicsUnit.Point, 204);
            textBox3.Location = new Point(1269, 73);
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(255, 39);
            textBox3.TabIndex = 10;
            textBox3.Text = "DESLABAJ";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Times New Roman", 16.2F, FontStyle.Regular, GraphicsUnit.Point, 204);
            label7.Location = new Point(1301, 27);
            label7.Name = "label7";
            label7.Size = new Size(194, 33);
            label7.TabIndex = 11;
            label7.Text = "Введите слово:";
            // 
            // button2
            // 
            button2.BackColor = SystemColors.ActiveBorder;
            button2.Location = new Point(1321, 127);
            button2.Name = "button2";
            button2.Size = new Size(162, 63);
            button2.TabIndex = 12;
            button2.Text = "Зашифровать";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // label8
            // 
            label8.BackColor = SystemColors.ButtonHighlight;
            label8.BorderStyle = BorderStyle.FixedSingle;
            label8.Font = new Font("Times New Roman", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            label8.Location = new Point(1214, 211);
            label8.Name = "label8";
            label8.Size = new Size(361, 197);
            label8.TabIndex = 13;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Times New Roman", 16.2F, FontStyle.Regular, GraphicsUnit.Point, 204);
            label9.Location = new Point(1214, 432);
            label9.Name = "label9";
            label9.Size = new Size(350, 33);
            label9.TabIndex = 14;
            label9.Text = "Промежуточные действия 2:";
            // 
            // label10
            // 
            label10.BackColor = SystemColors.ButtonHighlight;
            label10.BorderStyle = BorderStyle.FixedSingle;
            label10.Font = new Font("Times New Roman", 7.8F, FontStyle.Regular, GraphicsUnit.Point, 204);
            label10.Location = new Point(1204, 487);
            label10.Name = "label10";
            label10.Size = new Size(388, 395);
            label10.TabIndex = 15;
            // 
            // button3
            // 
            button3.BackColor = SystemColors.ActiveBorder;
            button3.Location = new Point(396, 738);
            button3.Name = "button3";
            button3.Size = new Size(162, 63);
            button3.TabIndex = 16;
            button3.Text = "Расшифровать";
            button3.UseVisualStyleBackColor = false;
            button3.Click += button3_Click;
            // 
            // label11
            // 
            label11.BackColor = SystemColors.ButtonHighlight;
            label11.BorderStyle = BorderStyle.FixedSingle;
            label11.Font = new Font("Times New Roman", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            label11.Location = new Point(283, 824);
            label11.Name = "label11";
            label11.Size = new Size(361, 197);
            label11.TabIndex = 17;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(1924, 1055);
            Controls.Add(label11);
            Controls.Add(button3);
            Controls.Add(label10);
            Controls.Add(label9);
            Controls.Add(label8);
            Controls.Add(button2);
            Controls.Add(label7);
            Controls.Add(textBox3);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(button1);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(textBox2);
            Controls.Add(button);
            Controls.Add(textBox1);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox textBox1;
        private Button button;
        private TextBox textBox2;
        private Label label2;
        private Label label3;
        private Label label4;
        private Button button1;
        private Label label5;
        private Label label6;
        private TextBox textBox3;
        private Label label7;
        private Button button2;
        private Label label8;
        private Label label9;
        private Label label10;
        private Button button3;
        private Label label11;
    }
}
