using Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain
{
    /// <summary>
    /// Clase que define las propiedades del Stock de una Materia Prima.
    /// </summary>
    public class StockMP
    {
        /// <value>La propiedad <c>IdStockMP</c> representa el valor identificatorio único del Stock de una materia prima.</value>
        public Guid IdStockMP { get; set; }

        //public Sucursal SucursalAsignada { get; set; }

        /// <value>La propiedad <c>IdSucursalAsignada</c> representa el valor identificatorio único de la sucursal que contiene el stock de la materia prima.</value>
        public Guid IdSucursalAsignada { get; set; }

        /// <value>La propiedad <c>MateriaPrima</c> de tipo <see cref="Domain.MateriaPrima"/> representa la Materia Prima a la que queremos obtener/actualizar su stock.</value>
        public MateriaPrima MateriaPrima { get; set; }

        /// <value>La propiedad <c>Cantidad</c> representa el número de cantidad de materia prima actual.</value>
        public decimal Cantidad { get; set; }

        /// <value>La propiedad <c>Calidad</c> de tipo <see cref="List{MateriaPrimaCalidad}"/> representa los diferentes estados de calidad de la materia prima guardada.</value>
        /// <remarks>Al llegar la mercadería, ésta puede venir en en excelente estado o con incongruencias.</remarks>
        public List<MateriaPrimaCalidad> Calidad { get; set; }

    }
}
