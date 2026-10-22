using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAL.Interfaces;
using Domain;

namespace DAL.Implementations.SqlServer.Adapters
{
    /// <summary>
    /// Implementación del patrón Adapter encargada de construir objetos de tipo <see cref="FacturaDetalle"/> a partir de la información obtenida de la base de datos.
    /// </summary>
    internal sealed class FacturaDetalleAdapter : IGenericAdapter<FacturaDetalle>
    {
        #region Singleton
        /// <summary>
        /// Instancia única del adaptador.
        /// </summary>
        /// <remarks>
        /// Implementa el patrón de diseño Singleton para garantizar que exista una única instancia de <see cref="FacturaDetalleAdapter"/> durante todo el ciclo de vida de la aplicación.
        /// </remarks>
        private readonly static FacturaDetalleAdapter _instance = new FacturaDetalleAdapter();

        /// <summary>
        /// Obtiene la instancia única del adaptador de los detalles de facturas.
        /// </summary>
        public static FacturaDetalleAdapter Current
        {
            get
            {
                return _instance;
            }
        }

        /// <summary>
        /// Constructor privado para evitar la creación de instancias externas.
        /// </summary>
        private FacturaDetalleAdapter()
        {
            //Implent here the initialization of your singleton
        }
        #endregion

        /// <summary>
        /// Adapta la información obtenida de la base de datos a un objeto de tipo <see cref="FacturaDetalle"/>.
        /// </summary>
        /// <param name="obj">Datos recuperados de la consulta SQL.</param>
        /// <returns> Un objeto de tipo <see cref="FacturaDetalle"/>.</returns>
        public FacturaDetalle Adapt(object[] obj)
        {
            try
            {
                return new FacturaDetalle()
                {
                    IdDetalleComp = Guid.Parse(obj[(int)FACTURADETALLECOLUMNA.idfacturadetalle].ToString()),
                    IdFacturaAsignado = Guid.Parse(obj[(int)FACTURADETALLECOLUMNA.idfactura].ToString()),
                    ProductoVendido = ProductoFinalSqlServerRepository.Current.GetById(Guid.Parse(obj[(int)FACTURADETALLECOLUMNA.idproductofinal].ToString())),
                    PrecioUnitario = Convert.ToDecimal(obj[(int)FACTURADETALLECOLUMNA.preciounitario]),
                    Cantidad = Convert.ToInt32(obj[(int)FACTURADETALLECOLUMNA.cantidad]),
                    PorcenBonifProd = Convert.ToDecimal(obj[(int)FACTURADETALLECOLUMNA.porcentajebonificacion]),
                    BonifProd = Convert.ToDecimal(obj[(int)FACTURADETALLECOLUMNA.bonificacion]),
                    SubtotalDetalle = Convert.ToDecimal(obj[(int)FACTURADETALLECOLUMNA.subtotaldetalle])
                };
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        /// <summary>
        /// Representa la posición de cada dato del detalle de la factura dentro del vector de datos obtenido de la base de datos.
        /// </summary>
        /// <remarks>El orden de los elementos debe coincidir con el orden de las columnas devueltas por el stored procedure correspondiente.</remarks>
        public enum FACTURADETALLECOLUMNA
        {
            idfacturadetalle,
            idfactura,
            idproductofinal,
            preciounitario,
            cantidad,
            porcentajebonificacion, 
            bonificacion,
            subtotaldetalle
        }
    }


}
