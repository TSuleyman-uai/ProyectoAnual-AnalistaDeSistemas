using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain
{
    /// <summary>
    /// Clase que define las propiedades de un Empleado.
    /// Esta clase heredará los atributos de <see cref="Persona"/>
    /// </summary>
    public class Empleado : Persona
    {
        /// <value>La propiedad <c>IdEmpleado</c> representa el valor identificatorio único del Empleado.</value>
        public Guid IdEmpleado { get; set; }

        /// <value>La propiedad <c>Puesto</c> de tipo representa el puesto de trabajo que realiza el Empleado.</value>
        public string Puesto { get; set; }

        /// <value>La propiedad <c>FechaIngreso</c> representa la fecha en la que ingresó el Empleado a la empresa.</value>
        public DateTime FechaIngreso { get; set; }

        /// <value>La propiedad <c>FechaNac</c> representa la fecha de nacimiento del Empleado.</value>
        public DateTime FechaNac { get; set; }

        //public Sucursal SucursalAsignada { get; set; }

        /// <value>La propiedad <c>IdSucursalAsignada</c> representa el valor identificatorio único de la sucursal la cual fue asignado el Empleado.</value>
        public Guid IdSucursalAsignada { get; set; }
    }
}
