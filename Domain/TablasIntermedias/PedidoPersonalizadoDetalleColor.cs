using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.TablasIntermedias
{
    /// <summary>
    /// Clase que define las propiedades de un PedidoPersonalizadoDetalleColor, la cual describirá el color de uno de los detalles del pedido personalizado.
    /// </summary>
    public class PedidoPersonalizadoDetalleColor
    {
        /// <value>La propiedad <c>IdPedidoPersonalizadoDetalleColor</c> representa el valor identificatorio único del PedidoPersonalizadoDetalleColor.</value>
        public Guid IdPedidoPersonalizadoDetalleColor { get; set; }

        /// <value>La propiedad <c>PedidoPersonalizadoDetalle</c> de tipo <see cref="Domain.PedidoPersonalizadoDetalle"/> representa el detalle del pedido personalizado.</value>
        public PedidoPersonalizadoDetalle PedidoPersonalizadoDetalle { get; set; }

        /// <value>La propiedad <c>Calidad</c> de tipo <see cref="Domain.Color"/> representa el color.</value>
        public Color Color { get; set; }
    }
}
