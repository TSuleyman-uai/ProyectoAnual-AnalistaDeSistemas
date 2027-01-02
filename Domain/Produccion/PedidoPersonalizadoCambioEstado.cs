using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain
{
    /// <summary>
    /// Clase que representa un cambio de estado de un pedido personalizado.
    /// </summary>
    public class PedidoPersonalizadoCambioEstado : CambioEstado<PedidoPersonalizadoEstado>
    {
        /// <value>La propiedad <c>IdPedidoPersonalizado</c> representa el valor identificatorio del pedido personalizado al que pertenece este cambio de estado.</value>
        public Guid IdPedidoPersonalizado { get; set; }
    }
}
