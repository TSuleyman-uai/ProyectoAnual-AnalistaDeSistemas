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
    public class PedidoVentaDetalle : ComprobanteDetalle
    {
        /// <value>La propiedad <c>IdPedidoVenta</c> representa el valor identificatorio único del Medida.</value>
        public Guid IdPedidoVenta { get; set; }


        public FacturaDetalle FacturaDetalle { get; set; }


        public ProductoFinal ProductoFinal { get; set; }


        public Decimal PrecioUnitario { get; set; }


        public Decimal PorcentajeBonificacion  { get; set; }


        public Decimal Bonificacion {  get; set; }
    }
}
