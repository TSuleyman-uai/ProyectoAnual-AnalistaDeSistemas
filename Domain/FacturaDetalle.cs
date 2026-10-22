using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain
{
    /// <summary>
    /// Clase que define las propiedades del Detalle de productos en una Factura.
    /// Esta clase heredará los atributos de <see cref="ComprobanteDetalle"/>
    /// </summary>
    public class FacturaDetalle : ComprobanteDetalle
    {
        //public Factura Factura { get; set; }

        /// <value>La propiedad <c>IdFacturaAsignado</c> representa el valor identificatorio único de la factura asociada a este detalle.</value>
        public Guid IdFacturaAsignado { get; set; }

        /// <value>La propiedad <c>ProductoVendido</c> de tipo <see cref="ProductoFinal"/> representa el producto al cual se detalla en el detalle de la factura.</value>
        public ProductoFinal ProductoVendido { get; set; }

        /// <value>La propiedad <c>PrecioUnitario</c> representa el precio unitario histórico del producto final vendido.</value>
        public decimal PrecioUnitario { get; set; }

        /// <value>La propiedad <c>PorcenBonifProd</c> representa el porcentaje de bonificación presente en el precio unitario del producto final vendido.</value>
        /// <remarks>Este valor puede ser nulo, ya que el producto final puede no tener ningún descuento ni bonificación al momento de la venta.</remarks>
        public decimal PorcenBonifProd { get; set; }

        /// <value>La propiedad <c>BonifProd</c> representa la bonificación aplicado a cada precio unitario del producto final vendido.</value>
        /// <remarks>Para obtener el valor de BonifProd, se realiza: <code>BonifProd = PrecioUnitario * PorcenBonifProd / 100</code></remarks>
        public decimal BonifProd { get; set; }
    }
}

