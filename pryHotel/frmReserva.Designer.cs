namespace pryHotel
{
    partial class frmReserva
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
            this.lblIngreso = new System.Windows.Forms.Label();
            this.lblEgreso = new System.Windows.Forms.Label();
            this.lblCheckIn = new System.Windows.Forms.Label();
            this.lblCheckOut = new System.Windows.Forms.Label();
            this.dtpIngreso = new System.Windows.Forms.DateTimePicker();
            this.dtpEgreso = new System.Windows.Forms.DateTimePicker();
            this.lblHuespedes = new System.Windows.Forms.Label();
            this.lblCantidadPersonas = new System.Windows.Forms.Label();
            this.numCantidad = new System.Windows.Forms.NumericUpDown();
            this.lblTipoHuespedes = new System.Windows.Forms.Label();
            this.cmbTipoHuespede = new System.Windows.Forms.ComboBox();
            this.lblHabitacion = new System.Windows.Forms.Label();
            this.cmbTipoHabitacion = new System.Windows.Forms.ComboBox();
            this.btnRegistrar = new System.Windows.Forms.Button();
            this.btnCancelar = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.numCantidad)).BeginInit();
            this.SuspendLayout();
            // 
            // lblIngreso
            // 
            this.lblIngreso.AutoSize = true;
            this.lblIngreso.Location = new System.Drawing.Point(12, 26);
            this.lblIngreso.Name = "lblIngreso";
            this.lblIngreso.Size = new System.Drawing.Size(45, 13);
            this.lblIngreso.TabIndex = 0;
            this.lblIngreso.Text = "Ingreso ";
            // 
            // lblEgreso
            // 
            this.lblEgreso.AutoSize = true;
            this.lblEgreso.Location = new System.Drawing.Point(83, 26);
            this.lblEgreso.Name = "lblEgreso";
            this.lblEgreso.Size = new System.Drawing.Size(40, 13);
            this.lblEgreso.TabIndex = 1;
            this.lblEgreso.Text = "Egreso";
            // 
            // lblCheckIn
            // 
            this.lblCheckIn.AutoSize = true;
            this.lblCheckIn.Location = new System.Drawing.Point(12, 72);
            this.lblCheckIn.Name = "lblCheckIn";
            this.lblCheckIn.Size = new System.Drawing.Size(57, 13);
            this.lblCheckIn.TabIndex = 2;
            this.lblCheckIn.Text = "CHECK IN";
            // 
            // lblCheckOut
            // 
            this.lblCheckOut.AutoSize = true;
            this.lblCheckOut.Location = new System.Drawing.Point(12, 109);
            this.lblCheckOut.Name = "lblCheckOut";
            this.lblCheckOut.Size = new System.Drawing.Size(69, 13);
            this.lblCheckOut.TabIndex = 3;
            this.lblCheckOut.Text = "CHECK OUT";
            // 
            // dtpIngreso
            // 
            this.dtpIngreso.Location = new System.Drawing.Point(86, 66);
            this.dtpIngreso.Name = "dtpIngreso";
            this.dtpIngreso.Size = new System.Drawing.Size(200, 20);
            this.dtpIngreso.TabIndex = 4;
            // 
            // dtpEgreso
            // 
            this.dtpEgreso.Location = new System.Drawing.Point(87, 103);
            this.dtpEgreso.Name = "dtpEgreso";
            this.dtpEgreso.Size = new System.Drawing.Size(200, 20);
            this.dtpEgreso.TabIndex = 5;
            // 
            // lblHuespedes
            // 
            this.lblHuespedes.AutoSize = true;
            this.lblHuespedes.Location = new System.Drawing.Point(12, 177);
            this.lblHuespedes.Name = "lblHuespedes";
            this.lblHuespedes.Size = new System.Drawing.Size(61, 13);
            this.lblHuespedes.TabIndex = 6;
            this.lblHuespedes.Text = "Huespedes";
            // 
            // lblCantidadPersonas
            // 
            this.lblCantidadPersonas.AutoSize = true;
            this.lblCantidadPersonas.Location = new System.Drawing.Point(15, 227);
            this.lblCantidadPersonas.Name = "lblCantidadPersonas";
            this.lblCantidadPersonas.Size = new System.Drawing.Size(96, 13);
            this.lblCantidadPersonas.TabIndex = 7;
            this.lblCantidadPersonas.Text = "Cantidad Personas";
            // 
            // numCantidad
            // 
            this.numCantidad.Location = new System.Drawing.Point(130, 225);
            this.numCantidad.Name = "numCantidad";
            this.numCantidad.Size = new System.Drawing.Size(120, 20);
            this.numCantidad.TabIndex = 8;
            // 
            // lblTipoHuespedes
            // 
            this.lblTipoHuespedes.AutoSize = true;
            this.lblTipoHuespedes.Location = new System.Drawing.Point(339, 177);
            this.lblTipoHuespedes.Name = "lblTipoHuespedes";
            this.lblTipoHuespedes.Size = new System.Drawing.Size(100, 13);
            this.lblTipoHuespedes.TabIndex = 9;
            this.lblTipoHuespedes.Text = "Tipo de Huespedes";
            // 
            // cmbTipoHuespede
            // 
            this.cmbTipoHuespede.FormattingEnabled = true;
            this.cmbTipoHuespede.Items.AddRange(new object[] {
            "Adultos ",
            "Grupo Familiar"});
            this.cmbTipoHuespede.Location = new System.Drawing.Point(342, 224);
            this.cmbTipoHuespede.Name = "cmbTipoHuespede";
            this.cmbTipoHuespede.Size = new System.Drawing.Size(121, 21);
            this.cmbTipoHuespede.TabIndex = 10;
            // 
            // lblHabitacion
            // 
            this.lblHabitacion.AutoSize = true;
            this.lblHabitacion.Location = new System.Drawing.Point(18, 307);
            this.lblHabitacion.Name = "lblHabitacion";
            this.lblHabitacion.Size = new System.Drawing.Size(97, 13);
            this.lblHabitacion.TabIndex = 11;
            this.lblHabitacion.Text = "Tipo de Habitacion";
            // 
            // cmbTipoHabitacion
            // 
            this.cmbTipoHabitacion.FormattingEnabled = true;
            this.cmbTipoHabitacion.Items.AddRange(new object[] {
            "Vista al Mar",
            "Servicio de Lavanderia",
            "MiniBar",
            "Servicio Caja Fuerte"});
            this.cmbTipoHabitacion.Location = new System.Drawing.Point(18, 335);
            this.cmbTipoHabitacion.Name = "cmbTipoHabitacion";
            this.cmbTipoHabitacion.Size = new System.Drawing.Size(121, 21);
            this.cmbTipoHabitacion.TabIndex = 12;
            // 
            // btnRegistrar
            // 
            this.btnRegistrar.Location = new System.Drawing.Point(412, 406);
            this.btnRegistrar.Name = "btnRegistrar";
            this.btnRegistrar.Size = new System.Drawing.Size(75, 23);
            this.btnRegistrar.TabIndex = 13;
            this.btnRegistrar.Text = "Registrar";
            this.btnRegistrar.UseVisualStyleBackColor = true;
            this.btnRegistrar.Click += new System.EventHandler(this.btnRegistrar_Click);
            // 
            // btnCancelar
            // 
            this.btnCancelar.Location = new System.Drawing.Point(516, 406);
            this.btnCancelar.Name = "btnCancelar";
            this.btnCancelar.Size = new System.Drawing.Size(75, 23);
            this.btnCancelar.TabIndex = 14;
            this.btnCancelar.Text = "Cancelar";
            this.btnCancelar.UseVisualStyleBackColor = true;
            // 
            // frmReserva
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnCancelar);
            this.Controls.Add(this.btnRegistrar);
            this.Controls.Add(this.cmbTipoHabitacion);
            this.Controls.Add(this.lblHabitacion);
            this.Controls.Add(this.cmbTipoHuespede);
            this.Controls.Add(this.lblTipoHuespedes);
            this.Controls.Add(this.numCantidad);
            this.Controls.Add(this.lblCantidadPersonas);
            this.Controls.Add(this.lblHuespedes);
            this.Controls.Add(this.dtpEgreso);
            this.Controls.Add(this.dtpIngreso);
            this.Controls.Add(this.lblCheckOut);
            this.Controls.Add(this.lblCheckIn);
            this.Controls.Add(this.lblEgreso);
            this.Controls.Add(this.lblIngreso);
            this.Name = "frmReserva";
            this.Text = "frmReserva";
            ((System.ComponentModel.ISupportInitialize)(this.numCantidad)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblIngreso;
        private System.Windows.Forms.Label lblEgreso;
        private System.Windows.Forms.Label lblCheckIn;
        private System.Windows.Forms.Label lblCheckOut;
        private System.Windows.Forms.DateTimePicker dtpIngreso;
        private System.Windows.Forms.DateTimePicker dtpEgreso;
        private System.Windows.Forms.Label lblHuespedes;
        private System.Windows.Forms.Label lblCantidadPersonas;
        private System.Windows.Forms.NumericUpDown numCantidad;
        private System.Windows.Forms.Label lblTipoHuespedes;
        private System.Windows.Forms.ComboBox cmbTipoHuespede;
        private System.Windows.Forms.Label lblHabitacion;
        private System.Windows.Forms.ComboBox cmbTipoHabitacion;
        private System.Windows.Forms.Button btnRegistrar;
        private System.Windows.Forms.Button btnCancelar;
    }
}