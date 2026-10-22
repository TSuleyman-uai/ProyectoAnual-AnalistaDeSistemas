using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.TablasIntermedias
{
    /// <summary>
    /// Clase que define las propiedades de un MateriaPrimaColor, la cual describirá el color de la materia prima.
    /// </summary>
    public class MateriaPrimaColor
    {
        /// <value>La propiedad <c>IdMateriaPrimaColor</c> representa el valor identificatorio único del MateriaPrimaColor.</value>
        public Guid IdMateriaPrimaColor { get; set; }

        /// <value>La propiedad <c>MateriaPrima</c> de tipo <see cref="Domain.MateriaPrima"/> representa la materia prima.</value>
        public MateriaPrima MateriaPrima { get; set; }

        /// <value>La propiedad <c>Calidad</c> de tipo <see cref="Domain.Color"/> representa el color.</value>
        public Color Color { get; set; }
    }
}
