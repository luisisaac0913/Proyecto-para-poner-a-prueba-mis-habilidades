namespace Proyecto_Personal2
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
            components = new System.ComponentModel.Container();
            errorProvider1 = new ErrorProvider(components);
            label7 = new Label();
            label2 = new Label();
            textBox4 = new TextBox();
            label3 = new Label();
            textBox3 = new TextBox();
            textBox2 = new TextBox();
            label4 = new Label();
            label6 = new Label();
            button1 = new Button();
            label8 = new Label();
            button3 = new Button();
            comboBox1 = new ComboBox();
            comboBox2 = new ComboBox();
            label1 = new Label();
            ((System.ComponentModel.ISupportInitialize)errorProvider1).BeginInit();
            SuspendLayout();
            // 
            // errorProvider1
            // 
            errorProvider1.ContainerControl = this;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Consolas", 9F);
            label7.Location = new Point(55, 49);
            label7.Name = "label7";
            label7.Size = new Size(56, 14);
            label7.TabIndex = 8;
            label7.Text = "Nombre:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Consolas", 9F);
            label2.Location = new Point(6, 81);
            label2.Name = "label2";
            label2.Size = new Size(105, 14);
            label2.TabIndex = 10;
            label2.Text = "Precio por kg:";
            // 
            // textBox4
            // 
            textBox4.Font = new Font("Consolas", 9F);
            textBox4.Location = new Point(326, 73);
            textBox4.Name = "textBox4";
            textBox4.Size = new Size(127, 22);
            textBox4.TabIndex = 6;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Consolas", 9F);
            label3.Location = new Point(250, 81);
            label3.Name = "label3";
            label3.Size = new Size(70, 14);
            label3.TabIndex = 11;
            label3.Text = "Cantidad:";
            // 
            // textBox3
            // 
            textBox3.Font = new Font("Consolas", 9F);
            textBox3.Location = new Point(115, 73);
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(129, 22);
            textBox3.TabIndex = 5;
            // 
            // textBox2
            // 
            textBox2.Font = new Font("Consolas", 9F);
            textBox2.Location = new Point(115, 41);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(338, 22);
            textBox2.TabIndex = 4;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Consolas", 9F);
            label4.Location = new Point(34, 110);
            label4.Name = "label4";
            label4.Size = new Size(77, 14);
            label4.TabIndex = 13;
            label4.Text = "Categoria:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Consolas", 21.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label6.Location = new Point(198, 4);
            label6.Name = "label6";
            label6.Size = new Size(95, 34);
            label6.TabIndex = 15;
            label6.Text = "CARNE";
            // 
            // button1
            // 
            button1.Font = new Font("Consolas", 9F);
            button1.Location = new Point(128, 141);
            button1.Name = "button1";
            button1.Size = new Size(116, 41);
            button1.TabIndex = 1;
            button1.Text = "AGREGAR";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Consolas", 9F);
            label8.Location = new Point(115, 124);
            label8.Name = "label8";
            label8.Size = new Size(315, 14);
            label8.TabIndex = 16;
            label8.Text = "Nota: Si no aplica, dejar espacio en blanco.";
            label8.Click += label8_Click;
            // 
            // button3
            // 
            button3.Font = new Font("Consolas", 9F);
            button3.Location = new Point(317, 141);
            button3.Name = "button3";
            button3.Size = new Size(116, 41);
            button3.TabIndex = 17;
            button3.Text = "CANCELAR";
            button3.UseVisualStyleBackColor = true;
            button3.Click += button3_Click;
            // 
            // comboBox1
            // 
            comboBox1.FormattingEnabled = true;
            comboBox1.Location = new Point(117, 101);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(127, 23);
            comboBox1.TabIndex = 18;
            comboBox1.SelectedIndexChanged += comboBox1_SelectedIndexChanged;
            // 
            // comboBox2
            // 
            comboBox2.FormattingEnabled = true;
            comboBox2.Location = new Point(327, 101);
            comboBox2.Name = "comboBox2";
            comboBox2.Size = new Size(127, 23);
            comboBox2.TabIndex = 20;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Consolas", 9F);
            label1.Location = new Point(258, 110);
            label1.Name = "label1";
            label1.Size = new Size(63, 14);
            label1.TabIndex = 19;
            label1.Text = "Demanda:";
            // 
            // Form3
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(465, 200);
            Controls.Add(comboBox2);
            Controls.Add(label1);
            Controls.Add(comboBox1);
            Controls.Add(button3);
            Controls.Add(label8);
            Controls.Add(label7);
            Controls.Add(button1);
            Controls.Add(label2);
            Controls.Add(label6);
            Controls.Add(label3);
            Controls.Add(textBox4);
            Controls.Add(textBox3);
            Controls.Add(label4);
            Controls.Add(textBox2);
            Name = "Form3";
            Text = "Form3";
            Load += Form3_Load;
            ((System.ComponentModel.ISupportInitialize)errorProvider1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private ErrorProvider errorProvider1;
        private Button button3;
        private Label label8;
        private Label label7;
        private Button button1;
        private Label label2;
        private Label label6;
        private Label label3;
        private TextBox textBox4;
        private TextBox textBox3;
        private Label label4;
        private TextBox textBox2;
        private ComboBox comboBox2;
        private Label label1;
        private ComboBox comboBox1;
    }
}