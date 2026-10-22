using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain;

namespace DAL.Interfaces.RepositoryInterfaces
{
    /// <summary>
    /// Define el contrato para los repositorios de materiales usados, proporcionando operaciones adicionales a las establecidas por el contrato genérico.
    /// </summary>
    public interface IMaterialUsadoRepository : IGenericRepository<MaterialUsado>
    {
        ///// <summary>
        ///// Asigna el material usado a un producto final existente.
        ///// </summary>
        ///// <param name="idmaterialusado">Objeto de tipo <see cref="Guid"/>> cargado con el ID del material usado.</param>
        ///// <param name="idproductofinal">Objeto de tipo <see cref="Guid"/>> cargado con el ID del producto final.</param>
        //void AsignarProductoFinal(Guid idmaterialusado, Guid idproductofinal);

        /// <summary>
        /// Deshabilita todos los materiales usados habilitados partícipes en la receta de un producto final específico.
        /// </summary>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID del producto final.</param>
        void DisableByIdProductoFinal(Guid id);

        /// <summary>
        /// Habilita todos los materiales usados deshabilitados partícipes en la receta de un producto final específico.
        /// </summary>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID del producto final.</param>
        void EnableByIdProductoFinal(Guid id);

        /// <summary>
        /// Trae la información de todos los materiales usados habilitados en los que participa una materia prima específica.
        /// </summary>
        /// <returns>Una lista de objetos de tipo <see cref="MaterialUsado"/>> cargado con los materiales usados encontrados.</returns>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID de la materia prima habilitado.</param>
        List<MaterialUsado> GetListByIdMateriaPrima(Guid id);

        /// <summary>
        /// Trae la información de todos los materiales usados habilitados partícipes en la receta de un producto final específico.
        /// </summary>
        /// <returns>Una lista de objetos de tipo <see cref="MaterialUsado"/>> cargado con los materiales usados encontrados.</returns>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID del producto final habilitado.</param>
        List<MaterialUsado> GetListByIdProductoFinal(Guid id);

        /// <summary>
        /// Trae la información de todos los materiales usados, independientemente de su estado de habilitación, en los que participa una materia prima específica.
        /// </summary>
        /// <returns>Una lista de objetos de tipo <see cref="MaterialUsado"/>> cargado con los materiales usados encontrados.</returns>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID de la materia prima.</param>
        List<MaterialUsado> GetListByIdMateriaPrimaIncludingDisabled(Guid id);

        /// <summary>
        /// Trae la información de todos los materiales usados, independientemente de su estado de habilitación, partícipes en la receta de un producto final específico.
        /// </summary>
        /// <returns>Una lista de objetos de tipo <see cref="MaterialUsado"/>> cargado con los materiales usados encontrados.</returns>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID del producto final.</param>
        List<MaterialUsado> GetListByIdProductoFinalIncludingDisabled(Guid id);
    }
}
