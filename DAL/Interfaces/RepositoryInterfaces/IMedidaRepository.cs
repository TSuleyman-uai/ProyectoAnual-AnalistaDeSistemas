using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain;

namespace DAL.Interfaces.RepositoryInterfaces
{
    /// <summary>
    /// Define el contrato para los repositorios de medidas, proporcionando operaciones adicionales a las establecidas por el contrato genérico.
    /// </summary>
    public interface IMedidaRepository : IGenericRepository<Medida>
    {

        /// <summary>
        /// Trae la información de todas las medidas habilitados utilizadas en un producto final específico.
        /// </summary>
        /// <returns>Una lista de objetos de tipo <see cref="Medida"/>> cargado con los datos de las medidas encontrados.</returns>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID del producto final habilitado.</param>
        List<Medida> GetListByIdProductoFinal(Guid id);

        /// <summary>
        /// Trae la información de todas las medidas habilitados utilizadas en un pedido personalizazdo específico.
        /// </summary>
        /// <returns>Una lista de objetos de tipo <see cref="Medida"/>> cargado con los datos de las medidas encontrados.</returns>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID del pedido personalizado habilitado.</param>
        List<Medida> GetListByIdPedidoPersonalizadoDetalle(Guid id);

        /// <summary>
        /// Trae la información de todas las medidas habilitados de un tipo de medida específico.
        /// </summary>
        /// <returns>Una lista de objetos de tipo <see cref="Medida"/>> cargado con los datos de las medidas encontrados.</returns>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID del tipo de medida habilitado.</param>
        List<Medida> GetListByIdMedidaTipo(Guid id);

        /// <summary>
        /// Trae la información de todas las medidas habilitados de un subtipo de medida específico.
        /// </summary>
        /// <returns>Una lista de objetos de tipo <see cref="Medida"/>> cargado con los datos de las medidas encontrados.</returns>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID del subtipo de medida habilitado.</param>
        List<Medida> GetListByIdMedidaSubtipo(Guid id);

        /// <summary>
        /// Trae la información de todas las medidas, independientemente de su estado de habilitación, utilizadas en un producto final específico.
        /// </summary>
        /// <returns>Una lista de objetos de tipo <see cref="Medida"/>> cargado con los datos de las medidas encontrados.</returns>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID del producto final.</param>
        List<Medida> GetListByIdProductoFinalIncludingDisabled(Guid id);

        /// <summary>
        /// Trae la información de todas las medidas, independientemente de su estado de habilitación, utilizadas en un pedido personalizazdo específico.
        /// </summary>
        /// <returns>Una lista de objetos de tipo <see cref="Medida"/>> cargado con los datos de las medidas encontrados.</returns>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID del pedido personalizado.</param>
        List<Medida> GetListByIdPedidoPersonalizadoDetalleIncludingDisabled(Guid id);

        /// <summary>
        /// Trae la información de todas las medidas, independientemente de su estado de habilitación,  de un tipo de medida específico.
        /// </summary>
        /// <returns>Una lista de objetos de tipo <see cref="Medida"/>> cargado con los datos de las medidas encontrados.</returns>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID del tipo de medida.</param>
        List<Medida> GetListByIdMedidaTipoIncludingDisabled(Guid id);

        /// <summary>
        /// Trae la información de todas las medidas, independientemente de su estado de habilitación,  de un subtipo de medida específico.
        /// </summary>
        /// <returns>Una lista de objetos de tipo <see cref="Medida"/>> cargado con los datos de las medidas encontrados.</returns>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID del subtipo de medida habilitado.</param>
        List<Medida> GetListByIdMedidaSubtipoIncludingDisabled(Guid id);
    }
}
