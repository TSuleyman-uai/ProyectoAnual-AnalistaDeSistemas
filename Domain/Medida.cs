using Domain.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain
{
    /// <summary>
    /// Clase que define las propiedades de una Medida.
    /// </summary>
    public class Medida
    {
        /// <value>La propiedad <c>IdMedida</c> representa el valor identificatorio único del Medida.</value>
        public Guid IdMedida { get; set; }

        /// <value>La propiedad <c>Codigo</c> representa el valor alfanumérico identificatorio de la Medida.</value>
        public String Codigo { get; set; }

        /// <value>La propiedad <c>Subtipo</c> de tipo <see cref="MedidaSubtipo"/> representa la subcategoría a la cual representa la Medida.</value>
        public MedidaSubtipo Subtipo { get; set; }

        /// <value>La propiedad <c>Descripcion</c> representa el nombre o descripción de la Medida.</value>
        public String Descripcion { get; set; }

        /// <value>La propiedad <c>Unidad</c> representa el nombre o descripción de la unidad utilizada en la medición.</value>
        public EnumUnidad Unidad { get; set; }

        /// <value>La propiedad <c>Numero</c> representa el valor numérico de medición de la Medida.</value>
        public decimal Numero { get; set; }

        public enum EnumUnidad
        {
            Milimetros,
            Centimetros,
            Metros
        }
    }
}
