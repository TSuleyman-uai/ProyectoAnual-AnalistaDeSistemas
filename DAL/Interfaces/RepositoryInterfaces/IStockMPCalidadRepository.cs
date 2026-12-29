using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Tablas_intermedias;

namespace DAL.Interfaces.RepositoryInterfaces
{
    /// <summary>
    /// Define el contrato para los repositorios de calidades de las materias primas en stock, proporcionando operaciones adicionales a las establecidas por el contrato genérico.
    /// </summary>
    public interface IStockMPCalidadRepository : IAddRepository<StockMPCalidad>
    {
        /// <summary>
        /// Deshabilita la calidad del stock de materia prima habilitada asociada al tipo de calidad y al stock.
        /// </summary>
        /// <param name="idstockmp">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID del stock de materia prima.</param>
        /// <param name="idmateriaprimacalidad">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID de la calidad.</param>
        void Disable(Guid idstockmp, Guid idmateriaprimacalidad);

        /// <summary>
        /// Deshabilita las calidades del stock de materia prima habilitadas asociadas al stock.
        /// </summary>
        /// <param name="idstockmp">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID del stock de materia prima.</param>
        void DisableByIdStockMP(Guid idstockmp);

        /// <summary>
        /// Deshabilita las calidades del stock de materia prima habilitadas asociadas a la calidad.
        /// </summary>
        /// <param name="idmateriaprimacalidad">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID de la calidad.</param>
        void DisableByIdMateriaPrimaCalidad(Guid idmateriaprimacalidad);

        /// <summary>
        /// Habilita la calidad del stock de materia prima deshabilitada asociado a tipo de calidad y al stock.
        /// </summary>
        /// <param name="idstockmp">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID del stock de materia prima.</param>
        /// <param name="idmateriaprimacalidad">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID de la calidad.</param>
        void Enable(Guid idstockmp, Guid idmateriaprimacalidad);

        /// <summary>
        /// Habilita las calidades del stock de materia prima deshabilitadas asociadas al stock.
        /// </summary>
        /// <param name="idstockmp">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID del stock de materia prima.</param>
        void EnableByIdStockMP(Guid idstockmp);

        /// <summary>
        /// Habilita las calidades del stock de materia prima deshabilitadas asociadas a la calidad.
        /// </summary>
        /// <param name="idmateriaprimacalidad">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID de la calidad.</param>
        void EnableByIdMateriaPrimaCalidad(Guid idmateriaprimacalidad);
    }
}
