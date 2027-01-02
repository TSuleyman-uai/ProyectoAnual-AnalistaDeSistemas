using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain
{
    /// <summary>
    /// Clase que representa un cambio de estado de una orden de compra. 
    /// </summary>
    public class OrdenCompraCambioEstado : CambioEstado<OrdenCompraEstado>
    {
        /// <value>La propiedad <c>IdOrdenCompra</c> representa el valor identificatorio de la orden de compra a la que pertenece este cambio de estado.</value>
        public Guid IdOrdenCompra { get; set; }
    }
}
