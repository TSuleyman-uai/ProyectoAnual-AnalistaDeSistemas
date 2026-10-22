using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain
{
    /// <summary>
    /// Clase que define las propiedades de un Sucursal (establecimiento propia de la empresa).
    /// </summary>
    public class Sucursal
    {
        /// <value>La propiedad <c>IdSucursal</c> representa el valor identificatorio único del Sucursal.</value>
        public Guid IdSucursal { get; set; }

        /// <value>La propiedad <c>Codigo</c> representa el valor alfanumérico identificatorio de la Sucursal.</value>
        public String Codigo { get; set; }

        /// <value>La propiedad <c>Direccion</c> representa la dirección de la ubicación del Sucursal.</value>
        public String Direccion { get; set; }

        /// <value>La propiedad <c>Localidad</c> representa la localidad en la que pertenece el Sucursal.</value>
        public Localidad Localidad { get; set; }

        /// <value>La propiedad <c>StockMP</c>de tipo <see cref="List{StockMateriaPrima}"/> representa el listado de stock de materia prima que contiene el Sucursal.</value>
        public List<StockMP> StockMP { get; set; }

        /// <value>La propiedad <c>StockPF</c>de tipo <see cref="List{StockProductoFinal}"/> representa el listado de stock de producto final que contiene el Sucursal.</value>
        public List<StockPF> StockPF { get; set; }

        /// <value>La propiedad <c>EmpleadosAsignados</c>de tipo <see cref="List{Empleado}>"/> representa el listado de empleados que trabajan en el Sucursal.</value>
        public List<Empleado> EmpleadosAsignados { get; set; }
    }
}
