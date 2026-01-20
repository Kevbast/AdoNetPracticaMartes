using AdoNetPracticaMartes.Models;
using AdoNetPracticaMartes.Repositories;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AdoNetPracticaMartes
{
    public partial class Form02HospitalDoctoresPlantilla : Form
    {
        RepositoryHospitalDoctoresPlantilla repo;
        public Form02HospitalDoctoresPlantilla()
        {
            InitializeComponent();
            this.repo = new RepositoryHospitalDoctoresPlantilla();
            this.LoadHospitales();
        }
        private async Task LoadHospitales()
        {
            List<string> hospitales = await this.repo.GetHospitalesAsync();
            this.cmbHospitales.Items.Clear();
            foreach (string nombre in hospitales)
            {
                this.cmbHospitales.Items.Add(nombre);
            }

        }

        //CAMBIAR A VOID SI ES DEL FORMM
        private async void btnMostrarDatos_Click(object sender, EventArgs e)
        {

            string nombre = this.cmbHospitales.SelectedItem.ToString();
            DoctoresPlantillaOut model = await this.repo.GetDoctoresPlantillaModelAsync(nombre);
            this.lstEmpleadosHospital.Items.Clear();
            foreach (string empleados in model.Datos)//son los empleados del hospital
            {
                this.lstEmpleadosHospital.Items.Add(empleados);
            }
            this.txtSumaSalarial.Text = model.SumaSalarial.ToString();
            this.txtMediaSalarial.Text = model.MediaSalarial.ToString();
            this.txtPersonas.Text = model.Personas.ToString();

        }
    }
}
