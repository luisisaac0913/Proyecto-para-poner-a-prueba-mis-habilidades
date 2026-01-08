namespace Proyecto_Personal2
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
            components = new System.ComponentModel.Container();
            button1 = new Button();
            textBox1 = new TextBox();
            label2 = new Label();
            label3 = new Label();
            textBox2 = new TextBox();
            label4 = new Label();
            errorProvider1 = new ErrorProvider(components);
            ((System.ComponentModel.ISupportInitialize)errorProvider1).BeginInit();
            SuspendLayout();
            // 
            // button1
            // 
            button1.Font = new Font("Consolas", 8.25F);
            button1.Location = new Point(121, 160);
            button1.Name = "button1";
            button1.Size = new Size(140, 37);
            button1.TabIndex = 0;
            button1.Text = "Ingresar";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // textBox1
            // 
            textBox1.Font = new Font("Consolas", 8.25F);
            textBox1.Location = new Point(97, 131);
            textBox1.Name = "textBox1";
            textBox1.PasswordChar = '■';
            textBox1.Size = new Size(180, 20);
            textBox1.TabIndex = 1;
            textBox1.UseSystemPasswordChar = true;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Consolas", 8.25F);
            label2.Location = new Point(21, 139);
            label2.Name = "label2";
            label2.Size = new Size(73, 13);
            label2.TabIndex = 3;
            label2.Text = "Contraseña:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Consolas", 8.25F);
            label3.Location = new Point(21, 110);
            label3.Name = "label3";
            label3.Size = new Size(55, 13);
            label3.TabIndex = 5;
            label3.Text = "Usuario:";
            // 
            // textBox2
            // 
            textBox2.Font = new Font("Consolas", 8.25F);
            textBox2.Location = new Point(97, 102);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(180, 20);
            textBox2.TabIndex = 4;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Consolas", 21.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.Location = new Point(121, 54);
            label4.Name = "label4";
            label4.Size = new Size(143, 34);
            label4.TabIndex = 6;
            label4.Text = "PEPITO´S";
            // 
            // errorProvider1
            // 
            errorProvider1.ContainerControl = this;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(366, 274);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(textBox2);
            Controls.Add(label2);
            Controls.Add(textBox1);
            Controls.Add(button1);
            Name = "Form1";
            ((System.ComponentModel.ISupportInitialize)errorProvider1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button button1;
        private TextBox textBox1;
        private Label label2;
        private Label label3;
        private TextBox textBox2;
        private Label label4;
        private ErrorProvider errorProvider1;
    }
}
