using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain
{
    /// <summary>
    /// Clase que clasifica los medios de pago con los que un cliente puede abonar una factura.
    /// </summary>
    public class MedioPago
    {
        /// <value>La propiedad <c>IdMedioPago</c> representa el valor identificatorio único del medio de pago.</value>
        public Guid IdMedioPago { get; set; }

        /// <value>La propiedad <c>Descripcion</c> representa el nombre del medio de pago.</value>
        public string Descripcion { get; set; }
    }
}
