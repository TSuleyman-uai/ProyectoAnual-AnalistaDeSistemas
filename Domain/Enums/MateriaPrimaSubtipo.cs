using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Enums
{
    /// <summary>
    /// Clase que clasifica los subtipos de Materia Prima que se utilizarán en nuestro negocio.
    /// </summary>
    public class MateriaPrimaSubtipo
    {
        /// <value>La propiedad <c>IdMateriaPrimaSubtipo</c> representa el valor identificatorio único del subtipo de Materia Prima.</value>
        public Guid IdMateriaPrimaSubtipo { get; set; }

        /// <value>La propiedad <c>MateriaPrimaTipo</c> de tipo <see cref="MateriaPrimaTipo"/> representará a qué Tipo de Materia Prima se subgrupará este subtipo.</value>
        public MateriaPrimaTipo MPTipo { get; set; }

        /// <value>La propiedad <c>Descripcion</c> representa la descripción de la clasificación.</value>
        public string Descripcion { get; set; }
    }
}
