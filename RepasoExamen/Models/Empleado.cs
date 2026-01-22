using System;
using System.Collections.Generic;
using System.Text;

namespace RepasoExamen.Models
{
    public class Empleado
    {
        public int hospitalCod { get; set; }
        public int salaCod { get; set; }
        public int empleadoNo { get; set; }
        public string apellido { get; set; }
        public string funcion { get; set; }
        public string turno { get; set; }
        public int salario { get; set; }
    }
}
