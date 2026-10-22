using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain
{
    /// <summary>
    /// Clase que define las propiedades de un MovimientoStockPF.
    /// </summary>
    public class MovimientoStockPF
    {
        /// <value>La propiedad <c>IdMovimientoStockPF</c> representa el valor identificatorio único del Medida.</value>
        public Guid IdMovimientoStockPF { get; set; }

        /// <value>La propiedad <c>IdMedida</c> representa el valor identificatorio único del Medida.</value>
        public Guid IdStockPF { get; set; }


        public String TipoMovimiento { get; set; }


        public int Cantidad { get; set; }


        public DateTime FechaMovimiento { get; set; }


        public FacturaDetalle FacturaDetalle { get; set; }


        public String Observacion { get; set; }
    }
}
