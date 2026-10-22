using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Enums
{
    /// <summary>
    /// Clase que clasifica los subtipos de Medida que interactúan con nuestro sistema.
    /// </summary>
    public class MedidaSubtipo
    {
        /// <value>La propiedad <c>IdMedidaSubtipo</c> representa el valor identificatorio único del subtipo de Medida.</value>
        public Guid IdMedidaSubtipo { get; set; }

        /// <value>La propiedad <c>MedidaTipo</c> de tipo <see cref="Enums.MedidaTipo"/> representará a qué Tipo de Medida se subgrupará este subtipo.</value>
        public MedidaTipo MedidaTipo { get; set; }

        /// <value>La propiedad <c>Descripcion</c> representa la descripción de la clasificación.</value>
        public string Descripcion { get; set; }

        /// <value>La propiedad <c>Control</c> representa el nombre del control de Windows Forms al cual se le va a sociar.</value>
        public string Control { get; set; }
    }
}
