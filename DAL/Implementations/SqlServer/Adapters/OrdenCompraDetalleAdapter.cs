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
    /// Implementación del patrón Adapter encargada de construir objetos de tipo <see cref="OrdenCompraDetalle"/> a partir de la información obtenida de la base de datos.
    /// </summary>
    internal sealed class OrdenCompraDetalleAdapter : IGenericAdapter<OrdenCompraDetalle>
    {
        #region Singleton
        /// <summary>
        /// Instancia única del adaptador.
        /// </summary>
        /// <remarks>
        /// Implementa el patrón de diseño Singleton para garantizar que exista una única instancia de <see cref="OrdenCompraDetalleAdapter"/> durante todo el ciclo de vida de la aplicación.
        /// </remarks>
        private readonly static OrdenCompraDetalleAdapter _instance = new OrdenCompraDetalleAdapter();

        /// <summary>
        /// Obtiene la instancia única del adaptador de los detalles de órdenes de compras.
        /// </summary>
        public static OrdenCompraDetalleAdapter Current
        {
            get
            {
                return _instance;
            }
        }

        /// <summary>
        /// Constructor privado para evitar la creación de instancias externas.
        /// </summary>
        private OrdenCompraDetalleAdapter()
        {
            //Implent here the initialization of your singleton
        }
        #endregion

        /// <summary>
        /// Adapta la información obtenida de la base de datos a un objeto de tipo <see cref="OrdenCompraDetalle"/>.
        /// </summary>
        /// <param name="obj">Datos recuperados de la consulta SQL.</param>
        /// <returns> Un objeto de tipo <see cref="OrdenCompraDetalle"/>.</returns>
        public OrdenCompraDetalle Adapt(object[] obj)
        {
            try
            {
                return new OrdenCompraDetalle()
                {
                    IdDetalleComp = Guid.Parse(obj[(int)OCDETALLECOLUMNA.idocdetalle].ToString()),
                    IdOrdenCompraAsignada = Guid.Parse(obj[(int)OCDETALLECOLUMNA.idordencompra].ToString()),
                    Producto = ProveedorMercaderiaSqlServerRepository.Current.GetById(Guid.Parse(obj[(int)OCDETALLECOLUMNA.idproveedormercaderia].ToString())),
                    Codigo = Convert.ToInt32(obj[(int)OCDETALLECOLUMNA.codigo]),
                    Cantidad = Convert.ToInt32(obj[(int)OCDETALLECOLUMNA.cantidad]),
                    PrecioUnitario = Convert.ToDecimal(obj[(int)OCDETALLECOLUMNA.preciounitario]),
                    SubtotalDetalle = Convert.ToDecimal(obj[(int)OCDETALLECOLUMNA.subtotal]),
                    FechaEntrega = Convert.ToDateTime(obj[(int)OCDETALLECOLUMNA.fechaentrega])
                };
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        /// <summary>
        /// Representa la posición de cada dato del detalle de la orden de compra dentro del vector de datos obtenido de la base de datos.
        /// </summary>
        /// <remarks>El orden de los elementos debe coincidir con el orden de las columnas devueltas por el stored procedure correspondiente.</remarks>
        public enum OCDETALLECOLUMNA
        {
            idocdetalle,
            idordencompra,
            idproveedormercaderia,
            codigo,
            cantidad,
            preciounitario,
            subtotal,
            fechaentrega
        }

    }
}
