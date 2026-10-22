using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Enums
{
    /// <summary>
    /// Clase que clasifica los tipos de Materia Prima que se utilizarán en nuestro negocio.
    /// </summary>
    public class MateriaPrimaTipo
    {
        /// <value>La propiedad <c>IdMateriaPrimaTipo</c> representa el valor identificatorio único de la clasificación de la Materia Prima.</value>
        public Guid IdMateriaPrimaTipo { get; set; }

        /// <value>La propiedad <c>Descripcion</c> representa la descripción de la clasificación.</value>
        public string Descripcion { get; set; }
    }
}
