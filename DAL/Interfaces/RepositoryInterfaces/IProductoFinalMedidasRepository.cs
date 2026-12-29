using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Tablas_intermedias;

namespace DAL.Interfaces.RepositoryInterfaces
{
    /// <summary>
    /// Define el contrato para los repositorios de medidas de los productos finales, proporcionando operaciones adicionales a las establecidas por el contrato genérico.
    /// </summary>
    public interface IProductoFinalMedidasRepository : IAddRepository<ProductoFinalMedidas>
    {
        /// <summary>
        /// Deshabilita el detalle de medidas habilitado asociado al producto final y a la medida.
        /// </summary>
        /// <param name="idproductofinal">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID del producto final.</param>
        /// <param name="idmedida">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID de la medida.</param>
        void Disable(Guid idproductofinal, Guid idmedida);

        /// <summary>
        /// Deshabilita los detalles de medidas habilitados asociados al producto final.
        /// </summary>
        /// <param name="idproductofinal">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID del producto final.</param>
        void DisableByIdProductoFinal(Guid idproductofinal);

        /// <summary>
        /// Deshabilita los detalles de medidas habilitados asociados a la medida.
        /// </summary>
        /// <param name="idmedida">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID de la medida.</param>
        void DisableByIdMedida(Guid idmedida);

        /// <summary>
        /// Habilita el detalle de medidas deshabilitado asociado al producto final y a la medida.
        /// </summary>
        /// <param name="idproductofinal">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID del producto final.</param>
        /// <param name="idmedida">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID de la medida.</param>
        void Enable(Guid idproductofinal, Guid idmedida);

        /// <summary>
        /// Habilita los detalles de medidas deshabilitados asociados al producto final.
        /// </summary>
        /// <param name="idproductofinal">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID del producto final.</param>
        void EnableByIdProductoFinal(Guid idproductofinal);

        /// <summary>
        /// Habilita los detalles de medidas deshabilitados asociados a la medida.
        /// </summary>
        /// <param name="idmedida">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID de la medida.</param>
        void EnableByIdMedida(Guid idmedida);
    }
}
