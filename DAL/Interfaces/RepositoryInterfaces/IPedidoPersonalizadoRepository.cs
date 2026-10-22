using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain;   

namespace DAL.Interfaces.RepositoryInterfaces
{
    /// <summary>
    /// Define el contrato para los repositorios de pedidos personalizados, proporcionando operaciones adicionales a las establecidas por el contrato genérico.
    /// </summary>
    public interface IPedidoPersonalizadoRepository : IGenericRepository<PedidoPersonalizado>
    {
        /// <summary>
        /// Deshabilita todos los pedidos personalizados habilitados asociados a un cliente.
        /// </summary>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID del cliente habilitado.</param>
        void DisableByIdCliente(Guid id);

        /// <summary>
        /// Habilita todos los pedidos personalizados deshabilitados asociados a un cliente.
        /// </summary>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID del cliente deshabilitado.</param>
        void EnableByIdCliente(Guid id);

        /// <summary>
        /// Trae la información de todos los pedidos personalizados habilitados asociados a un cliente.
        /// </summary>
        /// <returns>Una lista de objetos de tipo <see cref="PedidoPersonalizado"/>> cargado con los datos de los pedidos personalizados encontradas.</returns>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID del cliente.</param>
        List<PedidoPersonalizado> GetListByIdCliente(Guid id);

        /// <summary>
        /// Trae la información de todos los pedidos personalizados, independientemente de su estado de habilitación, asociados a un cliente.
        /// </summary>
        /// <returns>Una lista de objetos de tipo <see cref="PedidoPersonalizado"/>> cargado con los datos de los pedidos personalizados encontradas.</returns>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID del cliente.</param>
        List<PedidoPersonalizado> GetListByIdClienteIncludingDisabled(Guid id);
    }
}
