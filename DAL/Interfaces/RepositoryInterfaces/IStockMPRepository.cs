using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain;

namespace DAL.Interfaces.RepositoryInterfaces
{
    /// <summary>
    /// Define el contrato para los repositorios de los stocks de materia prima, proporcionando operaciones adicionales a las establecidas por el contrato genérico.
    /// </summary>
    public interface IStockMPRepository : IGenericRepository<StockMP>
    {
        ///// <summary>
        ///// Asigna el stock de materia prima a una sucursal existente.
        ///// </summary>
        ///// <param name="idstockmp">Objeto de tipo <see cref="Guid"/>> cargado con el ID del stock de materia prima.</param>
        ///// <param name="idsucursal">Objeto de tipo <see cref="Guid"/>> cargado con el ID de la sucursal.</param>
        //void AsignarSucursal(Guid idstockmp, Guid idsucursal);

        /// <summary>
        /// Deshabilita todos los stocks habilitados de materias primas asociados a una sucursal.
        /// </summary>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID de la sucursal habilitado.</param>
        void DisableByIdSucursal(Guid id);

        /// <summary>
        /// Método que deshabilita todos los stocks de materia prima a partir del ID de la materia prima.
        /// </summary>
        /// <param name="id">El ID de la materia prima la cual queremos deshabilitar sus stocks registrados.</param>
        void DisableByIdMateriaPrima(Guid id);

        /// <summary>
        /// Habilita todos los stocks deshabilitados de materias primas asociados a una sucursal.
        /// </summary>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID de la sucursal.</param>
        void EnableByIdSucursal(Guid id);

        /// <summary>
        /// Habilita todos los stocks deshabilitados asociados a una materia prima.
        /// </summary>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID de la materia prima.</param>
        void EnableByIdMateriaPrima(Guid id);

        /// <summary>
        /// Trae la información de todos los stocks habilitados de materias primas asociados a una sucursal.
        /// </summary>
        /// <returns>Una lista de objetos de tipo <see cref="StockMP"/>> cargado con los datos de los stocks de materias primas encontrados.</returns>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID de la sucursal.</param>
        List<StockMP> GetListByIdSucursal(Guid id);

        /// <summary>
        /// Trae la información de todos los stocks habilitados asociados a una materia prima.
        /// </summary>
        /// <returns>Una lista de objetos de tipo <see cref="StockMP"/>> cargado con los datos de los stocks de materias primas encontrados.</returns>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID de la materia prima.</param>
        List<StockMP> GetListByIdMateriaPrima(Guid id);

        /// <summary>
        /// Trae la información de todos los stocks habilitados asociados a una calidad de materia prima.
        /// </summary>
        /// <returns>Una lista de objetos de tipo <see cref="StockMP"/>> cargado con los datos de los stocks de materias primas encontrados.</returns>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID de la calidad de materia prima.</param>
        List<StockMP> GetListByIdMateriaPrimaCalidad(Guid id);

        /// <summary>
        /// Trae la información de todos los stocks, independientemente de su estado de habilitación, de materias primas asociados a una sucursal.
        /// </summary>
        /// <returns>Una lista de objetos de tipo <see cref="StockMP"/>> cargado con los datos de los stocks de materias primas encontrados.</returns>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID de la sucursal.</param>
        List<StockMP> GetListByIdSucursalIncludingDisabled(Guid id);

        /// <summary>
        /// Trae la información de todos los stocks, independientemente de su estado de habilitación, asociados a una materia prima.
        /// </summary>
        /// <returns>Una lista de objetos de tipo <see cref="StockMP"/>> cargado con los datos de los stocks de materias primas encontrados.</returns>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID de la materia prima.</param>
        List<StockMP> GetListByIdMateriaPrimaIncludingDisabled(Guid id);

        /// <summary>
        /// Trae la información de todos los stocks, independientemente de su estado de habilitación, asociados a una calidad de materia prima.
        /// </summary>
        /// <returns>Una lista de objetos de tipo <see cref="StockMP"/>> cargado con los datos de los stocks de materias primas encontrados.</returns>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID de la calidad de materia prima.</param>
        List<StockMP> GetListByIdMateriaPrimaCalidadIncludingDisabled(Guid id);
    }
}
