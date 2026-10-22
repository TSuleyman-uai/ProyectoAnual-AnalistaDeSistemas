using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain;

namespace DAL.Interfaces.RepositoryInterfaces
{
    /// <summary>
    /// Define el contrato para los repositorios de detalles de presupuestos, proporcionando operaciones adicionales a las establecidas por el contrato genérico.
    /// </summary>
    public interface IPresupuestoDetalleRepository : IGenericRepository<PresupuestoDetalle>
    {
        ///// <summary>
        ///// Asigna el detalle de presupuesto a un presupeusto existente.
        ///// </summary>
        ///// <param name="idpresupuestodetalle">Objeto de tipo <see cref="Guid"/>> cargado con el ID del detalle del presupuesto.</param>
        ///// <param name="idpresupuesto">Objeto de tipo <see cref="Guid"/>> cargado con el ID del presupuesto.</param>
        //void AsignarPresupuesto(Guid presupuestodetalle, Guid presupuesto);

        /// <summary>
        /// Deshabilita todos los detalles habilitados asociados a un presupuesto.
        /// </summary>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID del presupuesto habilitado.</param>
        void DisableByIdPresupuesto(Guid id);

        /// <summary>
        /// Habilita todos los detalles deshabilitados asociados a un presupuesto.
        /// </summary>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID del presupuesto.</param>
        void EnableByIdPresupuesto(Guid id);

        /// <summary>
        /// Trae la información de todos los detalles habilitados asociados a un presupuesto.
        /// </summary>
        /// <returns>Una lista de objetos de tipo <see cref="PresupuestoDetalle"/>> cargado con los datos de los detalles de presupuesto encontrados.</returns>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID del presupuesto.</param>
        List<PresupuestoDetalle> GetListByIdPresupuesto(Guid id);

        /// <summary>
        /// Trae la información de todos los detalles de presupuestos asociados a una mercadería.
        /// </summary>
        /// <returns>Una lista de objetos de tipo <see cref="PresupuestoDetalle"/>> cargado con los datos de los detalles de presupuestos encontrados.</returns>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID de la mercadería del proveedor.</param>
        List<PresupuestoDetalle> GetListByIdProveedorMercaderia(Guid id);

        /// <summary>
        /// Trae la información de todos los detalles, independientemente de su estado de habilitación, asociados a un presupuesto.
        /// </summary>
        /// <returns>Una lista de objetos de tipo <see cref="PresupuestoDetalle"/>> cargado con los datos de los detalles de presupuesto encontrados.</returns>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID del presupuesto.</param>
        List<PresupuestoDetalle> GetListByIdPresupuestoIncludingDisabled(Guid id);

        /// <summary>
        /// Trae la información de todos los detalles de presupuestos, independientemente de su estado de habilitación, asociados a una mercadería.
        /// </summary>
        /// <returns>Una lista de objetos de tipo <see cref="PresupuestoDetalle"/>> cargado con los datos de los detalles de presupuestos encontrados.</returns>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID de la mercadería del proveedor.</param>
        List<PresupuestoDetalle> GetListByIdProveedorMercaderiaIncludingDisabled(Guid id);
    }
}
