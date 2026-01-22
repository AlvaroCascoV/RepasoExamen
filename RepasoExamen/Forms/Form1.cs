using RepasoExamen.Models;
using RepasoExamen.Repositories;
using System.Threading.Tasks;

namespace RepasoExamen
{
    public partial class Form1 : Form
    {
        RepositoryHospitales repo;
        public Form1()
        {
            InitializeComponent();
            this.repo = new RepositoryHospitales();
            this.LoadHospitalesAsync();
        }

        public async Task LoadHospitalesAsync()
        {
            List<string> hospitales = await this.repo.GetNombresHospitalesAsync();
            foreach (string hospi in hospitales)
            {
                this.cmbHospitales.Items.Add(hospi);
            }
        }

        public async Task LoadHospitalDatosAsync()
        {
            string nombre = this.cmbHospitales.SelectedItem.ToString();
            Hospital hospital = await this.repo.GetDatosHospitalAsync(nombre);
            this.txtHospitalCod.Text = hospital.hospitalCod.ToString();
            this.txtNombreHospital.Text = hospital.nombre;
            this.txtDireccionHospital.Text = hospital.direccion;
            this.txtTelefonoHospital.Text = hospital.telefono;
            this.txtCamas.Text = hospital.numCamas.ToString();
        }

        public async Task InsertHospitalAsync()
        {
            int hospitalcod = int.Parse(this.txtHospitalCod.Text);
            string nombrehospi = this.txtNombreHospital.Text;
            string direccion = this.txtDireccionHospital.Text;
            string telefono = this.txtTelefonoHospital.Text;
            int numcama = int.Parse(this.txtCamas.Text);
            await this.repo.InsertHospitalAsync(hospitalcod, nombrehospi, direccion, telefono, numcama);
            MessageBox.Show("Hospital insertado correctamente");
            await this.LoadHospitalesAsync();
        }

        public async Task LoadEmpleadosHospitalAsync()
        {
            int hospitalcod = int.Parse(this.txtHospitalCod.Text);
            List<Empleado> empleados = await this.repo.GetEmpleadosHospitalAsync(hospitalcod);
            this.lstPlantilla.Items.Clear();
            foreach (Empleado emp in empleados)
            {
                this.lstPlantilla.Items.Add(emp.empleadoNo + " - " + emp.apellido + " - " + emp.funcion);
            }
        }

        public async Task LoadEmpleadoDatosAsync()
        {
            string cadena = this.lstPlantilla.SelectedItem.ToString();
            string[] partes = cadena.Split(" - ");
            int empleadono = int.Parse(partes[0]);
            Empleado emp = await this.repo.GetDatosEmpleadoAsync(empleadono);
            this.txtApellido.Text = emp.apellido;
            this.txtFuncion.Text = emp.funcion;
            this.txtSalario.Text = emp.salario.ToString();
        }

        public async Task UpdateEmpleadoAsync()
        {
            string cadena = this.lstPlantilla.SelectedItem.ToString();
            string[] partes = cadena.Split(" - ");
            int empleadono = int.Parse(partes[0]);
            string apellido = this.txtApellido.Text;
            string funcion = this.txtFuncion.Text;
            int salario = int.Parse(this.txtSalario.Text);
            await this.repo.UpdateEmpleadoAsync(empleadono, apellido, funcion, salario);
            MessageBox.Show("Empleado actualizado correctamente");
            await this.LoadEmpleadosHospitalAsync();
            this.txtApellido.Text = "";
            this.txtFuncion.Text = "";
            this.txtSalario.Text = "";
        }

        private async void cmbHospitales_SelectedIndexChanged(object sender, EventArgs e)
        {
            await this.LoadHospitalDatosAsync();
            await this.LoadEmpleadosHospitalAsync();
        }

        private async void btnInsertHospital_Click(object sender, EventArgs e)
        {
            await this.InsertHospitalAsync();
        }

        private async void btnUpdate_Click(object sender, EventArgs e)
        {
            await this.UpdateEmpleadoAsync();
        }

        private async void lstPlantilla_SelectedIndexChanged(object sender, EventArgs e)
        {
            await this.LoadEmpleadoDatosAsync();
        }
    }
}
