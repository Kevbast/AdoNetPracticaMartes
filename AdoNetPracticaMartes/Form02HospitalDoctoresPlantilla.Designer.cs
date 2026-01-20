namespace AdoNetPracticaMartes
{
    partial class Form02HospitalDoctoresPlantilla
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
            lstEmpleadosHospital = new ListBox();
            label5 = new Label();
            txtPersonas = new TextBox();
            label4 = new Label();
            txtMediaSalarial = new TextBox();
            label3 = new Label();
            txtSumaSalarial = new TextBox();
            label2 = new Label();
            btnMostrarDatos = new Button();
            label1 = new Label();
            cmbHospitales = new ComboBox();
            SuspendLayout();
            // 
            // lstEmpleadosHospital
            // 
            lstEmpleadosHospital.FormattingEnabled = true;
            lstEmpleadosHospital.Location = new Point(445, 79);
            lstEmpleadosHospital.Name = "lstEmpleadosHospital";
            lstEmpleadosHospital.Size = new Size(288, 244);
            lstEmpleadosHospital.TabIndex = 21;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(445, 54);
            label5.Name = "label5";
            label5.Size = new Size(130, 15);
            label5.TabIndex = 20;
            label5.Text = "EMPLEADOS HOSPITAL";
            // 
            // txtPersonas
            // 
            txtPersonas.Location = new Point(68, 373);
            txtPersonas.Name = "txtPersonas";
            txtPersonas.Size = new Size(100, 23);
            txtPersonas.TabIndex = 19;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(68, 345);
            label4.Name = "label4";
            label4.Size = new Size(54, 15);
            label4.TabIndex = 18;
            label4.Text = "Personas";
            // 
            // txtMediaSalarial
            // 
            txtMediaSalarial.Location = new Point(68, 300);
            txtMediaSalarial.Name = "txtMediaSalarial";
            txtMediaSalarial.Size = new Size(100, 23);
            txtMediaSalarial.TabIndex = 17;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(68, 272);
            label3.Name = "label3";
            label3.Size = new Size(80, 15);
            label3.TabIndex = 16;
            label3.Text = "Media Salarial";
            // 
            // txtSumaSalarial
            // 
            txtSumaSalarial.Location = new Point(68, 227);
            txtSumaSalarial.Name = "txtSumaSalarial";
            txtSumaSalarial.Size = new Size(100, 23);
            txtSumaSalarial.TabIndex = 15;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(68, 199);
            label2.Name = "label2";
            label2.Size = new Size(74, 15);
            label2.TabIndex = 14;
            label2.Text = "SumaSalarial";
            // 
            // btnMostrarDatos
            // 
            btnMostrarDatos.Location = new Point(68, 130);
            btnMostrarDatos.Name = "btnMostrarDatos";
            btnMostrarDatos.Size = new Size(110, 34);
            btnMostrarDatos.TabIndex = 13;
            btnMostrarDatos.Text = "LEER DATOS";
            btnMostrarDatos.UseVisualStyleBackColor = true;
            btnMostrarDatos.Click += btnMostrarDatos_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(68, 54);
            label1.Name = "label1";
            label1.Size = new Size(62, 15);
            label1.TabIndex = 12;
            label1.Text = "Hospitales";
            // 
            // cmbHospitales
            // 
            cmbHospitales.FormattingEnabled = true;
            cmbHospitales.Location = new Point(68, 79);
            cmbHospitales.Name = "cmbHospitales";
            cmbHospitales.Size = new Size(121, 23);
            cmbHospitales.TabIndex = 11;
            // 
            // Form02HospitalDoctoresPlantilla
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(lstEmpleadosHospital);
            Controls.Add(label5);
            Controls.Add(txtPersonas);
            Controls.Add(label4);
            Controls.Add(txtMediaSalarial);
            Controls.Add(label3);
            Controls.Add(txtSumaSalarial);
            Controls.Add(label2);
            Controls.Add(btnMostrarDatos);
            Controls.Add(label1);
            Controls.Add(cmbHospitales);
            Name = "Form02HospitalDoctoresPlantilla";
            Text = "Form02HospitalDoctoresPlantilla";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ListBox lstEmpleadosHospital;
        private Label label5;
        private TextBox txtPersonas;
        private Label label4;
        private TextBox txtMediaSalarial;
        private Label label3;
        private TextBox txtSumaSalarial;
        private Label label2;
        private Button btnMostrarDatos;
        private Label label1;
        private ComboBox cmbHospitales;
    }
}