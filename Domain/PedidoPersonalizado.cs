using Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Domain.ProductoFinal;

namespace Domain
{
    /// <summary>
    /// Clase que define las propeidades de un Pedido Personalizado hecho por un cliente.
    /// </summary>
    public class PedidoPersonalizado
    {
        /// <value>La propiedad <c>IdPedidoPersonalizado</c> representa el valor identificatorio único del Pedido Personalizado.</value>
        public Guid IdPedidoPersonalizado { get; set; }

        /// <value>La propiedad <c>Codigo</c> representa el valor alfanumérico del comprobante, es decir, del pedido personalizado.</value>
        public String Codigo { get; set; }

        /// <value>La propiedad <c>Cliente</c> de tipo <see cref="Domain.Cliente"/> representa el Cliente que generó el Pedido Personalizado.</value>
        public Cliente Cliente { get; set; }

        /// <value>La propiedad <c>FechaEmision</c> representa la fecha en la que se generó el Pedido Personalizado.</value>
        public DateTime FechaEmision { get; set; }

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
