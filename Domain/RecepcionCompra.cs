using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain
{
    /// <summary>
    /// Clase que define las propiedades del documento que respalda la recepción de mercadería comprada a un proveedor.
    /// </summary>
    public class RecepcionCompra
    {
        /// <value>La propiedad <c>IdRecepcionCompra</c> representa el valor identificatorio único del Medida.</value>
        public Guid IdRecepcionCompra { get; set; }


        /// <value>La propiedad <c>OrdenCompra</c> representa el valor identificatorio único del Medida.</value>
        public OrdenCompra OrdenCompra { get; set; }


        public List<RecepcionCompraDetalle> MercaderiaRecibida {  get; set; }


        public Sucursal Sucursal { get; set; }

        /// <value>La propiedad <c>FechaEmision</c> representa la fecha y hora en la que se recibe la mercadería.</value>
        public DateTime FechaRecepcion { get; set; }

        public Empleado Empleado { get; set; }


        public String Observaciones { get; set; }
    }
}
