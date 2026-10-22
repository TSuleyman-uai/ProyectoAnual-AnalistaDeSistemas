using Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Interfaces.RepositoryInterfaces.Enums
{
    /// <summary>
    /// Define el contrato para los repositorios de subtipos de materia prima, proporcionando operaciones adicionales a las establecidas por el contrato genérico.
    /// </summary>
    public interface IMateriaPrimaSubtipoRepository : IGenericRepository<MateriaPrimaSubtipo>
    {
        /// <summary>
        /// Deshabilita todos los subtipos habilitados asociados a un tipo de materia prima.
        /// </summary>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID de la tipo de materia prima.</param>
        void DisableByIdMateriaPrimaTipo(Guid id);

        /// <summary>
        /// Habilita todos los subtipos deshabilitados asociados a un tipo de materia prima.
        /// </summary>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID del tipo de materia prima.</param>
        void EnableByIdMateriaPrimaTipo(Guid id);

        /// <summary>
        /// Trae la información de subtipos de materia prima asociados a un tipo de materia prima.
        /// </summary>
        /// <returns>Una lista de objetos de tipo <see cref="MateriaPrimaSubtipo"/>> cargado con los datos de los subtipos de materia prima encontrados.</returns>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID del tipo de materia prima.</param>
        List<MateriaPrimaSubtipo> GetListByIdMateriaPrimaTipo(Guid id);

        /// <summary>
        /// Trae la información de todos los subtipos, independientemente de su estado de habilitación, asociados a un tipo de materia prima.
        /// </summary>
        /// <returns>Una lista de objetos de tipo <see cref="MateriaPrimaSubtipo"/>> cargado con los datos de los subtipos de materia prima encontrados.</returns>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID del tipo de materia prima.</param>
        List<MateriaPrimaSubtipo> GetListByIdMateriaPrimaTipoIncludingDisabled(Guid id);
    }
}
