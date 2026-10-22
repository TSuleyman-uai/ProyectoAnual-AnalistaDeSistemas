using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain;

namespace DAL.Interfaces.RepositoryInterfaces
{
    /// <summary>
    /// Define el contrato para los repositorios de presupuestos, proporcionando operaciones adicionales a las establecidas por el contrato genérico.
    /// </summary>
    public interface IPresupuestoRepository : IGenericRepository<Presupuesto>
    {
        /// <summary>
        /// Deshabilita todos los presupuestos habilitados asociados a un empleado.
        /// </summary>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID del empleado habilitado.</param>
        void DisableByIdEmpleado(Guid id);

        /// <summary>
        /// Habilita todos los presupuestos deshabilitados asociados a un empleado.
        /// </summary>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID del empleado habilitado.</param>
        void EnableByIdEmpleado(Guid id);

        /// <summary>
        /// Trae la información de todos los presupuestos habilitados asociados a un empleado.
        /// </summary>
        /// <returns>Una lista de objetos de tipo <see cref="Presupuesto"/>> cargado con los datos de los presupuestos encontradas..</returns>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID del empleado.</param>
        List<Presupuesto> GetListByIdEmpleado(Guid id);

        /// <summary>
        /// Trae la información de todos los presupuestos, independientemente de su estado de habilitación, asociados a un empleado.
        /// </summary>
        /// <returns>Una lista de objetos de tipo <see cref="Presupuesto"/>> cargado con los datos de los presupuestos encontradas.</returns>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID del empleado.</param>
        List<Presupuesto> GetListByIdEmpleadoIncludingDisabled(Guid id);
    }
}
