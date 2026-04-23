namespace Ejercicio_6_CAI
{
    partial class FormCajero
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
            ListViewItem listViewItem15 = new ListViewItem(new string[] { "20/08/25", "Consulta Odontologica", "1", "20000" }, -1);
            ListViewItem listViewItem16 = new ListViewItem(new string[] { "20/08/25", "Medicacion ", "2", "5000" }, -1);
            groupBox1 = new GroupBox();
            label3 = new Label();
            button1 = new Button();
            textBox1 = new TextBox();
            label2 = new Label();
            label1 = new Label();
            listView1 = new ListView();
            columnHeader1 = new ColumnHeader();
            columnHeader2 = new ColumnHeader();
            columnHeader3 = new ColumnHeader();
            columnHeader4 = new ColumnHeader();
            label4 = new Label();
            button2 = new Button();
            button3 = new Button();
            radioButton1 = new RadioButton();
            radioButton2 = new RadioButton();
            radioButton3 = new RadioButton();
            groupBox2 = new GroupBox();
            textBox2 = new TextBox();
            label5 = new Label();
            textBox3 = new TextBox();
            label6 = new Label();
            textBox4 = new TextBox();
            label7 = new Label();
            textBox5 = new TextBox();
            label8 = new Label();
            label9 = new Label();
            dateTimePicker1 = new DateTimePicker();
            textBox6 = new TextBox();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(button1);
            groupBox1.Controls.Add(textBox1);
            groupBox1.Controls.Add(label2);
            groupBox1.Location = new Point(41, 104);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(725, 150);
            groupBox1.TabIndex = 4;
            groupBox1.TabStop = false;
            groupBox1.Text = "Buscar paciente";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(26, 104);
            label3.Name = "label3";
            label3.Size = new Size(262, 25);
            label3.TabIndex = 4;
            label3.Text = "Paciente encontrado: Juan Pérez";
            // 
            // button1
            // 
            button1.Location = new Point(389, 46);
            button1.Name = "button1";
            button1.Size = new Size(112, 34);
            button1.TabIndex = 3;
            button1.Text = "Buscar";
            button1.UseVisualStyleBackColor = true;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(79, 46);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(263, 31);
            textBox1.TabIndex = 2;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(26, 49);
            label2.Name = "label2";
            label2.Size = new Size(47, 25);
            label2.TabIndex = 2;
            label2.Text = "DNI:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(287, 28);
            label1.Name = "label1";
            label1.Size = new Size(203, 30);
            label1.TabIndex = 5;
            label1.Text = "CAJA-CLÍNICA CAI";
            label1.Click += label1_Click;
            // 
            // listView1
            // 
            listView1.Columns.AddRange(new ColumnHeader[] { columnHeader1, columnHeader2, columnHeader3, columnHeader4 });
            listView1.Items.AddRange(new ListViewItem[] { listViewItem15, listViewItem16 });
            listView1.Location = new Point(41, 299);
            listView1.Name = "listView1";
            listView1.Size = new Size(725, 146);
            listView1.TabIndex = 6;
            listView1.UseCompatibleStateImageBehavior = false;
            listView1.View = View.Details;
            // 
            // columnHeader1
            // 
            columnHeader1.Text = "Fecha";
            columnHeader1.Width = 100;
            // 
            // columnHeader2
            // 
            columnHeader2.Text = "Tipo Consulta";
            columnHeader2.Width = 300;
            // 
            // columnHeader3
            // 
            columnHeader3.Text = "Unidades";
            columnHeader3.Width = 100;
            // 
            // columnHeader4
            // 
            columnHeader4.Text = "Importe unitario";
            columnHeader4.Width = 300;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label4.Location = new Point(270, 492);
            label4.Name = "label4";
            label4.Size = new Size(220, 32);
            label4.TabIndex = 7;
            label4.Text = "TOTAL: $30.000,00";
            label4.Click += label4_Click;
            // 
            // button2
            // 
            button2.Location = new Point(514, 921);
            button2.Name = "button2";
            button2.Size = new Size(112, 34);
            button2.TabIndex = 8;
            button2.Text = "Cobrar";
            button2.UseVisualStyleBackColor = true;
            // 
            // button3
            // 
            button3.Location = new Point(654, 921);
            button3.Name = "button3";
            button3.Size = new Size(112, 34);
            button3.TabIndex = 9;
            button3.Text = "Cancelar";
            button3.UseVisualStyleBackColor = true;
            // 
            // radioButton1
            // 
            radioButton1.AutoSize = true;
            radioButton1.Location = new Point(16, 42);
            radioButton1.Name = "radioButton1";
            radioButton1.Size = new Size(99, 29);
            radioButton1.TabIndex = 10;
            radioButton1.TabStop = true;
            radioButton1.Text = "Efectivo";
            radioButton1.UseVisualStyleBackColor = true;
            // 
            // radioButton2
            // 
            radioButton2.AutoSize = true;
            radioButton2.Location = new Point(370, 42);
            radioButton2.Name = "radioButton2";
            radioButton2.Size = new Size(95, 29);
            radioButton2.TabIndex = 11;
            radioButton2.TabStop = true;
            radioButton2.Text = "Crédito";
            radioButton2.UseVisualStyleBackColor = true;
            // 
            // radioButton3
            // 
            radioButton3.AutoSize = true;
            radioButton3.Location = new Point(197, 42);
            radioButton3.Name = "radioButton3";
            radioButton3.Size = new Size(91, 29);
            radioButton3.TabIndex = 12;
            radioButton3.TabStop = true;
            radioButton3.Text = "Débito";
            radioButton3.UseVisualStyleBackColor = true;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(textBox6);
            groupBox2.Controls.Add(dateTimePicker1);
            groupBox2.Controls.Add(label9);
            groupBox2.Controls.Add(textBox5);
            groupBox2.Controls.Add(label8);
            groupBox2.Controls.Add(textBox4);
            groupBox2.Controls.Add(label7);
            groupBox2.Controls.Add(textBox3);
            groupBox2.Controls.Add(label6);
            groupBox2.Controls.Add(textBox2);
            groupBox2.Controls.Add(label5);
            groupBox2.Controls.Add(radioButton3);
            groupBox2.Controls.Add(radioButton1);
            groupBox2.Controls.Add(radioButton2);
            groupBox2.Location = new Point(41, 587);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(725, 318);
            groupBox2.TabIndex = 13;
            groupBox2.TabStop = false;
            groupBox2.Text = "Pago";
            // 
            // textBox2
            // 
            textBox2.Location = new Point(79, 155);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(341, 31);
            textBox2.TabIndex = 13;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(26, 158);
            label5.Name = "label5";
            label5.Size = new Size(47, 25);
            label5.TabIndex = 14;
            label5.Text = "DNI:";
            // 
            // textBox3
            // 
            textBox3.Location = new Point(246, 102);
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(457, 31);
            textBox3.TabIndex = 15;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(26, 105);
            label6.Name = "label6";
            label6.Size = new Size(220, 25);
            label6.TabIndex = 16;
            label6.Text = "Nombre y Apellido Titular:";
            // 
            // textBox4
            // 
            textBox4.Location = new Point(193, 210);
            textBox4.Name = "textBox4";
            textBox4.Size = new Size(227, 31);
            textBox4.TabIndex = 17;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(26, 213);
            label7.Name = "label7";
            label7.Size = new Size(160, 25);
            label7.TabIndex = 18;
            label7.Text = "Numero de tarjeta:";
            label7.Click += label7_Click;
            // 
            // textBox5
            // 
            textBox5.Location = new Point(757, 213);
            textBox5.Name = "textBox5";
            textBox5.Size = new Size(125, 31);
            textBox5.TabIndex = 19;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(450, 213);
            label8.Name = "label8";
            label8.Size = new Size(135, 25);
            label8.TabIndex = 20;
            label8.Text = "Cód Seguridad:";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(26, 275);
            label9.Name = "label9";
            label9.Size = new Size(113, 25);
            label9.TabIndex = 21;
            label9.Text = "Vencimiento:";
            // 
            // dateTimePicker1
            // 
            dateTimePicker1.Location = new Point(149, 275);
            dateTimePicker1.Name = "dateTimePicker1";
            dateTimePicker1.Size = new Size(300, 31);
            dateTimePicker1.TabIndex = 14;
            dateTimePicker1.ValueChanged += dateTimePicker1_ValueChanged;
            // 
            // textBox6
            // 
            textBox6.Location = new Point(591, 213);
            textBox6.Name = "textBox6";
            textBox6.Size = new Size(112, 31);
            textBox6.TabIndex = 22;
            // 
            // FormCajero
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 967);
            Controls.Add(groupBox2);
            Controls.Add(button3);
            Controls.Add(button2);
            Controls.Add(label4);
            Controls.Add(listView1);
            Controls.Add(label1);
            Controls.Add(groupBox1);
            Name = "FormCajero";
            Text = "FormCajero";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox groupBox1;
        private Label label3;
        private Button button1;
        private TextBox textBox1;
        private Label label2;
        private Label label1;
        private ListView listView1;
        private ColumnHeader columnHeader1;
        private ColumnHeader columnHeader2;
        private ColumnHeader columnHeader3;
        private ColumnHeader columnHeader4;
        private Label label4;
        private Button button2;
        private Button button3;
        private RadioButton radioButton1;
        private RadioButton radioButton2;
        private RadioButton radioButton3;
        private GroupBox groupBox2;
        private TextBox textBox4;
        private Label label7;
        private TextBox textBox3;
        private Label label6;
        private TextBox textBox2;
        private Label label5;
        private TextBox textBox5;
        private Label label8;
        private Label label9;
        private DateTimePicker dateTimePicker1;
        private TextBox textBox6;
    }
}