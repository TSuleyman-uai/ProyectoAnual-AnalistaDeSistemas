using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain
{
    /// <summary>
    /// Clase que clasifica los distintos estados que puede tener una orden de compra enviada a un proveedor, desde el inicio hasta el fin de su ciclo de vida.
    /// </summary>
    public class OrdenCompraEstado
    {
        /// <value>La propiedad <c>IdOrdenCompraEstado</c> representa el valor identificatorio único del estado.</value>
        public Guid IdOrdenCompraEstado { get; set; }

        /// <value>La propiedad <c>Descripcion</c> representa el nombre identificatorio del estado.</value>
        public string Descripcion { get; set; }
    }
}
