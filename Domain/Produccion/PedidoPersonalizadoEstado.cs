using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain
{
    /// <summary>
    /// Clase que clasifica los distintos estados que puede tener un pedido personalizado, desde el inicio hasta el fin de su ciclo de vida.
    /// </summary>
    public class PedidoPersonalizadoEstado
    {
        /// <value>La propiedad <c>IdPedidoPersonalizadoEstado</c> representa el valor identificatorio único del estado.</value>
        public Guid IdPedidoPersonalizadoEstado { get; set; }

        /// <value>La propiedad <c>Descripcion</c> representa el nombre identificatorio del estado.</value>
        public string Descripcion { get; set; }
    }
}
