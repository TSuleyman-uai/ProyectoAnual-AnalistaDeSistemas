using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAL.Implementations.SqlServer.Enums;
using DAL.Interfaces;
using Domain;
using Domain.Enums;
using static DAL.Implementations.SqlServer.Adapters.ProductoFinalAdapter;
using static Domain.MateriaPrima;

namespace DAL.Implementations.SqlServer.Adapters
{
    /// <summary>
    /// Implementación del patrón Adapter encargada de construir objetos de tipo <see cref="MateriaPrima"/> a partir de la información obtenida de la base de datos.
    /// </summary>
    internal sealed class MateriaPrimaAdapter : IGenericAdapter<MateriaPrima>
    {
        #region Singleton
        /// <summary>
        /// Instancia única del adaptador.
        /// </summary>
        /// <remarks>
        /// Implementa el patrón de diseño Singleton para garantizar que exista una única instancia de <see cref="MateriaPrimaAdapter"/> durante todo el ciclo de vida de la aplicación.
        /// </remarks>
        private readonly static MateriaPrimaAdapter _instance = new MateriaPrimaAdapter();

        /// <summary>
        /// Obtiene la instancia única del adaptador de materias primas.
        /// </summary>
        public static MateriaPrimaAdapter Current
        {
            get
            {
                return _instance;
            }
        }

        /// <summary>
        /// Constructor privado para evitar la creación de instancias externas.
        /// </summary>
        private MateriaPrimaAdapter()
        {
            //Implent here the initialization of your singleton
        }
        #endregion

        /// <summary>
        /// Adapta la información obtenida de la base de datos a un objeto de tipo <see cref="MateriaPrima"/>.
        /// </summary>
        /// <param name="obj">Datos recuperados de la consulta SQL.</param>
        /// <returns> Un objeto de tipo <see cref="MateriaPrima"/>.</returns>
        public MateriaPrima Adapt(object[] obj)
        {
            try
            {
                MateriaPrimaSubtipo mpsubtipo = MateriaPrimaSubtipoSqlServerRepository.Current.GetById(Guid.Parse(obj[(int)MATERIAPRIMACOLUMNA.idmateriaprimasubtipo].ToString()));

                return new MateriaPrima()
                {
                    IdMateriaPrima = Guid.Parse(obj[(int)MATERIAPRIMACOLUMNA.idmateriaprima].ToString()),
                    Codigo = obj[(int)MATERIAPRIMACOLUMNA.codigo].ToString(),
                    Subtipo = mpsubtipo,
                    Colores = ColorSqlServerRepository.Current.GetListByIdMateriaprima(Guid.Parse(obj[(int)MATERIAPRIMACOLUMNA.idmateriaprima].ToString())),
                    UnidadMedida = (Unidades)Enum.Parse(typeof(Unidades), obj[(int)MATERIAPRIMACOLUMNA.unidadmedida].ToString()),
                    ProveedorComprado = ProveedorSqlServerRepository.Current.GetById(Guid.Parse(obj[(int)MATERIAPRIMACOLUMNA.idproveedor].ToString())),
                    PrecioHistorico = Decimal.Parse(obj[(int)MATERIAPRIMACOLUMNA.preciohistorico].ToString(), new NumberFormatInfo() { NumberDecimalDigits = 2, NumberDecimalSeparator = "." }),
                    PrecioActual = Decimal.Parse(obj[(int)MATERIAPRIMACOLUMNA.precioactual].ToString(), new NumberFormatInfo() {NumberDecimalDigits = 2, NumberDecimalSeparator = "." }),
                    StockRecomendado = Int32.Parse(obj[(int)MATERIAPRIMACOLUMNA.stockrecomendado].ToString()),
                    Extra = Convert.ToString(obj[(int)MATERIAPRIMACOLUMNA.extra])

                };

                //MateriaPrima mp = new MateriaPrima();

                //mp.IdMateriaPrima = Guid.Parse(obj[(int)MATERIAPRIMACOLUMNA.idmateriaprima].ToString());
                //mp.Subtipo = MateriaPrimaSubtipoSqlServerRepository.Current.GetById(Guid.Parse(obj[(int)MATERIAPRIMACOLUMNA.idmateriaprimasubtipo].ToString()));
                //mp.Color = obj[(int)MATERIAPRIMACOLUMNA.color].ToString().Split('º').ToList(); // ¿Estará bien esto?
                //mp.UnidadMedida = (Unidades)Enum.Parse(typeof(Unidades), obj[(int)MATERIAPRIMACOLUMNA.unidadmedida].ToString());
                //mp.ProveedorComprado = ProveedorSqlServerRepository.Current.GetById(Guid.Parse(obj[(int)MATERIAPRIMACOLUMNA.idproveedor].ToString()));
                //mp.PrecioHistorico = Decimal.Parse(obj[(int)MATERIAPRIMACOLUMNA.preciohistorico].ToString());
                //mp.PrecioActual = Decimal.Parse(obj[(int)MATERIAPRIMACOLUMNA.precioactual].ToString());
                //mp.StockRecomendado = Int32.Parse(obj[(int)MATERIAPRIMACOLUMNA.stockrecomendado].ToString());
                //mp.Extra = Convert.ToString(obj[(int)MATERIAPRIMACOLUMNA.extra]);


                //return mp;
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        /// <summary>
        /// Representa la posición de cada dato de la materia prima dentro del vector de datos obtenido de la base de datos.
        /// </summary>
        /// <remarks>El orden de los elementos debe coincidir con el orden de las columnas devueltas por el stored procedure correspondiente.</remarks>
        public enum MATERIAPRIMACOLUMNA
        {
            idmateriaprima,
            codigo,
            idmateriaprimasubtipo,
            unidadmedida,
            idproveedor,
            preciohistorico,
            precioactual,
            stockrecomendado,
            extra
        }

    }


}
