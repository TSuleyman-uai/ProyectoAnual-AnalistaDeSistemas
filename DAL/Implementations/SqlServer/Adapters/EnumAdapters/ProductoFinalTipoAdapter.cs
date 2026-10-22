using DAL.Interfaces;
using Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Implementations.SqlServer.Adapters.EnumAdapters
{
    /// <summary>
    /// Implementación del patrón Adapter encargada de construir objetos de tipo <see cref="ProductoFinalTipo"/> a partir de la información obtenida de la base de datos.
    /// </summary>
    internal sealed class ProductoFinalTipoAdapter : IGenericAdapter<ProductoFinalTipo>
    {
        #region Singleton
        /// <summary>
        /// Instancia única del adaptador.
        /// </summary>
        /// <remarks>
        /// Implementa el patrón de diseño Singleton para garantizar que exista una única instancia de <see cref="ProductoFinalTipoAdapter"/> durante todo el ciclo de vida de la aplicación.
        /// </remarks>
        private readonly static ProductoFinalTipoAdapter _instance = new ProductoFinalTipoAdapter();

        /// <summary>
        /// Obtiene la instancia única del adaptador de tipos de producto final.
        /// </summary>
        public static ProductoFinalTipoAdapter Current
        {
            get
            {
                return _instance;
            }
        }

        /// <summary>
        /// Constructor privado para evitar la creación de instancias externas.
        /// </summary>
        private ProductoFinalTipoAdapter()
        {
            //Implent here the initialization of your singleton
        }
        #endregion

        /// <summary>
        /// Adapta la información obtenida de la base de datos a un objeto de tipo <see cref="ProductoFinalTipo"/>.
        /// </summary>
        /// <param name="obj">Datos recuperados de la consulta SQL.</param>
        /// <returns> Un objeto de tipo <see cref="ProductoFinalTipo"/>.</returns>
        public ProductoFinalTipo Adapt(object[] obj)
        {
            try
            {
                return new ProductoFinalTipo()
                {
                    IdProductoFinalTipo = Guid.Parse(obj[(int)PRODUCTOFINALTIPOCOLUMNA.idproductofinaltipo].ToString()),
                    Descripcion = obj[(int)PRODUCTOFINALTIPOCOLUMNA.descripcion].ToString()
                };
            }
            catch (Exception ex)
            {

                throw;
            }

        }

        /// <summary>
        /// Representa la posición de cada dato del tipo de producto final dentro del vector de datos obtenido de la base de datos.
        /// </summary>
        /// <remarks>El orden de los elementos debe coincidir con el orden de las columnas devueltas por el stored procedure correspondiente.</remarks>
        public enum PRODUCTOFINALTIPOCOLUMNA
        {
            idproductofinaltipo,
            descripcion
        }
    }

}
