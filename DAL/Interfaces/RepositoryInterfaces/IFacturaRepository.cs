using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain;

namespace DAL.Interfaces.RepositoryInterfaces
{
    /// <summary>
    /// Define el contrato para los repositorios de facturas, proporcionando operaciones adicionales a las establecidas por el contrato genérico.
    /// </summary>
    public interface IFacturaRepository : IGenericRepository<Factura>
    {
        /// <summary>
        /// Deshabilita todas las facturas habilitadas hechas por un cliente específico.
        /// </summary>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID del cliente.</param>
        void DisableByIdCliente(Guid id);

        /// <summary>
        /// Habilita todas las facturas deshabilitadas hechas por un cliente específico.
        /// </summary>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID del cliente.</param>
        void EnableByIdCliente(Guid id);

        /// <summary>
        /// Trae la información de todas las facturas habilitados hechas por un cliente específico.
        /// </summary>
        /// <returns>Una lista de objetos de tipo <see cref="Factura"/>> cargado con los datos de las facturas encontradas.</returns>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID del cliente habilitado.</param>
        List<Factura> GetListByIdCliente(Guid id);

        /// <summary>
        /// ????
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        string GetDescripcion(Guid id);

        /// <summary>
        /// Trae la información de todas las facturas habilitadas o deshabilitadas hechas por un cliente específico.
        /// </summary>
        /// <returns>Una lista de objetos de tipo <see cref="Factura"/>> cargado con los datos de las facturas encontradas.</returns>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID del cliente.</param>
        List<Factura> GetListByIdClienteIncludingDisabled(Guid id);

        /// <summary>
        /// ????
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        string GetDescripcionIncludingDisabled(Guid id);
    }
}
