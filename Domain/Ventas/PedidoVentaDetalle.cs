using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain
{
    /// <summary>
    /// Clase que define las propiedades de un PedidoVentaDetalle.
    /// </summary>
    public class PedidoVentaDetalle
    {
        /// <value>La propiedad <c>IdPedidoVentaDetalle</c> representa el valor identificatorio único del Detalle de Comprobante.</value>
        public Guid IdPedidoVentaDetalle { get; set; }

        /// <value>La propiedad <c>IdPedidoVenta</c> representa el valor identificatorio único del Medida.</value>
        public Guid IdPedidoVenta { get; set; }

        /// <value>La propiedad <c>ProductoFinal</c> representa el producto al cual se detalla en el detalle de la factura.</value>
        public ProductoFinal ProductoFinal { get; set; }
            
        /// <value>La propiedad <c>PrecioUnitario</c> representa el precio unitario del producto final solicitado.</value>
        public Decimal PrecioUnitario { get; set; }

        /// <value>La propiedad <c>Cantidad</c> representa la cantidad de unidades solicitadas del producto.</value>
        public int Cantidad { get; set; }

        /// <value>La propiedad <c>PorcentajeBonificacion</c> representa el porcentaje de bonificación presente en el precio unitario del producto final.</value>
        /// <remarks>Este valor puede ser nulo, ya que el producto final puede no tener ningún descuento ni bonificación al momento de la venta.</remarks>
        public int PorcentajeBonificacion  { get; set; }

        /// <value>La propiedad <c>SubtotalDetalle</c> representa el cálculo del subtotal de este detalle.</value>
        /// <remarks>Para obtener el valor de SubtotalDetalle se realiza <code>SubtotalDetalle = PrecioUnitario * Cantidad * (1 − PorcentajeBonificacion / 100)</code></remarks>
        public decimal SubtotalDetalle { get; set; }
    }
}
