using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain
{
    /// <summary>
    /// Clase que representa el cambio de estado de un pedido de venta, registrando el estado anterior, el nuevo estado, la fecha del cambio y el responsable.
    /// </summary>
    public class PedidoVentaCambioEstado
    {

        public Guid IdPedidoVentaCambioEstado { get; set; }


        public Guid IdPedidoVenta { get; set; }


        public PedidoVentaEstado EstadoAnterior { get; set; }


        public PedidoVentaEstado EstadoNuevo { get; set; }

        /// <value>La propiedad <c>EmpleadoResponsable</c> de tipo <see cref="Domain.Empleado"/> representa el empleado que realizó el cambio de estado del pedido de venta.</value>
        public Empleado EmpleadoResponsable { get; set; }

        public DateTime FechaCambio { get; set; }

        /// <value>La propiedad <c>Observaciones</c> representa las observaciones realizadas por el empleado al momento de realizar el cambio de estado.</value>
        public string Observaciones { get; set; }
    }
}
