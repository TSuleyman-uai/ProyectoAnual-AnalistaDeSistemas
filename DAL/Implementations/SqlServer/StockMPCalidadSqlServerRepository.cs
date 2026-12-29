using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain;
using DAL.Interfaces;
using System.Data.SqlClient;
using DAL.Tools;
using DAL.Implementations.SqlServer.Adapters;
using DAL.Interfaces.RepositoryInterfaces;
using Domain.Tablas_intermedias;
using Domain.Enums;

namespace DAL.Implementations.SqlServer
{
    internal sealed class StockMPCalidadSqlServerRepository : IStockMPCalidadRepository
    {
        #region Singleton
        /// <summary>
        /// Instancia única del repositorio.
        /// </summary>
        /// <remarks>
        /// Implementa el patrón de diseño Singleton para garantizar que exista una única instancia de <see cref="StockMPCalidadSqlServerRepository"/> durante todo el ciclo de vida de la aplicación.
        /// </remarks>
        private readonly static StockMPCalidadSqlServerRepository _instance = new StockMPCalidadSqlServerRepository();

        /// <summary>
        /// Obtiene la instancia única del repositorio de las calidades de las materias primas en stock.
        /// </summary>
        public static StockMPCalidadSqlServerRepository Current
        {
            get
            {
                return _instance;
            }
        }

        /// <summary>
        /// Constructor privado para evitar la creación de instancias externas.
        /// </summary>
        private StockMPCalidadSqlServerRepository()
        {
            //Implent here the initialization of your singleton
        }
        #endregion

        #region Statements
        // Nombres de los stored procedures utilizados por este repositorio.
        // Cada propiedad retorna el nombre exacto del stored procedure en la base de datos SQL correspondiente a cada operación.

        private string InsertStatement
        {
            get => "StockMPCalidadInsert";
        }

        private string DisableStatement
        {
            get => "StockMPCalidadDisable";
        }

        private string DisableByIdStockMPStatement
        {
            get => "StockMPCalidadDisableByIdStockMP";
        }

        private string DisableByIdMateriaPrimaCalidadStatement
        {
            get => "StockMPCalidadDisableByIdMateriaPrimaCalidad";
        }

        private string EnableStatement
        {
            get => "StockMPCalidadEnable";
        }

        private string EnableByIdStockMPStatement
        {
            get => "StockMPCalidadEnableByIdStockMP";
        }

        private string EnableByIdMateriaPrimaCalidadStatement
        {
            get => "StockMPCalidadEnableByIdMateriaPrimaCalidad";
        }

        #endregion

        /// <summary>
        /// Inserta una nueva calidad que describe a una materia prima en stock.
        /// </summary>
        /// <param name="obj">Objeto de tipo <see cref="StockMPCalidad"/>> cargado con los datos de la nueva calidad que describe a una materia prima en stock.</param>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public void Add(StockMPCalidad obj)
        {
            try
            {
                SqlParameter[] parametros = new SqlParameter[3];
                parametros[0] = new SqlParameter("@IdStockMPCalidad", obj.IdStockMPCalidad);
                parametros[1] = new SqlParameter("@IdStockMP", obj.StockMP.IdStockMP);
                parametros[2] = new SqlParameter("@IdMateriaPrimaCalidad", obj.Calidad.IdMateriaPrimaCalidad);

                SqlHelper.ExecuteNonQuery(InsertStatement, System.Data.CommandType.StoredProcedure, parametros);
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        /// <summary>
        /// Deshabilita una calidad habilitada utilizada en una materia prima en stock.
        /// </summary>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID de la calidad habilitada que describe a una materia prima en stock.</param>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public void Disable(Guid idstockmp, Guid idmateriaprimacalidad)
        {
            try
            {
                SqlParameter[] parametros = new SqlParameter[2];
                parametros[0] = new SqlParameter("@IdStockMP", idstockmp);
                parametros[1] = new SqlParameter("@IdMateriaPrimaCalidad", idmateriaprimacalidad);

                SqlHelper.ExecuteNonQuery(DisableStatement, System.Data.CommandType.StoredProcedure, parametros);
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        /// <summary>
        /// Deshabilita todas las calidades habilitadas asociados a una materia prima en stock.
        /// </summary>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID del stock de materia prima.</param>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public void DisableByIdStockMP(Guid idstockmp)
        {
            try
            {
                SqlParameter[] parametros = new SqlParameter[1];
                parametros[0] = new SqlParameter("@IdStockMP", idstockmp);

                SqlHelper.ExecuteNonQuery(DisableByIdStockMPStatement, System.Data.CommandType.StoredProcedure, parametros);
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        /// <summary>
        /// Deshabilita todas las calidades habilitadas utilizadas en stocks de materia prima asociados a calidad.
        /// </summary>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID de la calidad.</param>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public void DisableByIdMateriaPrimaCalidad(Guid idmateriaprimacalidad)
        {
            try
            {
                SqlParameter[] parametros = new SqlParameter[1];
                parametros[0] = new SqlParameter("@IdMateriaPrimaCalidad", idmateriaprimacalidad);

                SqlHelper.ExecuteNonQuery(DisableByIdMateriaPrimaCalidadStatement, System.Data.CommandType.StoredProcedure, parametros);
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        /// <summary>
        /// Habilita una calidad deshabilitada utilizada en una materia prima en stock.
        /// </summary>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID del detalle de medidas de un pedido personalizado deshabilitado.</param>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public void Enable(Guid idstockmp, Guid idmateriaprimacalidad)
        {
            try
            {
                SqlParameter[] parametros = new SqlParameter[2];
                parametros[0] = new SqlParameter("@IdStockMP", idstockmp);
                parametros[1] = new SqlParameter("@IdMateriaPrimaCalidad", idmateriaprimacalidad);

                SqlHelper.ExecuteNonQuery(EnableStatement, System.Data.CommandType.StoredProcedure, parametros);
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        /// <summary>
        /// Habilita todas las calidades deshabilitadas asociados a una materia prima en stock.
        /// </summary>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID del pedido personalizado.</param>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public void EnableByIdStockMP(Guid idstockmp)
        {
            try
            {
                SqlParameter[] parametros = new SqlParameter[1];
                parametros[0] = new SqlParameter("@IdStockMP", idstockmp);

                SqlHelper.ExecuteNonQuery(EnableByIdStockMPStatement, System.Data.CommandType.StoredProcedure, parametros);
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        /// <summary>
        /// Habilita todas las calidades deshabilitadas utilizadas en stocks de materia prima asociados a calidad.
        /// </summary>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID de la medida.</param>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public void EnableByIdMateriaPrimaCalidad(Guid idmateriaprimacalidad)
        {
            try
            {
                SqlParameter[] parametros = new SqlParameter[1];
                parametros[0] = new SqlParameter("@IdMateriaPrimaCalidad", idmateriaprimacalidad);

                SqlHelper.ExecuteNonQuery(EnableByIdMateriaPrimaCalidadStatement, System.Data.CommandType.StoredProcedure, parametros);
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }
    }
}
