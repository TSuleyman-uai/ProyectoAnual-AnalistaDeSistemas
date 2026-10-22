using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain;

namespace DAL.Interfaces.RepositoryInterfaces
{
    /// <summary>
    /// Define el contrato para los repositorios de los detalles de facturas, proporcionando operaciones adicionales a las establecidas por el contrato genérico.
    /// </summary>
    public interface IFacturaDetalleRepository : IGenericRepository<FacturaDetalle>
    {
        ///// <summary>
        ///// Asigna el detalle de factura a una factura existente.
        ///// </summary>
        ///// <param name="idfacturadetalle">Objeto de tipo <see cref="Guid"/>> cargado con el ID del detalle de la factura.</param>
        ///// <param name="idfactura">Objeto de tipo <see cref="Guid"/>> cargado con el ID de la factura.</param>
        //void AsignarFactura(Guid idfacturadetalle, Guid idfactura);

        /// <summary>
        /// Deshabilita todos los detalles de una factura habilitado.
        /// </summary>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID de la factura.</param>
        void DisableByIdFactura(Guid id);

        /// <summary>
        /// Habilita todos los detalles de una factura deshabilitada.
        /// </summary>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID de la factura.</param>
        void EnableByIdFactura(Guid id);

        /// <summary>
        /// Trae la información de todos los detalles habilitados de una factura específica.
        /// </summary>
        /// <returns>Una lista de objetos de tipo <see cref="FacturaDetalle"/>> cargado con los datos de los detalles de factura encontrados.</returns>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID de la factura habilitado.</param>
        List<FacturaDetalle> GetListByIdFactura(Guid id);

        /// <summary>
        /// Trae la información de todos los detalles de facturas habilitados que contengan un producto final específico.
        /// </summary>
        /// <returns>Una lista de objetos de tipo <see cref="FacturaDetalle"/>> cargado con los datos de los detalles de factura encontrados.</returns>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID del producto final.</param>
        List<FacturaDetalle> GetListByIdProductoFinal(Guid id);

        /// <summary>
        /// Trae la información de todos los detalles, independientemente de su estado de habilitación, de una factura específica.
        /// </summary>
        /// <returns>Una lista de objetos de tipo <see cref="FacturaDetalle"/>> cargado con los datos de los detalles de factura encontrados..</returns>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID de la factura habilitado.</param>
        List<FacturaDetalle> GetListByIdFacturaIncludingDisabled(Guid id);

        /// <summary>
        /// Trae la información de todos los detalles de facturas, independientemente de su estado de habilitación, que contengan un producto final específico.
        /// </summary>
        /// <returns>Una lista de objetos de tipo <see cref="FacturaDetalle"/>> cargado con los datos de los detalles de factura encontrados.</returns>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID del producto final.</param>
        List<FacturaDetalle> GetListByIdProductoFinalIncludingDisabled(Guid id);
    }
}
