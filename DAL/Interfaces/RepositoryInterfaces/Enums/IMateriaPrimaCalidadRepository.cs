using Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Interfaces.RepositoryInterfaces.Enums
{
    /// <summary>
    /// Define el contrato para los repositorios de calidades de materias primas, proporcionando operaciones adicionales a las establecidas por el contrato genérico.
    /// </summary>
    internal interface IMateriaPrimaCalidadRepository : IGenericRepository<MateriaPrimaCalidad>
    {
        /// <summary>
        /// Trae la información de todas las calidades habilitadas asociados a un stock de materia prima.
        /// </summary>
        /// <returns>Una lista de objetos de tipo <see cref="MateriaPrimaCalidad"/>> cargado con los datos de las calidades de materia prima encontradas.</returns>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID del stock de materia prima.</param>
        List<MateriaPrimaCalidad> GetListByIdStockMP(Guid id);

        /// <summary>
        /// Trae la información de todas las calidades, independientemente de su estado de habilitación, asociados a un stock de materia prima.
        /// </summary>
        /// <returns>Una lista de objetos de tipo <see cref="MateriaPrimaCalidad"/>> cargado con los datos de las calidades de materia prima encontradas.</returns>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID del stock de materia prima.</param>
        List<MateriaPrimaCalidad> GetListByIdStockMPIncludingDisabled(Guid id);
    }
}
