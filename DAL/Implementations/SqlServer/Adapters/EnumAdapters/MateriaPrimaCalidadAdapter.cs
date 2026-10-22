using DAL.Interfaces;
using Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Implementations.SqlServer.Adapters.EnumAdapters
{
    /// <summary>
    /// Implementación del patrón Adapter encargada de construir objetos de tipo <see cref="MateriaPrimaCalidad"/> a partir de la información obtenida de la base de datos.
    /// </summary>
    public sealed class MateriaPrimaCalidadAdapter : IGenericAdapter<MateriaPrimaCalidad>
    {
        #region Singleton
        /// <summary>
        /// Instancia única del adaptador.
        /// </summary>
        /// <remarks>
        /// Implementa el patrón de diseño Singleton para garantizar que exista una única instancia de <see cref="MateriaPrimaCalidadAdapter"/> durante todo el ciclo de vida de la aplicación.
        /// </remarks>
        private readonly static MateriaPrimaCalidadAdapter _instance = new MateriaPrimaCalidadAdapter();

        /// <summary>
        /// Obtiene la instancia única del adaptador de las calidades de materia prima.
        /// </summary>
        public static MateriaPrimaCalidadAdapter Current
        {
            get
            {
                return _instance;
            }
        }

        /// <summary>
        /// Constructor privado para evitar la creación de instancias externas.
        /// </summary>
        private MateriaPrimaCalidadAdapter()
        {
            //Implent here the initialization of your singleton
        }
        #endregion

        /// <summary>
        /// Adapta la información obtenida de la base de datos a un objeto de tipo <see cref="MateriaPrimaCalidad"/>.
        /// </summary>
        /// <param name="obj">Datos recuperados de la consulta SQL.</param>
        /// <returns> Un objeto de tipo <see cref="MateriaPrimaCalidad"/>.</returns>
        public MateriaPrimaCalidad Adapt(object[] obj)
        {
            try
            {
                return new MateriaPrimaCalidad()
                {
                    IdMateriaPrimaCalidad = Guid.Parse(obj[(int)MATERIAPRIMACALIDADCOLUMNA.idmateriaprimacalidad].ToString()),
                    Descripcion = obj[(int)MATERIAPRIMACALIDADCOLUMNA.descripcion].ToString()
                };
            }
            catch (Exception ex)
            {

                throw;
            }

        }

        /// <summary>
        /// Representa la posición de cada dato de la calidad de materia prima dentro del vector de datos obtenido de la base de datos.
        /// </summary>
        /// <remarks>El orden de los elementos debe coincidir con el orden de las columnas devueltas por el stored procedure correspondiente.</remarks>
        public enum MATERIAPRIMACALIDADCOLUMNA
        {
            idmateriaprimacalidad,
            descripcion
        }
    }

}
