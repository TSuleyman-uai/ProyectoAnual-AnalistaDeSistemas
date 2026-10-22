using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain;

namespace DAL.Interfaces.RepositoryInterfaces
{
    /// <summary>
    /// Define el contrato para los repositorios de productos finales, proporcionando operaciones adicionales a las establecidas por el contrato genérico.
    /// </summary>
    public interface IProductoFinalRepository : IGenericRepository<ProductoFinal>
    {
        /// <summary>
        /// Trae la información de todos los productos finales habilitados asociados a una medida.
        /// </summary>
        /// <returns>Una lista de objetos de tipo <see cref="ProductoFinal"/>> cargado con los datos de los productos finales encontradas.</returns>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID de la medida.</param>
        List<ProductoFinal> GetListByIdMedida(Guid id);

        /// <summary>
        /// Trae la información de todos los productos finales habilitados asociados a un tipo de producto final.
        /// </summary>
        /// <returns>Una lista de objetos de tipo <see cref="ProductoFinal"/>> cargado con los datos de las productos finales encontradas.</returns>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID del tipo de producto final.</param>
        List<ProductoFinal> GetListByIdProductoFinalTipo(Guid id);

        /// <summary>
        /// Trae la información de todos los productos finales habilitados asociados a un subtipo de producto final.
        /// </summary>
        /// <returns>Una lista de objetos de tipo <see cref="ProductoFinal"/>> cargado con los datos de las productos finales encontradas.</returns>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID del subtipo de producto final.</param>
        List<ProductoFinal> GetListByIdProductoFinalSubtipo(Guid id);

        /// <summary>
        /// ????
        /// </summary>
        /// <param name="nombreycolor"></param>
        /// <returns></returns>
        List<ProductoFinal> GetListBySelectByNombreYColor(string nombreYColor);

        /// <summary>
        /// Trae la información de todos los productos finales, independientemente de su estado de habilitación, asociados a una medida.
        /// </summary>
        /// <returns>Una lista de objetos de tipo <see cref="ProductoFinal"/>> cargado con los datos de los productos finales encontradas.</returns>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID de la medida.</param>
        List<ProductoFinal> GetListByIdMedidaIncludingDisabled(Guid id);

        /// <summary>
        /// Trae la información de todos los productos finales, independientemente de su estado de habilitación, asociados a un tipo de producto final.
        /// </summary>
        /// <returns>Una lista de objetos de tipo <see cref="ProductoFinal"/>> cargado con los datos de las productos finales encontradas.</returns>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID del tipo de producto final.</param>
        List<ProductoFinal> GetListByIdProductoFinalTipoIncludingDisabled(Guid id);

        /// <summary>
        /// Trae la información de todos los productos finales, independientemente de su estado de habilitación, asociados a un sybtipo de producto final.
        /// </summary>
        /// <returns>Una lista de objetos de tipo <see cref="ProductoFinal"/>> cargado con los datos de las productos finales encontradas.</returns>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID del subtipo de producto final.</param>
        List<ProductoFinal> GetListByIdProductoFinalSubtipoIncludingDisabled(Guid id);

        /// <summary>
        /// ????
        /// </summary>
        /// <param name="nombreycolor"></param>
        /// <returns></returns>
        List<ProductoFinal> GetListBySelectByNombreYColorIncludingDisabled(string nombreYColor);
    }
}
