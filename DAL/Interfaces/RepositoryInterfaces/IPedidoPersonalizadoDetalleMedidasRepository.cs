using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Tablas_intermedias;

namespace DAL.Interfaces.RepositoryInterfaces
{
    /// <summary>
    /// Define el contrato para los repositorios de las medidas de los pedidos personalizados, proporcionando operaciones adicionales a las establecidas por el contrato genérico.
    /// </summary>
    public interface IPedidoPersonalizadoDetalleMedidasRepository : IAddRepository<PedidoPersonalizadoDetalleMedidas>
    {
        /// <summary>
        /// Deshabilita el detalle de medidas habilitado asociado al detalle del pedido personalizado y a la medida.
        /// </summary>
        /// <param name="idpedidopersonalizadodetalle">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID del detalle del pedido personalizado.</param>
        /// <param name="idmedida">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID de la medida.</param>
        void Disable(Guid idpedidopersonalizadodetalle, Guid idmedida);

        /// <summary>
        /// Deshabilita los detalles de medidas habilitados asociados al detalle del pedido personalizado.
        /// </summary>
        /// <param name="idpedidopersonalizadodetalle">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID del detalle del pedido personalizado.</param>
        void DisableByIdPedidoPersonalizadoDetalle(Guid idpedidopersonalizadodetalle);

        /// <summary>
        /// Deshabilita los detalles de medidas habilitados asociados a la medida.
        /// </summary>
        /// <param name="idmedida">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID de la medida.</param>
        void DisableByIdMedida(Guid idmedida);

        /// <summary>
        /// Habilita el detalle de medidas deshabilitado asociado al detalle del pedido personalizado y a la medida.
        /// </summary>
        /// <param name="idpedidopersonalizadodetalle">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID del detalle del pedido personalizado.</param>
        /// <param name="idmedida">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID de la medida.</param>
        void Enable(Guid idpedidopersonalizadodetalle, Guid idmedida);

        /// <summary>
        /// Habilita los detalles de medidas deshabilitados asociados al detalle del pedido personalizado.
        /// </summary>
        /// <param name="idpedidopersonalizadodetalle">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID del detalle del pedido personalizado.</param>
        void EnableByIdPedidoPersonalizadoDetalle(Guid idpedidopersonalizadodetalle);

        /// <summary>
        /// Habilita los detalles de medidas deshabilitados asociados a la medida.
        /// </summary>
        /// <param name="idmedida">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID de la medida.</param>
        void EnableByIdMedida(Guid idmedida);
    }
}
