using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain;

namespace DAL.Interfaces.RepositoryInterfaces
{
    /// <summary>
    /// Define el contrato para los repositorios de los stocks de productos finales, proporcionando operaciones adicionales a las establecidas por el contrato genérico.
    /// </summary>
    public interface IStockPFRepository : IGenericRepository<StockPF>
    {
        ///// <summary>
        ///// Asigna el stock de producto final a una sucursal existente.
        ///// </summary>
        ///// <param name="idstockmp">Objeto de tipo <see cref="Guid"/>> cargado con el ID del stock de producto final.</param>
        ///// <param name="idsucursal">Objeto de tipo <see cref="Guid"/>> cargado con el ID de la sucursal.</param>
        //void AsignarSucursal(Guid idstockprod, Guid idsucursal);

        /// <summary>
        /// Deshabilita todos los stocks habilitados de productos finales asociados a una sucursal.
        /// </summary>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID de la sucursal habilitado.</param>
        void DisableByIdSucursal(Guid id);

        /// <summary>
        /// Deshabilita todos los stocks habilitados asociados a un producto final.
        /// </summary>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID de la producto final habilitado.</param>
        void DisableByIdProductoFinal(Guid id);

        /// <summary>
        /// Habilita todos los stocks deshabilitados de productos finales asociados a una sucursal.
        /// </summary>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID de la sucursal.</param>
        void EnableListByIdSucursal(Guid id);

        /// <summary>
        /// Habilita todos los stocks deshabilitados asociados a un producto final.
        /// </summary>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID de la producto final.</param>
        void EnableListByIdProductoFinal(Guid id);

        /// <summary>
        /// Trae la información de todos los stocks habilitados de productos finales asociados a una sucursal.
        /// </summary>
        /// <returns>Una lista de objetos de tipo <see cref="StockPF"/>> cargado con los datos de los stocks de productos finales encontrados.</returns>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID de la sucursal.</param>
        List<StockPF> GetListByIdSucursal(Guid id);

        /// <summary>
        /// Trae la información de todos los stocks habilitados asociados a una producto final.
        /// </summary>
        /// <returns>Una lista de objetos de tipo <see cref="StockPF"/>> cargado con los datos de los stocks de productos finales encontrados.</returns>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID de la producto final habilitado.</param>
        List<StockPF> GetListByIdProductoFinal(Guid id);

        /// <summary>
        /// Trae la información de todos los stocks, independientemente de su estado de habilitación, de productos finales asociados a una sucursal.
        /// </summary>
        /// <returns>Una lista de objetos de tipo <see cref="StockPF"/>> cargado con los datos de los stocks de productos finales encontrados.</returns>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID de la sucursal.</param>
        List<StockPF> GetListByIdSucursalIncludingDisabled(Guid id);

        /// <summary>
        /// Trae la información de todos los stocks, independientemente de su estado de habilitación, asociados a un producto final.
        /// </summary>
        /// <returns>Una lista de objetos de tipo <see cref="StockPF"/>> cargado con los datos de los stocks de productos finales encontrados.</returns>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID de la producto final.</param>
        List<StockPF> GetListByIdProductoFinalIncludingDisabled(Guid id);

    }
}
