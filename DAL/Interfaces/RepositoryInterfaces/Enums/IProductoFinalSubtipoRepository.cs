using Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Interfaces.RepositoryInterfaces.Enums
{
    /// <summary>
    /// Define el contrato para los repositorios de subtipos de producto final, proporcionando operaciones adicionales a las establecidas por el contrato genérico.
    /// </summary>
    public interface IProductoFinalSubtipoRepository : IGenericRepository<ProductoFinalSubtipo>
    {
        /// <summary>
        /// Deshabilita todos los subtipos habilitados asociados a un tipo de producto final.
        /// </summary>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID del tipo de producto final.</param>
        void DisableByIdProductoFinalTipo(Guid id);

        /// <summary>
        /// Habilita todos los subtipos deshabilitados asociados a un tipo de producto final.
        /// </summary>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID del tipo de producto final.</param>
        void EnableByIdProductoFinalTipo(Guid id);

        /// <summary>
        /// Trae la información de todos los subtipos habilitados asociados a un tipo de producto final.
        /// </summary>
        /// <returns>Una lista de objetos de tipo <see cref="ProductoFinalSubtipo"/>> cargado con los datos de los subtipos de producto final encontrados.</returns>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID del tipo de producto final habilitado.</param>
        List<ProductoFinalSubtipo> GetListByIdProductoFinalTipo(Guid id);

        /// <summary>
        /// Trae la información de todos los subtipos, independientemente de su estado de habilitación, asociados a un tipo de producto final.
        /// </summary>
        /// <returns>Una lista de objetos de tipo <see cref="ProductoFinalSubtipo"/>> cargado con los datos de los subtipos de producto final encontrados.</returns>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID del tipo de producto final habilitado.</param>
        List<ProductoFinalSubtipo> GetListByIdProductoFinalTipoIncludingDisabled(Guid id);

    }
}
