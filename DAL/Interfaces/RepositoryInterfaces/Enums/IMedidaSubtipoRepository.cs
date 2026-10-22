using Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Interfaces.RepositoryInterfaces.Enums
{
    /// <summary>
    /// Define el contrato para los repositorios de subtipos de medida, proporcionando operaciones adicionales a las establecidas por el contrato genérico.
    /// </summary>
    public interface IMedidaSubtipoRepository : IGenericRepository<MedidaSubtipo>
    {
        /// <summary>
        /// Deshabilita todos los subtipos habilitados asociados a un tipo de medida.
        /// </summary>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID de tipo de medida.</param>
        void DisableByIdMedidaTipo(Guid id);

        /// <summary>
        /// Habilita todos los subtipos deshabilitados asociados a un tipo de medida.
        /// </summary>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID del tipo de medida.</param>
        void EnableByIdMedidaTipo(Guid id);

        /// <summary>
        /// Trae la información de todos los subtipos habilitados asociados a un tipo de medida.
        /// </summary>
        /// <returns>Una lista de objetos de tipo <see cref="MedidaSubtipo"/>> cargado con los datos de los subtipos de medida encontrados.</returns>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID del tipo de medida habilitado.</param>

        List<MedidaSubtipo> GetListByIdMedidaTipo(Guid id);

        /// <summary>
        /// Trae la información de todos los subtipos habilitados asociados a un subtipo de producto final.
        /// </summary>
        /// <returns>Una lista de objetos de tipo <see cref="MedidaSubtipo"/>> cargado con los datos de los subtipos de medida encontrados.</returns>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID del subtipo de producto final.</param>
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        List<MedidaSubtipo> GetListByIdProductoFinalSubtipo(Guid id);

        /// <summary>
        /// Trae la información de todos los subtipos, independientemente de su estado de habilitación, asociados a un tipo de medida.
        /// </summary>
        /// <returns>Una lista de objetos de tipo <see cref="MedidaSubtipo"/>> cargado con los datos de los subtipos de medida encontrados.</returns>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID del tipo de medida habilitado.</param>
        List<MedidaSubtipo> GetListByIdMedidaTipoIncludingDisabled(Guid id);

        /// <summary>
        /// Trae la información de todos los subtipos, independientemente de su estado de habilitación, asociados a un subtipo de producto final.
        /// </summary>
        /// <returns>Una lista de objetos de tipo <see cref="MedidaSubtipo"/>> cargado con los datos de los subtipos de medida encontrados.</returns>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID del subtipo de producto final.</param>
        List<MedidaSubtipo> GetListByIdProductoFinalSubtipoIncludingDisabled(Guid id);
    }
}
