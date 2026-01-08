namespace Proyecto_Personal2
{
    partial class Form2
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
            panel1 = new Panel();
            tabControl1 = new TabControl();
            tabPage1 = new TabPage();
            comboBox4 = new ComboBox();
            label19 = new Label();
            button4 = new Button();
            label18 = new Label();
            comboBox3 = new ComboBox();
            button3 = new Button();
            label17 = new Label();
            comboBox2 = new ComboBox();
            label16 = new Label();
            dateTimePicker1 = new DateTimePicker();
            textBox3 = new TextBox();
            label15 = new Label();
            textBox2 = new TextBox();
            label14 = new Label();
            textBox1 = new TextBox();
            label13 = new Label();
            label12 = new Label();
            label11 = new Label();
            comboBox1 = new ComboBox();
            tabPage2 = new TabPage();
            label21 = new Label();
            textBox4 = new TextBox();
            comboBox5 = new ComboBox();
            button5 = new Button();
            label20 = new Label();
            label10 = new Label();
            label9 = new Label();
            button2 = new Button();
            label8 = new Label();
            label7 = new Label();
            button1 = new Button();
            tabPage3 = new TabPage();
            button7 = new Button();
            label23 = new Label();
            label22 = new Label();
            button6 = new Button();
            panel2 = new Panel();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            listView1 = new ListView();
            errorProvider1 = new ErrorProvider(components);
            notifyIcon1 = new NotifyIcon(components);
            panel1.SuspendLayout();
            tabControl1.SuspendLayout();
            tabPage1.SuspendLayout();
            tabPage2.SuspendLayout();
            tabPage3.SuspendLayout();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)errorProvider1).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BorderStyle = BorderStyle.FixedSingle;
            panel1.Controls.Add(tabControl1);
            panel1.Location = new Point(12, 12);
            panel1.Name = "panel1";
            panel1.Size = new Size(334, 619);
            panel1.TabIndex = 0;
            // 
            // tabControl1
            // 
            tabControl1.Controls.Add(tabPage1);
            tabControl1.Controls.Add(tabPage2);
            tabControl1.Controls.Add(tabPage3);
            tabControl1.Location = new Point(3, 3);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(200, 611);
            tabControl1.TabIndex = 0;
            // 
            // tabPage1
            // 
            tabPage1.BorderStyle = BorderStyle.FixedSingle;
            tabPage1.Controls.Add(comboBox4);
            tabPage1.Controls.Add(label19);
            tabPage1.Controls.Add(button4);
            tabPage1.Controls.Add(label18);
            tabPage1.Controls.Add(comboBox3);
            tabPage1.Controls.Add(button3);
            tabPage1.Controls.Add(label17);
            tabPage1.Controls.Add(comboBox2);
            tabPage1.Controls.Add(label16);
            tabPage1.Controls.Add(dateTimePicker1);
            tabPage1.Controls.Add(textBox3);
            tabPage1.Controls.Add(label15);
            tabPage1.Controls.Add(textBox2);
            tabPage1.Controls.Add(label14);
            tabPage1.Controls.Add(textBox1);
            tabPage1.Controls.Add(label13);
            tabPage1.Controls.Add(label12);
            tabPage1.Controls.Add(label11);
            tabPage1.Controls.Add(comboBox1);
            tabPage1.Location = new Point(4, 24);
            tabPage1.Name = "tabPage1";
            tabPage1.Padding = new Padding(3);
            tabPage1.Size = new Size(192, 583);
            tabPage1.TabIndex = 0;
            tabPage1.Text = "INICIO";
            tabPage1.UseVisualStyleBackColor = true;
            tabPage1.Click += tabPage1_Click;
            // 
            // comboBox4
            // 
            comboBox4.FormattingEnabled = true;
            comboBox4.Location = new Point(21, 302);
            comboBox4.Name = "comboBox4";
            comboBox4.Size = new Size(163, 23);
            comboBox4.TabIndex = 28;
            // 
            // label19
            // 
            label19.AutoSize = true;
            label19.Location = new Point(72, 278);
            label19.Name = "label19";
            label19.Size = new Size(64, 15);
            label19.TabIndex = 27;
            label19.Text = "FACTURAS";
            // 
            // button4
            // 
            button4.Location = new Point(19, 331);
            button4.Name = "button4";
            button4.Size = new Size(165, 27);
            button4.TabIndex = 26;
            button4.Text = "VER";
            button4.UseVisualStyleBackColor = true;
            button4.Click += button4_Click;
            // 
            // label18
            // 
            label18.AutoSize = true;
            label18.Location = new Point(21, 230);
            label18.Name = "label18";
            label18.Size = new Size(45, 15);
            label18.TabIndex = 25;
            label18.Text = "Estado:";
            // 
            // comboBox3
            // 
            comboBox3.FormattingEnabled = true;
            comboBox3.Items.AddRange(new object[] { "Pagado", "Pendiente", "Incompleto" });
            comboBox3.Location = new Point(72, 222);
            comboBox3.Name = "comboBox3";
            comboBox3.Size = new Size(112, 23);
            comboBox3.TabIndex = 24;
            // 
            // button3
            // 
            button3.Location = new Point(60, 248);
            button3.Name = "button3";
            button3.Size = new Size(95, 27);
            button3.TabIndex = 23;
            button3.Text = "Vender";
            button3.UseVisualStyleBackColor = true;
            button3.Click += button3_Click;
            // 
            // label17
            // 
            label17.AutoSize = true;
            label17.Location = new Point(19, 201);
            label17.Name = "label17";
            label17.Size = new Size(47, 15);
            label17.TabIndex = 22;
            label17.Text = "Cliente:";
            // 
            // comboBox2
            // 
            comboBox2.FormattingEnabled = true;
            comboBox2.Location = new Point(72, 193);
            comboBox2.Name = "comboBox2";
            comboBox2.Size = new Size(112, 23);
            comboBox2.TabIndex = 21;
            // 
            // label16
            // 
            label16.AutoSize = true;
            label16.Location = new Point(13, 172);
            label16.Name = "label16";
            label16.Size = new Size(41, 15);
            label16.TabIndex = 20;
            label16.Text = "Fecha:";
            // 
            // dateTimePicker1
            // 
            dateTimePicker1.Location = new Point(60, 164);
            dateTimePicker1.Name = "dateTimePicker1";
            dateTimePicker1.Size = new Size(124, 23);
            dateTimePicker1.TabIndex = 19;
            // 
            // textBox3
            // 
            textBox3.Location = new Point(110, 135);
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(74, 23);
            textBox3.TabIndex = 18;
            // 
            // label15
            // 
            label15.AutoSize = true;
            label15.Location = new Point(6, 143);
            label15.Name = "label15";
            label15.Size = new Size(98, 15);
            label15.TabIndex = 17;
            label15.Text = "Metodo de pago:";
            // 
            // textBox2
            // 
            textBox2.Location = new Point(78, 105);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(106, 23);
            textBox2.TabIndex = 16;
            // 
            // label14
            // 
            label14.AutoSize = true;
            label14.Location = new Point(6, 113);
            label14.Name = "label14";
            label14.Size = new Size(66, 15);
            label14.TabIndex = 15;
            label14.Text = "Descuento:";
            // 
            // textBox1
            // 
            textBox1.Location = new Point(78, 75);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(106, 23);
            textBox1.TabIndex = 14;
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Location = new Point(2, 83);
            label13.Name = "label13";
            label13.Size = new Size(70, 15);
            label13.TabIndex = 13;
            label13.Text = "Kilogramos:";
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Location = new Point(72, 14);
            label12.Name = "label12";
            label12.Size = new Size(43, 15);
            label12.TabIndex = 12;
            label12.Text = "VENTA";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Location = new Point(2, 54);
            label11.Name = "label11";
            label11.Size = new Size(64, 15);
            label11.TabIndex = 11;
            label11.Text = "Productos:";
            // 
            // comboBox1
            // 
            comboBox1.FormattingEnabled = true;
            comboBox1.Location = new Point(72, 46);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(112, 23);
            comboBox1.TabIndex = 0;
            // 
            // tabPage2
            // 
            tabPage2.BorderStyle = BorderStyle.FixedSingle;
            tabPage2.Controls.Add(label21);
            tabPage2.Controls.Add(textBox4);
            tabPage2.Controls.Add(comboBox5);
            tabPage2.Controls.Add(button5);
            tabPage2.Controls.Add(label20);
            tabPage2.Controls.Add(label10);
            tabPage2.Controls.Add(label9);
            tabPage2.Controls.Add(button2);
            tabPage2.Controls.Add(label8);
            tabPage2.Controls.Add(label7);
            tabPage2.Controls.Add(button1);
            tabPage2.Location = new Point(4, 24);
            tabPage2.Name = "tabPage2";
            tabPage2.Padding = new Padding(3);
            tabPage2.Size = new Size(192, 583);
            tabPage2.TabIndex = 1;
            tabPage2.Text = "AGREGAR";
            tabPage2.UseVisualStyleBackColor = true;
            tabPage2.Click += tabPage2_Click;
            // 
            // label21
            // 
            label21.AutoSize = true;
            label21.Location = new Point(25, 141);
            label21.Name = "label21";
            label21.Size = new Size(76, 15);
            label21.TabIndex = 16;
            label21.Text = "Nuevo stock:";
            // 
            // textBox4
            // 
            textBox4.Location = new Point(107, 133);
            textBox4.Name = "textBox4";
            textBox4.Size = new Size(81, 23);
            textBox4.TabIndex = 15;
            // 
            // comboBox5
            // 
            comboBox5.FormattingEnabled = true;
            comboBox5.Location = new Point(107, 104);
            comboBox5.Name = "comboBox5";
            comboBox5.Size = new Size(81, 23);
            comboBox5.TabIndex = 14;
            // 
            // button5
            // 
            button5.Location = new Point(59, 159);
            button5.Name = "button5";
            button5.Size = new Size(72, 26);
            button5.TabIndex = 13;
            button5.Text = "Actualizar";
            button5.UseVisualStyleBackColor = true;
            button5.Click += button5_Click;
            // 
            // label20
            // 
            label20.AutoSize = true;
            label20.Location = new Point(8, 112);
            label20.Name = "label20";
            label20.Size = new Size(93, 15);
            label20.TabIndex = 12;
            label20.Text = "Actualizar stock:";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.BorderStyle = BorderStyle.FixedSingle;
            label10.FlatStyle = FlatStyle.System;
            label10.Font = new Font("Segoe UI", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label10.Location = new Point(-1, 86);
            label10.Name = "label10";
            label10.Size = new Size(199, 15);
            label10.TabIndex = 11;
            label10.Text = "Nota: Seleccione el objeto a eliminar.";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(6, 63);
            label9.Name = "label9";
            label9.Size = new Size(95, 15);
            label9.TabIndex = 10;
            label9.Text = "Quitar Producto:";
            // 
            // button2
            // 
            button2.Location = new Point(116, 57);
            button2.Name = "button2";
            button2.Size = new Size(72, 26);
            button2.TabIndex = 9;
            button2.Text = "Quitar";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(59, 7);
            label8.Name = "label8";
            label8.Size = new Size(75, 15);
            label8.TabIndex = 8;
            label8.Text = "PRODUCTOS";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(6, 31);
            label7.Name = "label7";
            label7.Size = new Size(104, 15);
            label7.TabIndex = 7;
            label7.Text = "Agregar Producto:";
            // 
            // button1
            // 
            button1.Location = new Point(116, 25);
            button1.Name = "button1";
            button1.Size = new Size(72, 26);
            button1.TabIndex = 0;
            button1.Text = "Agregar";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // tabPage3
            // 
            tabPage3.Controls.Add(button7);
            tabPage3.Controls.Add(label23);
            tabPage3.Controls.Add(label22);
            tabPage3.Controls.Add(button6);
            tabPage3.Location = new Point(4, 24);
            tabPage3.Name = "tabPage3";
            tabPage3.Padding = new Padding(3);
            tabPage3.Size = new Size(192, 583);
            tabPage3.TabIndex = 2;
            tabPage3.Text = "AYUDA";
            tabPage3.UseVisualStyleBackColor = true;
            // 
            // button7
            // 
            button7.Location = new Point(38, 513);
            button7.Name = "button7";
            button7.Size = new Size(107, 49);
            button7.TabIndex = 17;
            button7.Text = "CERRAR";
            button7.UseVisualStyleBackColor = true;
            button7.Click += button7_Click;
            // 
            // label23
            // 
            label23.AutoSize = true;
            label23.Location = new Point(74, 12);
            label23.Name = "label23";
            label23.Size = new Size(45, 15);
            label23.TabIndex = 16;
            label23.Text = "AYUDA";
            // 
            // label22
            // 
            label22.AutoSize = true;
            label22.Location = new Point(15, 39);
            label22.Name = "label22";
            label22.Size = new Size(119, 15);
            label22.TabIndex = 15;
            label22.Text = "Actualizar productos:";
            label22.Click += label22_Click;
            // 
            // button6
            // 
            button6.Location = new Point(15, 57);
            button6.Name = "button6";
            button6.Size = new Size(76, 26);
            button6.TabIndex = 14;
            button6.Text = "Actualizar";
            button6.UseVisualStyleBackColor = true;
            button6.Click += button6_Click;
            // 
            // panel2
            // 
            panel2.BorderStyle = BorderStyle.FixedSingle;
            panel2.Controls.Add(label6);
            panel2.Controls.Add(label5);
            panel2.Controls.Add(label4);
            panel2.Controls.Add(label3);
            panel2.Controls.Add(label2);
            panel2.Controls.Add(label1);
            panel2.Controls.Add(listView1);
            panel2.Location = new Point(218, 12);
            panel2.Name = "panel2";
            panel2.Size = new Size(704, 619);
            panel2.TabIndex = 1;
            panel2.Paint += panel2_Paint;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(523, 592);
            label6.Name = "label6";
            label6.Size = new Size(12, 15);
            label6.TabIndex = 6;
            label6.Text = "?";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(230, 592);
            label5.Name = "label5";
            label5.Size = new Size(12, 15);
            label5.TabIndex = 5;
            label5.Text = "?";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(140, 592);
            label4.Name = "label4";
            label4.Size = new Size(12, 15);
            label4.TabIndex = 4;
            label4.Text = "?";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(481, 592);
            label3.Name = "label3";
            label3.Size = new Size(36, 15);
            label3.TabIndex = 3;
            label3.Text = "Total:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(170, 592);
            label2.Name = "label2";
            label2.Size = new Size(54, 15);
            label2.TabIndex = 2;
            label2.Text = "Subtotal:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(3, 592);
            label1.Name = "label1";
            label1.Size = new Size(131, 15);
            label1.TabIndex = 1;
            label1.Text = "Cantidad de productos:";
            // 
            // listView1
            // 
            listView1.Location = new Point(3, 3);
            listView1.Name = "listView1";
            listView1.Size = new Size(696, 586);
            listView1.TabIndex = 0;
            listView1.UseCompatibleStateImageBehavior = false;
            listView1.SelectedIndexChanged += listView1_SelectedIndexChanged;
            // 
            // errorProvider1
            // 
            errorProvider1.ContainerControl = this;
            // 
            // notifyIcon1
            // 
            notifyIcon1.Text = "notifyIcon1";
            notifyIcon1.Visible = true;
            // 
            // Form2
            // 
            AutoScaleMode = AutoScaleMode.None;
            AutoSize = true;
            ClientSize = new Size(934, 643);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Name = "Form2";
            Text = "Pepito´s";
            TopMost = true;
            Load += Form2_Load;
            panel1.ResumeLayout(false);
            tabControl1.ResumeLayout(false);
            tabPage1.ResumeLayout(false);
            tabPage1.PerformLayout();
            tabPage2.ResumeLayout(false);
            tabPage2.PerformLayout();
            tabPage3.ResumeLayout(false);
            tabPage3.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)errorProvider1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Button button1;
        private Panel panel2;
        private Label label6;
        private Label label5;
        private Label label4;
        private Label label3;
        private Label label2;
        private Label label1;
        private ListView listView1;
        private ErrorProvider errorProvider1;
        private NotifyIcon notifyIcon1;
        private TabControl tabControl1;
        private TabPage tabPage1;
        private TabPage tabPage2;
        private Label label8;
        private Label label7;
        private Label label9;
        private Button button2;
        private Label label10;
        private TextBox textBox2;
        private Label label14;
        private TextBox textBox1;
        private Label label13;
        private Label label12;
        private Label label11;
        private ComboBox comboBox1;
        private Label label16;
        private DateTimePicker dateTimePicker1;
        private TextBox textBox3;
        private Label label15;
        private Button button3;
        private Label label17;
        private ComboBox comboBox2;
        private Label label18;
        private ComboBox comboBox3;
        private ComboBox comboBox4;
        private Label label19;
        private Button button4;
        private Label label21;
        private TextBox textBox4;
        private ComboBox comboBox5;
        private Button button5;
        private Label label20;
        private TabPage tabPage3;
        private Label label23;
        private Label label22;
        private Button button6;
        private Button button7;
    }
}