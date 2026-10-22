using DAL.Interfaces;
using Domain.Enums;
using DAL.Implementations.SqlServer.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Implementations.SqlServer.Adapters.EnumAdapters
{
    /// <summary>
    /// Implementación del patrón Adapter encargada de construir objetos de tipo <see cref="ProductoFinalSubtipo"/> a partir de la información obtenida de la base de datos.
    /// </summary>
    public sealed class ProductoFinalSubtipoAdapter : IGenericAdapter<ProductoFinalSubtipo>
    {
        #region Singleton
        /// <summary>
        /// Instancia única del adaptador.
        /// </summary>
        /// <remarks>
        /// Implementa el patrón de diseño Singleton para garantizar que exista una única instancia de <see cref="ProductoFinalSubtipoAdapter"/> durante todo el ciclo de vida de la aplicación.
        /// </remarks>
        private readonly static ProductoFinalSubtipoAdapter _instance = new ProductoFinalSubtipoAdapter();

        /// <summary>
        /// Obtiene la instancia única del adaptador de subtipos de producto final.
        /// </summary>
        public static ProductoFinalSubtipoAdapter Current
        {
            get
            {
                return _instance;
            }
        }

        /// <summary>
        /// Constructor privado para evitar la creación de instancias externas.
        /// </summary>
        private ProductoFinalSubtipoAdapter()
        {
            //Implent here the initialization of your singleton
        }
        #endregion

        /// <summary>
        /// Adapta la información obtenida de la base de datos a un objeto de tipo <see cref="ProductoFinalSubtipo"/>.
        /// </summary>
        /// <param name="obj">Datos recuperados de la consulta SQL.</param>
        /// <returns> Un objeto de tipo <see cref="ProductoFinalSubtipo"/>.</returns>
        public ProductoFinalSubtipo Adapt(object[] obj)
        {
            try
            {
                return new ProductoFinalSubtipo()
                {
                    IdProductoFinalSubtipo = Guid.Parse(obj[(int)PRODUCTOFINALSUBTIPOCOLUMNA.idproductofinalsubtipo].ToString()),
                    PFTipo = ProductoFinalTipoSqlServerRepository.Current.GetById(Guid.Parse(obj[(int)PRODUCTOFINALSUBTIPOCOLUMNA.idproductofinaltipo].ToString())),
                    Descripcion = obj[(int)PRODUCTOFINALSUBTIPOCOLUMNA.descripcion].ToString(),
                    MedidasPredeterminadas = MedidaSubtipoSqlServerRepository.Current.GetListByIdProductoFinalSubtipo(Guid.Parse(obj[(int)PRODUCTOFINALSUBTIPOCOLUMNA.idproductofinalsubtipo].ToString()))
                };
            }
            catch (Exception ex)
            {

                throw;
            }

        }

        /// <summary>
        /// Representa la posición de cada dato del subtipo de producto final dentro del vector de datos obtenido de la base de datos.
        /// </summary>
        /// <remarks>El orden de los elementos debe coincidir con el orden de las columnas devueltas por el stored procedure correspondiente.</remarks>
        public enum PRODUCTOFINALSUBTIPOCOLUMNA
        {
            idproductofinalsubtipo,
            idproductofinaltipo,
            descripcion
        }
    }

}
