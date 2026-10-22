using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain;
using DAL.Interfaces;
using static Domain.ProductoFinal;
using DAL.Implementations.SqlServer.Enums;
using Domain.Enums;
using static DAL.Implementations.SqlServer.Adapters.PedidoPersonalizadoAdapter;

namespace DAL.Implementations.SqlServer.Adapters
{
    /// <summary>
    /// Implementación del patrón Adapter encargada de construir objetos de tipo <see cref="ProductoFinal"/> a partir de la información obtenida de la base de datos.
    /// </summary>
    internal sealed class ProductoFinalAdapter : IGenericAdapter<ProductoFinal>
    {
        #region Singleton
        /// <summary>
        /// Instancia única del adaptador.
        /// </summary>
        /// <remarks>
        /// Implementa el patrón de diseño Singleton para garantizar que exista una única instancia de <see cref="ProductoFinalAdapter"/> durante todo el ciclo de vida de la aplicación.
        /// </remarks>
        private readonly static ProductoFinalAdapter _instance = new ProductoFinalAdapter();

        /// <summary>
        /// Obtiene la instancia única del adaptador de productos finales.
        /// </summary>
        public static ProductoFinalAdapter Current
        {
            get
            {
                return _instance;
            }
        }

        /// <summary>
        /// Constructor privado para evitar la creación de instancias externas.
        /// </summary>
        private ProductoFinalAdapter()
        {
            //Implent here the initialization of your singleton
        }
        #endregion

        /// <summary>
        /// Adapta la información obtenida de la base de datos a un objeto de tipo <see cref="ProductoFinal"/>.
        /// </summary>
        /// <param name="obj">Datos recuperados de la consulta SQL.</param>
        /// <returns> Un objeto de tipo <see cref="ProductoFinal"/>.</returns>
        public ProductoFinal Adapt(object[] obj)
        {
            try
            {
                ProductoFinalSubtipo pfsubtipo = ProductoFinalSubtipoSqlServerRepository.Current.GetById(Guid.Parse(obj[(int)PFCOLUMNA.idproductofinalsubtipo].ToString()));

                return new ProductoFinal()
                {
                    IdProductoFinal = Guid.Parse(obj[(int)PFCOLUMNA.idproductofinal].ToString()),
                    Codigo = obj[(int)PFCOLUMNA.codigo].ToString(),
                    Nombre = obj[(int)PFCOLUMNA.nombre].ToString(),
                    Subtipo = pfsubtipo,
                    Colores = ColorSqlServerRepository.Current.GetListByIdProductoFinal(Guid.Parse(obj[(int)PFCOLUMNA.idproductofinal].ToString())),
                    MaterialUsado = MaterialUsadoSqlServerRepository.Current.GetListByIdProductoFinal(Guid.Parse(obj[(int)PFCOLUMNA.idproductofinal].ToString())),
                    PrecioUnitario = Convert.ToDecimal(obj[(int)PFCOLUMNA.precio]),
                    Costo = Convert.ToDecimal(obj[(int)PFCOLUMNA.costo]),
                    Medidas = MedidaSqlServerRepository.Current.GetListByIdProductoFinal(Guid.Parse(obj[(int)PFCOLUMNA.idproductofinal].ToString())),
                    Extra = Convert.ToString(obj[(int)PFCOLUMNA.extra])
                };

                //ProductoFinal productoFinal = new ProductoFinal();
                //productoFinal.IdProductoFinal = Guid.Parse(obj[(int)PFCOLUMNA.idproductofinal].ToString());
                //productoFinal.Codigo = obj[(int)PFCOLUMNA.codigo].ToString();
                //productoFinal.Nombre = obj[(int)PFCOLUMNA.nombre].ToString();
                //productoFinal.Subtipo = ProductoFinalSubtipoSqlServerRepository.Current.GetById(Guid.Parse(obj[(int)PFCOLUMNA.idproductofinalsubtipo].ToString()));
                //productoFinal.Color = obj[(int)PFCOLUMNA.color].ToString().Split('º').ToList();
                //productoFinal.MaterialUsado = MaterialUsadoSqlServerRepository.Current.GetListByIdProductoFinal(Guid.Parse(obj[(int)PFCOLUMNA.idproductofinal].ToString()));
                //productoFinal.PrecioUnitario = Single.Parse(obj[(int)PFCOLUMNA.precio].ToString());
                //productoFinal.Costo = Single.Parse(obj[(int)PFCOLUMNA.costo].ToString());
                //productoFinal.Medidas = MedidaSqlServerRepository.Current.GetListByIdProductoFinal(Guid.Parse(obj[(int)PFCOLUMNA.idproductofinal].ToString()));
                //productoFinal.Extra = Convert.ToString(obj[(int)PFCOLUMNA.extra]);

                //return productoFinal;
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        /// <summary>
        /// Representa la posición de cada dato del producto final dentro del vector de datos obtenido de la base de datos.
        /// </summary>
        /// <remarks>El orden de los elementos debe coincidir con el orden de las columnas devueltas por el stored procedure correspondiente.</remarks>
        public enum PFCOLUMNA
        {
            idproductofinal,
            codigo,
            nombre,
            idproductofinalsubtipo,
            precio,
            costo,
            extra
        }
    }


}
