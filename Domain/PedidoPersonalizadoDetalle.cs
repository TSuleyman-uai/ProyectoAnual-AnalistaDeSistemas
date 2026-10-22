using Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Domain.PedidoPersonalizado;

namespace Domain
{
    public class PedidoPersonalizadoDetalle
    {
        /// <value>La propiedad <c>IdPedidoPersonalizadoDetalle</c> representa el valor identificatorio único del detalle del pedido personalizado.</value>
        public Guid IdPedidoPersonalizadoDetalle { get; set; }

        /// <value>La propiedad <c>IdPedidoPersonalizado</c> representa el valor identificatorio único del Pedido Personalizado.</value>
        public Guid IdPedidoPersonalizado { get; set; }

        // Datos del producto
        /// <value>La propiedad <c>Nombre</c> representa representa el nombre/descripción del producto personalizado.</value>
        public String Nombre { get; set; }

        /// <value>La propiedad <c>Subtipo</c> de tipo <see cref="ProductoFinalTipo"/> representa qué subtipo de producto es el producto personalizado.</value>
        public ProductoFinalSubtipo Subtipo { get; set; }

        /// <value>La propiedad <c>Colores</c> de tipo <see cref="List{Domain.Color}"/> representa los colores que el Cliente desea que tenga el producto personalizado.</value>
        public List<Color> Colores { get; set; }

        /// <value>La propiedad <c>Medidas</c> de tipo <see cref="List{PedidoPersonalizadoMedidas}"/> representa el listado de medidas que el Cliente desea que tenga del producto personalizado.</value>
        public List<Medida> Medidas { get; set; }

        /// <value>La propiedad <c>Descripcion</c> representa la descripción completa y detallada por el Cliente acerca de su producto personalizado deseado.</value>
        /// <remarks>Dentro de esta descripción, el cliente debe detallar su pedido deseado de manera completa.</remarks>
        public String Descripcion { get; set; }

        ///  <value></value>
        public int Cantidad { get; set; }

        /// <value>La propiedad <c>PrecioUnitario</c> representa el precio por unidad del Pedido Personalizado.</value>
        public decimal PrecioUnitario { get; set; }

        /// <value>La propiedad <c>Costo</c> representa el costo del Pedido Personalizado.</value>
        public decimal Costo { get; set; }

        /// <value>La propiedad <c>Subtotal</c> representa el subtotal del Pedido Personalizado.</value>
        public decimal Subtotal { get; set; }

        /// <value>La propiedad <c>Estado</c> de tipo <see cref="Estados"/> representa el estado de proceso actual del pedido personalizado.</value>
        public Estados Estado { get; set; }


        /// <value>La propiedad <c>Estados</c> representa un enum con los distintos estados de proceso que pasará un pedido personalizado.</value>
        public enum Estados
        {
            Determinar,
            Aprobado,
            Rechazado,
            Finalizado
        }
    }
}
