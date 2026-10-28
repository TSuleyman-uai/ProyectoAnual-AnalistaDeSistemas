using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain
{
    /// <summary>
    /// Clase que define las propiedades de un RecepcionCompraDetalle.
    /// </summary>
    public class RecepcionCompraDetalle
    {
        /// <value>La propiedad <c>IdRecepcionCompraDetalle</c> representa el valor identificatorio único del Medida.</value>
        public Guid IdRecepcionCompraDetalle { get; set; }

        /// <value>La propiedad <c>IdRecepcionCompra</c> representa el valor identificatorio único del Medida.</value>
        public Guid IdRecepcionCompra { get; set; }


        public OrdenCompraDetalle OrdenCompraDetalle { get; set;}


        public int CantidadRecibida { get; set; }


        public DateTime FechaRecibida { get; set; }


        public string Observaciones { get; set; }
    }
}
