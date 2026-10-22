using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAL.Interfaces;
using Domain;
using static DAL.Implementations.SqlServer.Adapters.OrdenCompraDetalleAdapter;

namespace DAL.Implementations.SqlServer.Adapters
{
    /// <summary>
    /// Implementación del patrón Adapter encargada de construir objetos de tipo <see cref="PresupuestoDetalle"/> a partir de la información obtenida de la base de datos.
    /// </summary>
    internal sealed class PresupuestoDetalleAdapter : IGenericAdapter<PresupuestoDetalle>
    {
        #region Singleton
        /// <summary>
        /// Instancia única del adaptador.
        /// </summary>
        /// <remarks>
        /// Implementa el patrón de diseño Singleton para garantizar que exista una única instancia de <see cref="PresupuestoDetalleAdapter"/> durante todo el ciclo de vida de la aplicación.
        /// </remarks>
        private readonly static PresupuestoDetalleAdapter _instance = new PresupuestoDetalleAdapter();

        /// <summary>
        /// Obtiene la instancia única del adaptador de los detalles de presupuestos.
        /// </summary>
        public static PresupuestoDetalleAdapter Current
        {
            get
            {
                return _instance;
            }
        }

        /// <summary>
        /// Constructor privado para evitar la creación de instancias externas.
        /// </summary>
        private PresupuestoDetalleAdapter()
        {
            //Implent here the initialization of your singleton
        }
        #endregion

        /// <summary>
        /// Adapta la información obtenida de la base de datos a un objeto de tipo <see cref="PresupuestoDetalle"/>.
        /// </summary>
        /// <param name="obj">Datos recuperados de la consulta SQL.</param>
        /// <returns> Un objeto de tipo <see cref="PresupuestoDetalle"/>.</returns>
        public PresupuestoDetalle Adapt(object[] obj)
        {
            try
            {
                return new PresupuestoDetalle()
                {
                    IdDetalleComp = Guid.Parse(obj[(int)PEDIDOMPCOLUMNA.idpedidodetalle].ToString()),
                    IdPresupuestoAsignado = Guid.Parse(obj[(int)PEDIDOMPCOLUMNA.idpresupuesto].ToString()),
                    Mercaderia = ProveedorMercaderiaSqlServerRepository.Current.GetById(Guid.Parse(obj[(int)PEDIDOMPCOLUMNA.idproveedormercaderia].ToString())),
                    PrecioUnitarioAproximado = Decimal.Parse(obj[(int)PEDIDOMPCOLUMNA.preciounitarioaproximado].ToString()),
                    Cantidad = Int32.Parse(obj[(int)PEDIDOMPCOLUMNA.cantidad].ToString()),
                    SubtotalDetalle = Convert.ToDecimal(obj[(int)PEDIDOMPCOLUMNA.subtotalaproximado])

                };
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        /// <summary>
        /// Representa la posición de cada dato del detalle de presupuesto dentro del vector de datos obtenido de la base de datos.
        /// </summary>
        /// <remarks>El orden de los elementos debe coincidir con el orden de las columnas devueltas por el stored procedure correspondiente.</remarks>
        public enum PEDIDOMPCOLUMNA
        {
            idpedidodetalle,
            idpresupuesto,
            idproveedormercaderia,
            preciounitarioaproximado,
            cantidad,
            subtotalaproximado

        }
    }


}
