using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using RepasoExamen.Helpers;
using RepasoExamen.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

#region STORED PROCEDURES
//select* from plantilla
//select * from HOSPITAL

//create procedure SP_ALL_HOSPITALES_NOMBRE
//as
//	select NOMBRE from HOSPITAL
//go

//create procedure SP_DATOS_HOSPITAL
//(@nombrehosp nvarchar(50))
//as
//	select * from HOSPITAL where NOMBRE=@nombrehosp
//go

//create procedure SP_INSERT_HOSPITAL
//(@hospitalcod int, @nombrehospi nvarchar(50), @direccion nvarchar(50), @telefono nvarchar(50), @numcama int)
//as
//	insert into HOSPITAL values (@hospitalcod, @nombrehospi, @direccion, @telefono, @numcama)
//go

//create procedure SP_PLANTILLA_CODHOSPITAL
//(@hospitalcod int)
//as
//	select * from PLANTILLA where HOSPITAL_COD=@hospitalcod 
//go

//create procedure SP_DATOS_PLANTILLA
//(@empleadono int)
//as
//	select * from PLANTILLA where EMPLEADO_NO = @empleadono
//go

//create procedure SP_UPDATE_PLANTILLA
//(@empleadono int, @apellido nvarchar(50), @funcion nvarchar(50), @salario int)
//as
//	update PLANTILLA set APELLIDO=@apellido, FUNCION = @funcion, Salario = @salario where EMPLEADO_NO=@empleadono
//go
#endregion

namespace RepasoExamen.Repositories
{
    public class RepositoryHospitales
    {
        private SqlConnection cn;
        private SqlCommand com;
        private SqlDataReader reader;
        public RepositoryHospitales()
        {
            IConfigurationRoot configuration = HelperConfiguration.GetConfiguration();
            string connectionstring = configuration.GetConnectionString("SqlLocalCasa");
            this.cn = new SqlConnection(connectionstring);
            this.com = new SqlCommand();
            this.com.Connection = this.cn;
        }

        public async Task<List<string>> GetNombresHospitalesAsync()
        {
            string sql = "SP_ALL_HOSPITALES_NOMBRE";
            this.com.CommandType = CommandType.StoredProcedure;
            this.com.CommandText = sql;
            await this.cn.OpenAsync();
            this.reader = await this.com.ExecuteReaderAsync();
            List<string> nombresHospitales = new List<string>();
            while (await this.reader.ReadAsync())
            {
                string nombre = this.reader["NOMBRE"].ToString();
                nombresHospitales.Add(nombre);
            }
            await this.reader.CloseAsync();
            await this.cn.CloseAsync();
            return nombresHospitales;
        }

        public async Task<Hospital> GetDatosHospitalAsync(string nombrehosp)
        {
            string sql = "SP_DATOS_HOSPITAL";
            this.com.CommandType = CommandType.StoredProcedure;
            this.com.CommandText = sql;
            this.com.Parameters.AddWithValue("@nombrehosp", nombrehosp);
            await this.cn.OpenAsync();
            this.reader = await this.com.ExecuteReaderAsync();
            Hospital hospital = new Hospital();
            while (await this.reader.ReadAsync())
            {
                hospital.hospitalCod = int.Parse(this.reader["HOSPITAL_COD"].ToString());
                hospital.nombre = this.reader["NOMBRE"].ToString();
                hospital.direccion = this.reader["DIRECCION"].ToString();
                hospital.telefono = this.reader["TELEFONO"].ToString();
                hospital.numCamas = int.Parse(this.reader["NUM_CAMA"].ToString());
            }
            this.com.Parameters.Clear();
            await this.reader.CloseAsync();
            await this.cn.CloseAsync();
            return hospital;
        }

        public async Task InsertHospitalAsync(int hospitalcod, string nombrehospi, string direccion, string telefono, int numcama)
        {
            string sql = "SP_INSERT_HOSPITAL";
            this.com.CommandType = CommandType.StoredProcedure;
            this.com.CommandText = sql;
            this.com.Parameters.AddWithValue("@hospitalcod", hospitalcod);
            this.com.Parameters.AddWithValue("@nombrehospi", nombrehospi);
            this.com.Parameters.AddWithValue("@direccion", direccion);
            this.com.Parameters.AddWithValue("@telefono", telefono);
            this.com.Parameters.AddWithValue("@numcama", numcama);
            await this.cn.OpenAsync();
            await this.com.ExecuteNonQueryAsync();
            this.com.Parameters.Clear();
            await this.cn.CloseAsync();
        }

        public async Task<List<Empleado>> GetEmpleadosHospitalAsync(int hospitalcod)
        {
            string sql = "SP_PLANTILLA_CODHOSPITAL";
            this.com.CommandType = CommandType.StoredProcedure;
            this.com.CommandText = sql;
            this.com.Parameters.AddWithValue("@hospitalcod", hospitalcod);
            await this.cn.OpenAsync();
            this.reader = await this.com.ExecuteReaderAsync();
            List<Empleado> empleados = new List<Empleado>();
            while (await this.reader.ReadAsync())
            {
                Empleado empleado = new Empleado();
                empleado.hospitalCod = int.Parse(this.reader["HOSPITAL_COD"].ToString());
                empleado.salaCod = int.Parse(this.reader["SALA_COD"].ToString());
                empleado.empleadoNo = int.Parse(this.reader["EMPLEADO_NO"].ToString());
                empleado.apellido = this.reader["APELLIDO"].ToString();
                empleado.funcion = this.reader["FUNCION"].ToString();
                empleado.turno = this.reader["T"].ToString();
                empleado.salario = int.Parse(this.reader["SALARIO"].ToString());
                empleados.Add(empleado);
            }
            this.com.Parameters.Clear();
            await this.reader.CloseAsync();
            await this.cn.CloseAsync();
            return empleados;
        }

        public async Task<Empleado> GetDatosEmpleadoAsync(int empleadono)
        {
            string sql = "SP_DATOS_PLANTILLA";
            this.com.CommandType = CommandType.StoredProcedure;
            this.com.CommandText = sql;
            this.com.Parameters.AddWithValue("@empleadono", empleadono);
            await this.cn.OpenAsync();
            this.reader = await this.com.ExecuteReaderAsync();
            Empleado empleado = new Empleado();
            while (await this.reader.ReadAsync())
            {
                empleado.hospitalCod = int.Parse(this.reader["HOSPITAL_COD"].ToString());
                empleado.salaCod = int.Parse(this.reader["SALA_COD"].ToString());
                empleado.empleadoNo = int.Parse(this.reader["EMPLEADO_NO"].ToString());
                empleado.apellido = this.reader["APELLIDO"].ToString();
                empleado.funcion = this.reader["FUNCION"].ToString();
                empleado.turno = this.reader["T"].ToString();
                empleado.salario = int.Parse(this.reader["SALARIO"].ToString());
            }
            this.com.Parameters.Clear();
            await this.reader.CloseAsync();
            await this.cn.CloseAsync();
            return empleado;
        }

        public async Task UpdateEmpleadoAsync(int empleadono, string apellido, string funcion, int salario)
        {
            string sql = "SP_UPDATE_PLANTILLA";
            this.com.CommandType = CommandType.StoredProcedure;
            this.com.CommandText = sql;
            this.com.Parameters.AddWithValue("@empleadono", empleadono);
            this.com.Parameters.AddWithValue("@apellido", apellido);
            this.com.Parameters.AddWithValue("@funcion", funcion);
            this.com.Parameters.AddWithValue("@salario", salario);
            await this.cn.OpenAsync();
            await this.com.ExecuteNonQueryAsync();
            this.com.Parameters.Clear();
            await this.cn.CloseAsync();
        }
    }
}
