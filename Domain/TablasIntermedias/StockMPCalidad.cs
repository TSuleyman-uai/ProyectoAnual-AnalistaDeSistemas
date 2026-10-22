using Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.TablasIntermedias
{
    /// <summary>
    /// Clase que define las propiedades de un StockMPCalidad, la cual describirá la calidad de la materia prima en stock.
    /// </summary>
    public class StockMPCalidad
    {
        /// <value>La propiedad <c>IdStockMPCalidad</c> representa el valor identificatorio único del StockMPCalidad.</value>
        public Guid IdStockMPCalidad { get; set; }

        /// <value>La propiedad <c>StockMP</c> de tipo <see cref="Domain.StockMP"/> representa el stock de materia prima.</value>
        public StockMP StockMP { get; set; }

        /// <value>La propiedad <c>Calidad</c> de tipo <see cref="MateriaPrimaCalidad"/> representa el estado de calidad de la materia prima en stock.</value>
        public MateriaPrimaCalidad Calidad { get; set; }
    }
}
