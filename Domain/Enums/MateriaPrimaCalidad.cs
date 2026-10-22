using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Enums
{
    /// <summary>
    /// Clase que clasifica los tipos de calidad que puede tener la Materia Prima en stock.
    /// </summary>
    public class MateriaPrimaCalidad
    {
        /// <value>La propiedad <c>IdMateriaPrimaCalidad</c> representa el valor identificatorio único de la calidad de la Materia Prima.</value>
        public Guid IdMateriaPrimaCalidad { get; set; }

        /// <value>La propiedad <c>Descripcion</c> representa la descripción de la calidad.</value>
        public string Descripcion { get; set; }
    }
}
