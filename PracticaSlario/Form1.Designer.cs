namespace PracticaSlario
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
            tabControl1 = new TabControl();
            Completo = new TabPage();
            txtNombre = new TextBox();
            btnCalcular = new Button();
            label9 = new Label();
            label8 = new Label();
            label7 = new Label();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            textBox1 = new TextBox();
            label3 = new Label();
            label1 = new Label();
            Horas = new TabPage();
            btnCalc = new Button();
            txtName = new TextBox();
            label10 = new Label();
            label11 = new Label();
            label12 = new Label();
            label13 = new Label();
            label14 = new Label();
            label15 = new Label();
            textBox2 = new TextBox();
            label16 = new Label();
            label18 = new Label();
            tabControl1.SuspendLayout();
            Completo.SuspendLayout();
            Horas.SuspendLayout();
            SuspendLayout();
            // 
            // tabControl1
            // 
            tabControl1.Controls.Add(Completo);
            tabControl1.Controls.Add(Horas);
            tabControl1.Location = new Point(12, 12);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(776, 426);
            tabControl1.TabIndex = 0;
            // 
            // Completo
            // 
            Completo.Controls.Add(txtNombre);
            Completo.Controls.Add(btnCalcular);
            Completo.Controls.Add(label9);
            Completo.Controls.Add(label8);
            Completo.Controls.Add(label7);
            Completo.Controls.Add(label6);
            Completo.Controls.Add(label5);
            Completo.Controls.Add(label4);
            Completo.Controls.Add(textBox1);
            Completo.Controls.Add(label3);
            Completo.Controls.Add(label1);
            Completo.Location = new Point(4, 29);
            Completo.Name = "Completo";
            Completo.Padding = new Padding(3);
            Completo.Size = new Size(768, 393);
            Completo.TabIndex = 0;
            Completo.Text = "Tiempo Completo";
            Completo.UseVisualStyleBackColor = true;
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(74, 30);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(253, 27);
            txtNombre.TabIndex = 11;
            // 
            // btnCalcular
            // 
            btnCalcular.Location = new Point(83, 299);
            btnCalcular.Name = "btnCalcular";
            btnCalcular.Size = new Size(94, 29);
            btnCalcular.TabIndex = 10;
            btnCalcular.Text = "Calcular";
            btnCalcular.UseVisualStyleBackColor = true;
            btnCalcular.Click += button1_Click;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(74, 121);
            label9.Name = "label9";
            label9.Size = new Size(50, 20);
            label9.TabIndex = 9;
            label9.Text = "label9";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(41, 159);
            label8.Name = "label8";
            label8.Size = new Size(50, 20);
            label8.TabIndex = 8;
            label8.Text = "label8";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(74, 198);
            label7.Name = "label7";
            label7.Size = new Size(50, 20);
            label7.TabIndex = 7;
            label7.Text = "label7";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(6, 198);
            label6.Name = "label6";
            label6.Size = new Size(62, 20);
            label6.TabIndex = 6;
            label6.Text = "Salario: ";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(6, 159);
            label5.Name = "label5";
            label5.Size = new Size(29, 20);
            label5.TabIndex = 5;
            label5.Text = "Id: ";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(6, 121);
            label4.Name = "label4";
            label4.Size = new Size(67, 20);
            label4.TabIndex = 4;
            label4.Text = "Nombre:";
            // 
            // textBox1
            // 
            textBox1.Location = new Point(134, 78);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(81, 27);
            textBox1.TabIndex = 3;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(6, 81);
            label3.Name = "label3";
            label3.Size = new Size(122, 20);
            label3.TabIndex = 2;
            label3.Text = "Dias Trabajados: ";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(6, 33);
            label1.Name = "label1";
            label1.Size = new Size(71, 20);
            label1.TabIndex = 0;
            label1.Text = "Nombre: ";
            // 
            // Horas
            // 
            Horas.Controls.Add(btnCalc);
            Horas.Controls.Add(txtName);
            Horas.Controls.Add(label10);
            Horas.Controls.Add(label11);
            Horas.Controls.Add(label12);
            Horas.Controls.Add(label13);
            Horas.Controls.Add(label14);
            Horas.Controls.Add(label15);
            Horas.Controls.Add(textBox2);
            Horas.Controls.Add(label16);
            Horas.Controls.Add(label18);
            Horas.Location = new Point(4, 29);
            Horas.Name = "Horas";
            Horas.Padding = new Padding(3);
            Horas.Size = new Size(768, 393);
            Horas.TabIndex = 1;
            Horas.Text = "Tiempo por Horas";
            Horas.UseVisualStyleBackColor = true;
            // 
            // btnCalc
            // 
            btnCalc.Location = new Point(74, 255);
            btnCalc.Name = "btnCalc";
            btnCalc.Size = new Size(94, 29);
            btnCalc.TabIndex = 21;
            btnCalc.Text = "Calcular";
            btnCalc.UseVisualStyleBackColor = true;
            btnCalc.Click += btnCalc_Click;
            // 
            // txtName
            // 
            txtName.Location = new Point(74, 15);
            txtName.Name = "txtName";
            txtName.Size = new Size(256, 27);
            txtName.TabIndex = 20;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(74, 106);
            label10.Name = "label10";
            label10.Size = new Size(58, 20);
            label10.TabIndex = 19;
            label10.Text = "label10";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Location = new Point(41, 144);
            label11.Name = "label11";
            label11.Size = new Size(58, 20);
            label11.TabIndex = 18;
            label11.Text = "label11";
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Location = new Point(98, 183);
            label12.Name = "label12";
            label12.Size = new Size(58, 20);
            label12.TabIndex = 17;
            label12.Text = "label12";
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Location = new Point(6, 183);
            label13.Name = "label13";
            label13.Size = new Size(86, 20);
            label13.TabIndex = 16;
            label13.Text = "Pago Total: ";
            // 
            // label14
            // 
            label14.AutoSize = true;
            label14.Location = new Point(6, 144);
            label14.Name = "label14";
            label14.Size = new Size(29, 20);
            label14.TabIndex = 15;
            label14.Text = "Id: ";
            // 
            // label15
            // 
            label15.AutoSize = true;
            label15.Location = new Point(6, 106);
            label15.Name = "label15";
            label15.Size = new Size(67, 20);
            label15.TabIndex = 14;
            label15.Text = "Nombre:";
            // 
            // textBox2
            // 
            textBox2.Location = new Point(143, 63);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(81, 27);
            textBox2.TabIndex = 13;
            // 
            // label16
            // 
            label16.AutoSize = true;
            label16.Location = new Point(6, 66);
            label16.Name = "label16";
            label16.Size = new Size(131, 20);
            label16.TabIndex = 12;
            label16.Text = "Horas Trabajadas: ";
            // 
            // label18
            // 
            label18.AutoSize = true;
            label18.Location = new Point(6, 18);
            label18.Name = "label18";
            label18.Size = new Size(71, 20);
            label18.TabIndex = 10;
            label18.Text = "Nombre: ";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(tabControl1);
            Name = "Form1";
            Text = "Form1";
            tabControl1.ResumeLayout(false);
            Completo.ResumeLayout(false);
            Completo.PerformLayout();
            Horas.ResumeLayout(false);
            Horas.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private TabControl tabControl1;
        private TabPage Completo;
        private TabPage Horas;
        private Label label1;
        private Label label6;
        private Label label5;
        private Label label4;
        private TextBox textBox1;
        private Label label3;
        private Label label9;
        private Label label8;
        private Label label7;
        private Label label10;
        private Label label11;
        private Label label12;
        private Label label13;
        private Label label14;
        private Label label15;
        private TextBox textBox2;
        private Label label16;
        private Label label18;
        private TextBox txtNombre;
        private Button btnCalcular;
        private Button btnCalc;
        private TextBox txtName;
    }
}
