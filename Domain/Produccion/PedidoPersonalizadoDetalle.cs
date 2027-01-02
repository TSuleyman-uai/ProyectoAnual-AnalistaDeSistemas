using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Domain.PedidoPersonalizado;

namespace Domain
{
    /// <summary>
    /// 
    /// </summary>
    public class PedidoPersonalizadoDetalle
    {
        /// <value>La propiedad <c>IdPedidoPersonalizadoDetalle</c> representa el valor identificatorio único del detalle del pedido personalizado.</value>
        public Guid IdPedidoPersonalizadoDetalle { get; set; }

        /// <value>La propiedad <c>IdPedidoPersonalizado</c> representa el valor identificatorio único del pedido personalizado.</value>
        public Guid IdPedidoPersonalizado { get; set; }

        /// <value>La propiedad <c>Estado</c> representa el estado del proceso actual del pedido personalizado.</value>
        public PedidoPersonalizadoEstado Estado { get; set; }

        // Datos del producto
        /// <value>La propiedad <c>Nombre</c> representa representa el nombre/descripción del producto personalizado.</value>
        public String Nombre { get; set; }

        /// <value>La propiedad <c>Subtipo</c> representa qué subtipo de producto es el producto personalizado.</value>
        public ProductoFinalSubtipo Subtipo { get; set; }

        /// <value>La propiedad <c>Colores</c> representa los colores que el cliente desea que tenga el producto personalizado.</value>
        public List<Color> Colores { get; set; }

        /// <value>La propiedad <c>Medidas</c> representa el listado de medidas que el cliente desea que tenga del producto personalizado.</value>
        public List<Medida> Medidas { get; set; }

        /// <value>La propiedad <c>Descripcion</c> representa la descripción completa y detallada por el Cliente acerca de su producto personalizado deseado.</value>
        /// <remarks>Dentro de esta descripción, el cliente debe detallar su pedido deseado de manera completa.</remarks>
        public String Descripcion { get; set; }

        /// <value>La propiedad <c>Cantidad</c> representa la cantidad de unidades solicitadas del producto personalizado.</value>
        public int Cantidad { get; set; }

        /// <value>La propiedad <c>PrecioUnitario</c> representa el precio por unidad del pedido personalizado.</value>
        public decimal PrecioUnitario { get; set; }

        /// <value>La propiedad <c>Costo</c> representa el costo del pedido personalizado.</value>
        public decimal Costo { get; set; }

        /// <value>La propiedad <c>Subtotal</c> representa el subtotal del pedido personalizado.</value>
        /// <remarks>Para obtener el valor de SubtotalDetalle se realiza <code>SubtotalDetalle = PrecioUnitario * Cantidad</code></remarks>
        public decimal SubtotalDetalle { get; set; }
    }
}
