using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain
{
    /// <summary>
    /// Clase que define las propiedades de un RecepcionCompra.
    /// </summary>
    public class RecepcionCompra
    {
        /// <value>La propiedad <c>IdRecepcionCompra</c> representa el valor identificatorio único del Medida.</value>
        public Guid IdRecepcionCompra { get; set; }


        /// <value>La propiedad <c>OrdenCompra</c> representa el valor identificatorio único del Medida.</value>
        public OrdenCompra OrdenCompra { get; set; }


        public List<RecepcionCompraDetalle> MercaderiaRecibida {  get; set; }


        public Sucursal Sucursal { get; set; }


        public Empleado Empleado { get; set; }


        public String Observaciones { get; set; }
    }
}
