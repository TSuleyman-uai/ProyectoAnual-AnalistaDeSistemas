using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain;
using DAL.Interfaces;

namespace DAL.Implementations.SqlServer.Adapters
{
    /// <summary>
    /// Implementación del patrón Adapter encargada de construir objetos de tipo <see cref="StockPF"/> a partir de la información obtenida de la base de datos.
    /// </summary>
    internal sealed class StockProdAdapter : IGenericAdapter<StockPF>
    {
        #region Singleton
        /// <summary>
        /// Instancia única del adaptador.
        /// </summary>
        /// <remarks>
        /// Implementa el patrón de diseño Singleton para garantizar que exista una única instancia de <see cref="StockProductoFinalAdapter"/> durante todo el ciclo de vida de la aplicación.
        /// </remarks>
        private readonly static StockProdAdapter _instance = new StockProdAdapter();

        /// <summary>
        /// Obtiene la instancia única del adaptador de stocks de productos finales.
        /// </summary>
        public static StockProdAdapter Current
        {
            get
            {
                return _instance;
            }
        }

        /// <summary>
        /// Constructor privado para evitar la creación de instancias externas.
        /// </summary>
        private StockProdAdapter()
        {
            //Implent here the initialization of your singleton
        }
        #endregion

        /// <summary>
        /// Adapta la información obtenida de la base de datos a un objeto de tipo <see cref="StockPF"/>.
        /// </summary>
        /// <param name="obj">Datos recuperados de la consulta SQL.</param>
        /// <returns> Un objeto de tipo <see cref="StockPF"/>.</returns>
        public StockPF Adapt(object[] obj)
        {
            try
            {
                return new StockPF()
                {
                    IdStockPF = Guid.Parse(obj[(int)STOCKPFCOLUMNA.idstockpf].ToString()),
                    IdSucursalAsignada = Guid.Parse(obj[(int)STOCKPFCOLUMNA.idsucursal].ToString()),
                    ProductoFinal = ProductoFinalSqlServerRepository.Current.GetById(Guid.Parse(obj[(int)STOCKPFCOLUMNA.idproductofinal].ToString())),
                    Cantidad = Convert.ToDecimal(obj[(int)STOCKPFCOLUMNA.cantidad])
                };
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        /// <summary>
        /// Representa la posición de cada dato del stock de producto final dentro del vector de datos obtenido de la base de datos.
        /// </summary>
        /// <remarks>El orden de los elementos debe coincidir con el orden de las columnas devueltas por el stored procedure correspondiente.</remarks>
        public enum STOCKPFCOLUMNA
        {
            idstockpf,
            idsucursal,
            idproductofinal,
            cantidad
        }
    }


}
