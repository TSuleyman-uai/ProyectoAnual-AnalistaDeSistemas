using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain
{
    /// <summary>
    /// Clase que define las propiedades de una entidad MaterialUsado, siendo el desglose de materias primas de un producto final.
    /// </summary>
    public class MaterialUsado
    {
        /// <value>La propiedad <c>IdMaterialUsado</c> representa el valor identificatorio único del MaterialUsado.</value>
        public Guid IdMaterialUsado { get; set; }

        //public ProductoFinal ProductoFinal { get; set; }

        /// <value>La propiedad <c>IdProductoFinalAsignado</c> representa el valor identificatorio único del producto final asociado a este material usado.</value>
        public Guid IdProductoFinalAsignado { get; set; }

        /// <value>La propiedad <c>MateriaPrima</c> de tipo <see cref="Domain.MateriaPrima"/> representa la materia prima utilizada en el producto final.</value>
        public MateriaPrima MateriaPrima { get; set; }

        /// <value>La propiedad <c>CantidadMP</c> representa la cantidad de materia prima utilizada para fabricar el producto final.</value>
        public int CantidadMP { get; set; }
    }
}
