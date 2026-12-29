using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain
{
    /// <summary>
    /// Clase que define las propiedades de un MovimientoStockMP.
    /// </summary>
    public class MovimientoStockMP
    {
        /// <value>La propiedad <c>IdMovimientoStockMP</c> representa el valor identificatorio único del Medida.</value>
        public Guid IdMovimientoStockMP { get; set; }

        /// <value>La propiedad <c>IdMedida</c> representa el valor identificatorio único del Medida.</value>
        public Guid IdStockPF { get; set; }


        public String TipoMovimiento { get; set; }


        public int Cantidad { get; set; }


        public DateTime FechaMovimiento { get; set; }


        public RecepcionCompraDetalle RecepcionCompraDetalle { get; set; }


        public ProductoFinal ProductoFinal { get; set; }


        public PedidoPersonalizadoDetalle PedidoPersonalizadoDetalle { get; set; }


        public String Observacion { get; set; }
    }
}
