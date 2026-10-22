using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.TablasIntermedias
{
    /// <summary>
    /// Clase que define las propiedades de un PedidoPersonalizadoDetalleMedidas, la cual contendrá la medida que utilizará un pedido personalizado.
    /// </summary>
    public class PedidoPersonalizadoDetalleMedidas
    {
        /// <value>La propiedad <c>IdPedidoPersonalizadoDetalleMedidas</c> representa el valor identificatorio único del PedidoPersonalizadoDetalleMedidas.</value>
        public Guid IdPedidoPersonalizadoDetalleMedidas { get; set; }

        /// <value>La propiedad <c>Producto</c> de tipo <see cref="PedidoPersonalizadoDetalle"/> representa el producto del detalle del Pedido Personalizado.</value>
        public PedidoPersonalizadoDetalle ProductoDetalle { get; set; }

        /// <value>La propiedad <c>Medida</c> de tipo <see cref="Domain.Medida"/> representa qúe Medida se utiliza al fabricar el producto.</value>
        public Medida Medida { get; set; }
    }
}
