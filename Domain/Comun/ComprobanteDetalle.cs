using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain
{
    /// <summary>
    /// Clase que define las propiedades de un Detalle de productos dentro de un Comprobante.
    /// </summary>
    public abstract class ComprobanteDetalle
    {
        /// <value>La propiedad <c>IdDetalleComp</c> representa el valor identificatorio único del Detalle de Comprobante.</value>
        public Guid IdDetalleComp { get; set; }

        /// <value>La propiedad <c>Cantidad</c> representa la cantidad de unidades del producto, ya sea vendidos o comprados.</value>
        public int Cantidad { get; set; }

        /// <value>La propiedad <c>SubtotalDetalle</c> representa el cálculo de precio subtotal relacionado con la cantidad y el precio unitario del producto.</value>
        public decimal SubtotalDetalle { get; set; }

    }
}
