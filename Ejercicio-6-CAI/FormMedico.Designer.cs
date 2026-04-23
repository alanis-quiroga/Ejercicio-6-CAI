namespace Ejercicio_6_CAI
{
    partial class FormMedico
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
            groupBox1 = new GroupBox();
            label3 = new Label();
            button1 = new Button();
            textBox1 = new TextBox();
            label2 = new Label();
            label1 = new Label();
            textBox2 = new TextBox();
            label4 = new Label();
            textBox3 = new TextBox();
            label5 = new Label();
            textBox4 = new TextBox();
            label6 = new Label();
            groupBox2 = new GroupBox();
            textBox6 = new TextBox();
            label9 = new Label();
            listView1 = new ListView();
            label7 = new Label();
            button2 = new Button();
            textBox5 = new TextBox();
            label8 = new Label();
            button3 = new Button();
            button4 = new Button();
            label10 = new Label();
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
            groupBox1.Location = new Point(33, 84);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(725, 150);
            groupBox1.TabIndex = 3;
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
            label1.Location = new Point(333, 23);
            label1.Name = "label1";
            label1.Size = new Size(140, 30);
            label1.TabIndex = 2;
            label1.Text = "CLÍNICA CAI";
            // 
            // textBox2
            // 
            textBox2.Location = new Point(220, 293);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(504, 31);
            textBox2.TabIndex = 5;
            textBox2.TextChanged += textBox2_TextChanged;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(42, 296);
            label4.Name = "label4";
            label4.Size = new Size(172, 25);
            label4.TabIndex = 6;
            label4.Text = "Motivo de Consulta:";
            // 
            // textBox3
            // 
            textBox3.Location = new Point(220, 348);
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(504, 31);
            textBox3.TabIndex = 7;
            textBox3.TextChanged += textBox3_TextChanged;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(42, 348);
            label5.Name = "label5";
            label5.Size = new Size(111, 25);
            label5.TabIndex = 8;
            label5.Text = "Diagnóstico:";
            // 
            // textBox4
            // 
            textBox4.Location = new Point(220, 396);
            textBox4.Name = "textBox4";
            textBox4.Size = new Size(504, 31);
            textBox4.TabIndex = 9;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(42, 399);
            label6.Name = "label6";
            label6.Size = new Size(132, 25);
            label6.TabIndex = 10;
            label6.Text = "Observaciones:";
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(textBox6);
            groupBox2.Controls.Add(label9);
            groupBox2.Controls.Add(listView1);
            groupBox2.Controls.Add(label7);
            groupBox2.Controls.Add(button2);
            groupBox2.Controls.Add(textBox5);
            groupBox2.Controls.Add(label8);
            groupBox2.Location = new Point(33, 465);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(725, 347);
            groupBox2.TabIndex = 11;
            groupBox2.TabStop = false;
            groupBox2.Text = "Indicar Medicación";
            // 
            // textBox6
            // 
            textBox6.Location = new Point(187, 281);
            textBox6.Name = "textBox6";
            textBox6.Size = new Size(504, 31);
            textBox6.TabIndex = 12;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(26, 284);
            label9.Name = "label9";
            label9.Size = new Size(113, 25);
            label9.TabIndex = 13;
            label9.Text = "Indicaciones:";
            label9.Click += label9_Click;
            // 
            // listView1
            // 
            listView1.Location = new Point(258, 115);
            listView1.Name = "listView1";
            listView1.Size = new Size(433, 146);
            listView1.TabIndex = 12;
            listView1.UseCompatibleStateImageBehavior = false;
            listView1.View = View.Details;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(26, 104);
            label7.Name = "label7";
            label7.Size = new Size(211, 25);
            label7.TabIndex = 4;
            label7.Text = "Resultados de búsqueda:";
            // 
            // button2
            // 
            button2.Location = new Point(456, 49);
            button2.Name = "button2";
            button2.Size = new Size(112, 34);
            button2.TabIndex = 3;
            button2.Text = "Buscar";
            button2.UseVisualStyleBackColor = true;
            // 
            // textBox5
            // 
            textBox5.Location = new Point(114, 46);
            textBox5.Name = "textBox5";
            textBox5.Size = new Size(263, 31);
            textBox5.TabIndex = 2;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(26, 49);
            label8.Name = "label8";
            label8.Size = new Size(82, 25);
            label8.TabIndex = 2;
            label8.Text = "Nombre:";
            // 
            // button3
            // 
            button3.Location = new Point(489, 835);
            button3.Name = "button3";
            button3.Size = new Size(112, 34);
            button3.TabIndex = 12;
            button3.Text = "Aceptar";
            button3.UseVisualStyleBackColor = true;
            // 
            // button4
            // 
            button4.Location = new Point(646, 835);
            button4.Name = "button4";
            button4.Size = new Size(112, 34);
            button4.TabIndex = 13;
            button4.Text = "Cancelar";
            button4.UseVisualStyleBackColor = true;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(42, 249);
            label10.Name = "label10";
            label10.Size = new Size(140, 25);
            label10.TabIndex = 5;
            label10.Text = "Fecha: 22/03/25";
            // 
            // FormMedico
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 881);
            Controls.Add(label10);
            Controls.Add(button4);
            Controls.Add(button3);
            Controls.Add(groupBox2);
            Controls.Add(textBox4);
            Controls.Add(label6);
            Controls.Add(textBox3);
            Controls.Add(label5);
            Controls.Add(textBox2);
            Controls.Add(label4);
            Controls.Add(groupBox1);
            Controls.Add(label1);
            Name = "FormMedico";
            Text = "Historia Clínica";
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
        private TextBox textBox2;
        private Label label4;
        private TextBox textBox3;
        private Label label5;
        private TextBox textBox4;
        private Label label6;
        private GroupBox groupBox2;
        private Label label7;
        private Button button2;
        private TextBox textBox5;
        private Label label8;
        private ListView listView1;
        private TextBox textBox6;
        private Label label9;
        private Button button3;
        private Button button4;
        private Label label10;
    }
}