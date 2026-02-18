using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace pryHotel
{
    public partial class frmReserva : Form
    {public struct Reserva
        {
            public DateTime fechaIngreso;
            public DateTime fechaEgreso;
            public int cantidadPersonas;
            public string tipoHuespedes;
            public string tipoHabitacion;
        }
        static public Reserva[] ListaReserva = new Reserva[50];
        int contador = 0;
        public frmReserva()
        {
            InitializeComponent();
        }

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            Reserva aux;

            aux.fechaIngreso = dtpIngreso.Value;
            aux.fechaEgreso = dtpEgreso.Value;
            aux.cantidadPersonas = (int)numCantidad.Value;
            aux.tipoHuespedes = cmbTipoHuespede.Text;
            aux.tipoHabitacion = cmbTipoHabitacion.Text;

            ListaReserva[contador]= aux;

            contador++;

            MessageBox.Show("Reserva registrada con exito!");

            numCantidad.Value = 0;
            cmbTipoHuespede.SelectedIndex = -1;
            cmbTipoHabitacion .SelectedIndex = -1;
        }
    }
}
