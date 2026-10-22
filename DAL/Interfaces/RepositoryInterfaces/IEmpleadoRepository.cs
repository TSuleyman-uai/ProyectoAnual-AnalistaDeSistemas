using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain;

namespace DAL.Interfaces.RepositoryInterfaces
{
    /// <summary>
    /// Define el contrato para los repositorios de empleados, proporcionando operaciones adicionales a las establecidas por el contrato genérico.
    /// </summary>
    public interface IEmpleadoRepository : IGenericRepository<Empleado>
    {
        ///// <summary>
        ///// Asigna un empleado a una sucursal en la base de datos.
        ///// </summary>
        ///// <param name="idempleado">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID del empleado.</param>
        ///// <param name="idsucursal">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID de la sucursal.</param>
        //void AsignarSucursal(Guid idempleado, Guid idsucursal);

        /// <summary>
        /// Trae todos los empleados habilitados que estén asignados a una sucursal en específico.
        /// </summary>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID de <see cref="Sucursal"/>.</param>
        /// <returns>Una lista de objetos de tipo <see cref="Empleado"/>> cargado con los datos de los empleados habilitados encontrados.</returns>
        List<Empleado> GetListByIdSucursal(Guid id);

        /// <summary>
        /// Trae la información completa de los empleados habilitados asociados al ID de una localidad.
        /// </summary>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID de <see cref="Localidad"/>.</param>
        /// <returns>Una lista de objetos de tipo <see cref="Empleado"/>> cargado con los datos de los empleados habilitados encontrados.</returns>
        List<Empleado> GetListByIdLocalidad(Guid id);

        /// <summary>
        /// Trae la información completa del empleado habilitado asociado al ID de una persona.
        /// </summary>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID de <see cref="Persona"/>.</param>
        /// <returns>Un objeto de tipo <see cref="Empleado"/>> cargado con sus respectivos datos.</returns>
        Empleado GetByIdPersona(Guid id);

        /// <summary>
        /// Trae todos los empleados, independientemente de su estado de habilitación, que estén asignados a una sucursal en específico.
        /// </summary>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID de <see cref="Sucursal"/>.</param>
        /// <returns>Una lista de objetos de tipo <see cref="Empleado"/>> cargado con los datos de los empleados encontrados.</returns>
        List<Empleado> GetListByIdSucursalIncludingDisabled(Guid id);

        /// <summary>
        /// Trae la información completa del empleado, independientemente de su estado de habilitación, asociado al ID de una persona.
        /// </summary>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID de <see cref="Persona"/>.</param>
        /// <returns>Un objeto de tipo <see cref="Empleado"/>> cargado con sus respectivos datos.</returns>
        Empleado GetByIdPersonaIncludingDisabled(Guid id);

        /// <summary>
        /// Trae la información completa de los empleados, independientemente de su estado de habilitación, asociados al ID de una localidad.
        /// </summary>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID de <see cref="Localidad"/>.</param>
        /// <returns>Una lista de objetos de tipo <see cref="Empleado"/>> cargado con los datos de los empleados encontrados.</returns>
        List<Empleado> GetListByIdLocalidadIncludingDisabled(Guid id);
    }
}
