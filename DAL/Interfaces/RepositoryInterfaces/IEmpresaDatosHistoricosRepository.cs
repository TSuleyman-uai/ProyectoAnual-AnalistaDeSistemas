using Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Interfaces.RepositoryInterfaces
{
    /// <summary>
    /// Define el contrato para los repositorios de los datos históricos de la empresa, proporcionando operaciones adicionales a las establecidas por el contrato genérico.
    /// </summary>
    public interface IEmpresaDatosHistoricosRepository : IGenericRepository<EmpresaDatosHistoricos>
    {
        /// <summary>
        /// Trae los datos vigentes de la empresa.
        /// </summary>
        /// <returns>Un objeto de tipo <see cref="EmpresaDatosHistoricos"/>> cargado con los datos vigentes de la empresa.</returns>
        /// <param name="fechactual">Un objeto de tipo <see cref="DateTime"/> el cual corresponde a la fecha actual.</param>
        EmpresaDatosHistoricos GetActual(DateTime fechactual);
    }
}
