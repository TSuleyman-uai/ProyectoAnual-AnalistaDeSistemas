using Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain
{
    /// <summary>
    /// Clase que define las propiedades de una Materia prima.
    /// </summary>
    public class MateriaPrima
    {
        /// <value>La propiedad <c>IdMateriaPrima</c> representa el valor identificatorio único de la Materia prima.</value>
        public Guid IdMateriaPrima { get; set; }

        /// <value>La propiedad <c>Codigo</c> representa el valor alfanumérico identificatorio de la MateriaPrima.</value>
        public String Codigo { get; set; }

        /// <value>La propiedad <c>Subtipo</c> de tipo <see cref="MateriaPrimaSubtipo"/> representa qué subtipo de Materia prima es.</value>
        public MateriaPrimaSubtipo Subtipo { get; set; }

        /// <value>La propiedad <c>Colores</c> de tipo <see cref="List{Domain.Color}<"/> representa los colores que tiene la Materia prima.</value>
        public List<Color> Colores { get; set; }

        /// <value>La propiedad <c>UnidadMedida</c> de tipo <see cref="Unidades"/> representa la medida por la que se determina la materia prima.</value>
        public Unidades UnidadMedida { get; set; }

        /// <value>La propiedad <c>ProveedorComprado</c> de tipo <see cref="Proveedor"/> representa a qué Proveedor le fue comprada la Materia prima.</value>
        public Proveedor ProveedorComprado { get; set; }

        /// <value>La propiedad <c>PrecioHistorico</c> representa a qué precio fue comprada la Materia prima, representado en cada 100 gramos.</value>
        public decimal PrecioHistorico { get; set; }

        /// <value>La propiedad <c>PrecioActual</c> representa el precio aumentado de la Materia Prima a partir de la revalorización mensual a causa de la inflación de Argentina.</value>
        public decimal PrecioActual { get; set; }

        /// <value>La propiedad <c>StockRecomendado</c> representa él número recomendado de stock de Materia prima.</value>
        public Int32 StockRecomendado { get; set; }

        /// <value>La propiedad <c>Extra</c> representa la descripción extra que puede tener la Materia prima.</value>
        /// <remarks>Este valor puede ser nulo.</remarks>
        public String Extra { get; set; }

        /// <value>La propiedad <c>Unidades</c> representa un enum de los distintos tipos de unidades de Materia prima posibles.</value>
        public enum Unidades
        {
            Unidades = 1,
            Gramos = 1,
            Kilogramos = 10,
            Mililitros = 1,
            Litros = 10
        }
    }
}
