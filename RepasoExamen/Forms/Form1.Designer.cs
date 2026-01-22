namespace RepasoExamen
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
            btnInsertHospital = new Button();
            txtHospitalCod = new TextBox();
            txtNombreHospital = new TextBox();
            txtDireccionHospital = new TextBox();
            label1 = new Label();
            cmbHospitales = new ComboBox();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            lstPlantilla = new ListBox();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            label8 = new Label();
            txtSalario = new TextBox();
            txtFuncion = new TextBox();
            txtApellido = new TextBox();
            btnUpdate = new Button();
            label9 = new Label();
            txtTelefonoHospital = new TextBox();
            label10 = new Label();
            txtCamas = new TextBox();
            SuspendLayout();
            // 
            // btnInsertHospital
            // 
            btnInsertHospital.Location = new Point(30, 363);
            btnInsertHospital.Name = "btnInsertHospital";
            btnInsertHospital.Size = new Size(107, 39);
            btnInsertHospital.TabIndex = 0;
            btnInsertHospital.Text = "Insert Hospital";
            btnInsertHospital.UseVisualStyleBackColor = true;
            btnInsertHospital.Click += btnInsertHospital_Click;
            // 
            // txtHospitalCod
            // 
            txtHospitalCod.Location = new Point(30, 99);
            txtHospitalCod.Name = "txtHospitalCod";
            txtHospitalCod.Size = new Size(100, 23);
            txtHospitalCod.TabIndex = 1;
            // 
            // txtNombreHospital
            // 
            txtNombreHospital.Location = new Point(30, 153);
            txtNombreHospital.Name = "txtNombreHospital";
            txtNombreHospital.Size = new Size(100, 23);
            txtNombreHospital.TabIndex = 2;
            // 
            // txtDireccionHospital
            // 
            txtDireccionHospital.Location = new Point(30, 210);
            txtDireccionHospital.Name = "txtDireccionHospital";
            txtDireccionHospital.Size = new Size(100, 23);
            txtDireccionHospital.TabIndex = 3;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(30, 25);
            label1.Name = "label1";
            label1.Size = new Size(62, 15);
            label1.TabIndex = 4;
            label1.Text = "Hospitales";
            // 
            // cmbHospitales
            // 
            cmbHospitales.FormattingEnabled = true;
            cmbHospitales.Location = new Point(30, 43);
            cmbHospitales.Name = "cmbHospitales";
            cmbHospitales.Size = new Size(121, 23);
            cmbHospitales.TabIndex = 5;
            cmbHospitales.SelectedIndexChanged += cmbHospitales_SelectedIndexChanged;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(30, 81);
            label2.Name = "label2";
            label2.Size = new Size(46, 15);
            label2.TabIndex = 6;
            label2.Text = "Codigo";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(30, 135);
            label3.Name = "label3";
            label3.Size = new Size(51, 15);
            label3.TabIndex = 7;
            label3.Text = "Nombre";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(30, 192);
            label4.Name = "label4";
            label4.Size = new Size(57, 15);
            label4.TabIndex = 8;
            label4.Text = "Direccion";
            // 
            // lstPlantilla
            // 
            lstPlantilla.FormattingEnabled = true;
            lstPlantilla.Location = new Point(184, 43);
            lstPlantilla.Name = "lstPlantilla";
            lstPlantilla.Size = new Size(315, 289);
            lstPlantilla.TabIndex = 9;
            lstPlantilla.SelectedIndexChanged += lstPlantilla_SelectedIndexChanged;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(184, 25);
            label5.Name = "label5";
            label5.Size = new Size(49, 15);
            label5.TabIndex = 10;
            label5.Text = "Plantilla";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(522, 136);
            label6.Name = "label6";
            label6.Size = new Size(42, 15);
            label6.TabIndex = 16;
            label6.Text = "Salario";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(522, 79);
            label7.Name = "label7";
            label7.Size = new Size(50, 15);
            label7.TabIndex = 15;
            label7.Text = "Funcion";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(522, 25);
            label8.Name = "label8";
            label8.Size = new Size(51, 15);
            label8.TabIndex = 14;
            label8.Text = "Apellido";
            // 
            // txtSalario
            // 
            txtSalario.Location = new Point(522, 154);
            txtSalario.Name = "txtSalario";
            txtSalario.Size = new Size(100, 23);
            txtSalario.TabIndex = 13;
            // 
            // txtFuncion
            // 
            txtFuncion.Location = new Point(522, 97);
            txtFuncion.Name = "txtFuncion";
            txtFuncion.Size = new Size(100, 23);
            txtFuncion.TabIndex = 12;
            // 
            // txtApellido
            // 
            txtApellido.Location = new Point(522, 43);
            txtApellido.Name = "txtApellido";
            txtApellido.Size = new Size(100, 23);
            txtApellido.TabIndex = 11;
            // 
            // btnUpdate
            // 
            btnUpdate.Location = new Point(522, 210);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(100, 34);
            btnUpdate.TabIndex = 17;
            btnUpdate.Text = "Update";
            btnUpdate.UseVisualStyleBackColor = true;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(30, 248);
            label9.Name = "label9";
            label9.Size = new Size(52, 15);
            label9.TabIndex = 19;
            label9.Text = "Telefono";
            // 
            // txtTelefonoHospital
            // 
            txtTelefonoHospital.Location = new Point(30, 266);
            txtTelefonoHospital.Name = "txtTelefonoHospital";
            txtTelefonoHospital.Size = new Size(100, 23);
            txtTelefonoHospital.TabIndex = 18;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(30, 303);
            label10.Name = "label10";
            label10.Size = new Size(43, 15);
            label10.TabIndex = 21;
            label10.Text = "Camas";
            // 
            // txtCamas
            // 
            txtCamas.Location = new Point(30, 321);
            txtCamas.Name = "txtCamas";
            txtCamas.Size = new Size(100, 23);
            txtCamas.TabIndex = 20;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(label10);
            Controls.Add(txtCamas);
            Controls.Add(label9);
            Controls.Add(txtTelefonoHospital);
            Controls.Add(btnUpdate);
            Controls.Add(label6);
            Controls.Add(label7);
            Controls.Add(label8);
            Controls.Add(txtSalario);
            Controls.Add(txtFuncion);
            Controls.Add(txtApellido);
            Controls.Add(label5);
            Controls.Add(lstPlantilla);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(cmbHospitales);
            Controls.Add(label1);
            Controls.Add(txtDireccionHospital);
            Controls.Add(txtNombreHospital);
            Controls.Add(txtHospitalCod);
            Controls.Add(btnInsertHospital);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnInsertHospital;
        private TextBox txtHospitalCod;
        private TextBox txtNombreHospital;
        private TextBox txtDireccionHospital;
        private Label label1;
        private ComboBox cmbHospitales;
        private Label label2;
        private Label label3;
        private Label label4;
        private ListBox lstPlantilla;
        private Label label5;
        private Label label6;
        private Label label7;
        private Label label8;
        private TextBox txtSalario;
        private TextBox txtFuncion;
        private TextBox txtApellido;
        private Button btnUpdate;
        private Label label9;
        private TextBox txtTelefonoHospital;
        private Label label10;
        private TextBox txtCamas;
    }
}
