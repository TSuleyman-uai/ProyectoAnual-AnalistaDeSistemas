using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain;

namespace DAL.Interfaces.RepositoryInterfaces
{
    /// <summary>
    /// Define el contrato para los repositorios de los detalles de órdenes de compra, proporcionando operaciones adicionales a las establecidas por el contrato genérico.
    /// </summary>
    public interface IOrdenCompraDetalleRepository : IGenericRepository<OrdenCompraDetalle>
    {
        ///// <summary>
        ///// Asigna el detalle de orden de compra a una orden de compra existente.
        ///// </summary>
        ///// <param name="idocdetalle">Objeto de tipo <see cref="Guid"/>> cargado con el ID del detalle de la orden de compra.</param>
        ///// <param name="idoc">Objeto de tipo <see cref="Guid"/>> cargado con el ID de la orden de compra.</param>
        //void AsignarOrdenCompra(Guid idocdetalle, Guid idoc);

        /// <summary>
        /// Deshabilita todos los detalles de una orden de compra habilitado.
        /// </summary>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID de la orden de compra habilitado.</param>
        void DisableByIdOrdenCompra(Guid id);

        /// <summary>
        /// Habilita todos los detalles de una orden de compra deshabilitada.
        /// </summary>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID de la orden de compra deshabilitado.</param>
        void EnableByIdOrdenCompra(Guid id);

        /// <summary>
        /// Trae la información de todos los detalles habilitados de una orden de compra específica.
        /// </summary>
        /// <returns>Una lista de objetos de tipo <see cref="OrdenCompraDetalle"/>> cargado con los datos de los detalles de la orden de compra encontrados.</returns>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID de la orden de compra.</param>
        List<OrdenCompraDetalle> GetListByIdOrdenCompra(Guid id);

        /// <summary>
        /// Trae la información de todos los detalles de órdenes de compra habilitados que contengan una mercadería específica.
        /// </summary>
        /// <returns>Una lista de objetos de tipo <see cref="OrdenCompraDetalle"/>> cargado con los datos de los detalles de las órdenes de compra encontradas.</returns>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID de la mercadería.</param>
        List<OrdenCompraDetalle> GetListByIdProveedorMercaderia(Guid id);

        /// <summary>
        /// Trae la información de todos los detalles, independientemente de su estado de habilitación, de una orden de compra específica.
        /// </summary>
        /// <returns>Una lista de objetos de tipo <see cref="OrdenCompraDetalle"/>> cargado con los datos de los detalles de la orden de compra encontrados.</returns>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID de la orden de compra.</param>
        List<OrdenCompraDetalle> GetListByIdOrdenCompraIncludingDisabled(Guid id);

        /// <summary> 
        /// Trae la información de todos los detalles de órdenes de compra, independientemente de su estado de habilitación, que contengan una mercadería específica.
        /// </summary>
        /// <returns>Una lista de objetos de tipo <see cref="OrdenCompraDetalle"/>> cargado con los datos de los detalles de las órdenes de compra encontradas.</returns>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID de la mercadería.</param>
        List<OrdenCompraDetalle> GetListByIdProveedorMercaderiaIncludingDisabled(Guid id);
    }
}
