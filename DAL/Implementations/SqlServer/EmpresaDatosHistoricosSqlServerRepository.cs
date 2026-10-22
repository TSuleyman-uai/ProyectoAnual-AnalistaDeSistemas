using DAL.Implementations.SqlServer.Adapters;
using DAL.Interfaces;
using DAL.Interfaces.RepositoryInterfaces;
using DAL.Tools;
using Domain;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Implementations.SqlServer
{
    /// <summary>
    /// Esta clase provee los métodos necesarios para gestionar el histórico de los datos de la empresa en SQL Server mediante stored procedures.
    /// </summary>
    internal sealed class EmpresaDatosHistoricosSqlServerRepository : IEmpresaDatosHistoricosRepository
    {
        #region Singleton
        /// <summary>
        /// Instancia única del repositorio.
        /// </summary>
        /// <remarks>
        /// Implementa el patrón de diseño Singleton para garantizar que exista una única instancia de <see cref="EmpresaDatosHistoricosSqlServerRepository"/> durante todo el ciclo de vida de la aplicación.
        /// </remarks>
        private readonly static EmpresaDatosHistoricosSqlServerRepository _instance = new EmpresaDatosHistoricosSqlServerRepository();

        /// <summary>
        /// Obtiene la instancia única del repositorio del histórico de los datos de la empresa.
        /// </summary>
        public static EmpresaDatosHistoricosSqlServerRepository Current
        {
            get
            {
                return _instance;
            }
        }

        /// <summary>
        /// Constructor privado para evitar la creación de instancias externas.
        /// </summary>
        private EmpresaDatosHistoricosSqlServerRepository()
        {
            //Implent here the initialization of your singleton
        }
        #endregion


        #region Statements
        // Nombres de los stored procedures utilizados por este repositorio.
        // Cada propiedad retorna el nombre exacto del stored procedure en la base de datos SQL correspondiente a cada operación.

        private string InsertStatement
        {
            get => "EmpresaDatosHistoricosInsert";
        }

        private string UpdateStatement
        {
            get => "EmpresaDatosHistoricosUpdate";
        }

        private string DisableStatement
        {
            get => "EmpresaDatosHistoricosDisable";
        }

        private string EnableStatement
        {
            get => "EmpresaDatosHistoricosEnable";
        }

        private string SelectOneStatement
        {
            get => "EmpresaDatosHistoricosSelect";
        }

        private string SelectAllStatement
        {
            get => "EmpresaDatosHistoricosSelectAll";
        }

        private string SelectActualStatement
        {
            get => "EmpresaDatosHistoricosSelectActual";
        }
        #endregion

        /// <summary>
        /// Inserta un nuevo dato histórico de la empresa.
        /// </summary>
        /// <param name="obj">Objeto de tipo <see cref="EmpresaDatosHistoricos"/>> cargado con los nuevos datos de la empresa.</param>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public void Add(EmpresaDatosHistoricos obj)
        {
            try
            {
                SqlParameter[] parametros = new SqlParameter[7];
                parametros[0] = new SqlParameter("@IdEmpresaDatosHistoricos", obj.IdEmpresaDatosHistoricos);
                parametros[1] = new SqlParameter("@FechaInicioActividad", obj.FechaInicioActividad);
                parametros[2] = new SqlParameter("@CUIT", obj.CUIT);
                parametros[3] = new SqlParameter("@RazonSocial", obj.RazonSocial);
                parametros[4] = new SqlParameter("@Domicilio", obj.Domicilio);
                parametros[5] = new SqlParameter("@CondicionIVA", obj.CondicionIVA);
                parametros[6] = new SqlParameter("@FechaVigenciaDesde", obj.FechaVigenciaDesde);

                SqlHelper.ExecuteNonQuery(InsertStatement, System.Data.CommandType.StoredProcedure, parametros);
            }
            catch (Exception ex)
            {

                throw;
            }

        }

        /// <summary>
        /// Actualiza uno de los datos históricos de la empresa.
        /// </summary>
        /// <param name="obj">Objeto de tipo <see cref="EmpresaDatosHistoricos"/>> cargado con los nuevos datos de la empresa.</param>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public void Update(EmpresaDatosHistoricos obj)
        {
            try
            {
                SqlParameter[] parametros = new SqlParameter[8];
                parametros[0] = new SqlParameter("@IdEmpresaDatosHistoricos", obj.IdEmpresaDatosHistoricos);
                parametros[1] = new SqlParameter("@FechaInicioActividad", obj.FechaInicioActividad);
                parametros[2] = new SqlParameter("@CUIT", obj.CUIT);
                parametros[3] = new SqlParameter("@RazonSocial", obj.RazonSocial);
                parametros[4] = new SqlParameter("@Domicilio", obj.Domicilio);
                parametros[5] = new SqlParameter("@CondicionIVA", obj.CondicionIVA);
                parametros[6] = new SqlParameter("@FechaVigenciaDesde", obj.FechaVigenciaDesde);
                parametros[7] = new SqlParameter("@FechaVigenciaHasta", obj.FechaVigenciaHasta);

                SqlHelper.ExecuteNonQuery(UpdateStatement, System.Data.CommandType.StoredProcedure, parametros);
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        /// <summary>
        /// Deshabilita un dato histórico habilitado de la empresa.
        /// </summary>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID del dato histórico de la empresa.</param>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public void Disable(Guid id)
        {
            try
            {
                SqlParameter[] parametros = new SqlParameter[1];
                parametros[0] = new SqlParameter("@IdEmpresaDatosHistoricos", id);

                SqlHelper.ExecuteNonQuery(DisableStatement, System.Data.CommandType.StoredProcedure, parametros);
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        /// <summary>
        /// Habilita un dato histórico deshabilitado de la empresa.
        /// </summary>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID del dato histórico de la empresa.</param>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public void Enable(Guid id)
        {
            try
            {
                SqlParameter[] parametros = new SqlParameter[1];
                parametros[0] = new SqlParameter("@IdEmpresaDatosHistoricos", id);

                SqlHelper.ExecuteNonQuery(EnableStatement, System.Data.CommandType.StoredProcedure, parametros);
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        /// <summary>
        /// Trae la información de todos los datos históricos habilitados de la empresa.
        /// </summary>
        /// <returns>Una lista de objetos de tipo <see cref="EmpresaDatosHistoricos"/>> cargado con los datos históricos de la empresa encontrados. Si no existen datos históricos habilitados, retorna un null.</returns>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public List<EmpresaDatosHistoricos> GetAll()
        {
            try
            {
                List<EmpresaDatosHistoricos> provincias = null;

                using (SqlDataReader dr = SqlHelper.ExecuteReader(SelectAllStatement, System.Data.CommandType.StoredProcedure,
                    new SqlParameter[] { }))
                {
                    while (dr.Read())
                    {
                        object[] campos = new object[dr.FieldCount];
                        dr.GetSqlValues(campos);

                        //Usamos el adaptador para HIDRATAR el objeto EmpresaDatosHistoricos
                        provincias.Add(EmpresaDatosHistoricosAdapter.Current.Adapt(campos));
                    }

                }

                return provincias;
            }
            catch (Exception ex)
            {
                //ex.HandleException();
                //ExceptionService.Current.HandleException(new DALException(ex));
                throw;
            }

        }

        /// <summary>
        /// Trae un dato histórico habilitado de la empresa.
        /// </summary>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID del dato histórico habilitado de la empresa.</param>
        /// <returns>Un objeto de tipo <see cref="EmpresaDatosHistoricos"/>> cargado con sus respectivos datos. Si no existe el dato histórico habilitado de la empresa, retorna un null.</returns> ??????????? HACER EXCEPCIÓN
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public EmpresaDatosHistoricos GetById(Guid id)
        {
            try
            {
                EmpresaDatosHistoricos provincia = null;

                using (SqlDataReader dr = SqlHelper.ExecuteReader(SelectOneStatement, System.Data.CommandType.StoredProcedure, new SqlParameter("@IdEmpresaDatosHistoricos", id)))
                {
                    if (dr.Read())
                    {
                        object[] campos = new object[dr.FieldCount];
                        dr.GetSqlValues(campos);

                        //Usamos el adaptador para HIDRATAR el objeto EmpresaDatosHistoricos
                        provincia = EmpresaDatosHistoricosAdapter.Current.Adapt(campos);
                    }
                }
                return provincia;
            }
            catch (Exception ex)
            {
                //ex.HandleException();
                //ExceptionService.Current.HandleException(new DALException(ex));
                throw;
            }
        }

        /// <summary>
        /// Trae los datos vigentes habilitados de la empresa.
        /// </summary>
        /// <param name="fechactual">Un objeto de tipo <see cref="DateTime"/> el cual corresponde a la fecha actual.</param>
        /// <returns>Un objeto de tipo <see cref="EmpresaDatosHistoricos"/>> cargado con sus respectivos datos. Si no existe el dato histórico habilitado de la empresa, retorna un null.</returns> ??????????? HACER EXCEPCIÓN
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public EmpresaDatosHistoricos GetActual(DateTime fechactual)
        {
            try
            {
                EmpresaDatosHistoricos provincia = null;

                using (SqlDataReader dr = SqlHelper.ExecuteReader(SelectActualStatement, System.Data.CommandType.StoredProcedure, new SqlParameter("@FechaActual", fechactual)))
                {
                    if (dr.Read())
                    {
                        object[] campos = new object[dr.FieldCount];
                        dr.GetSqlValues(campos);

                        //Usamos el adaptador para HIDRATAR el objeto EmpresaDatosHistoricos
                        provincia = EmpresaDatosHistoricosAdapter.Current.Adapt(campos);
                    }
                }
                return provincia;
            }
            catch (Exception ex)
            {
                //ex.HandleException();
                //ExceptionService.Current.HandleException(new DALException(ex));
                throw;
            }
        }
        /// <summary>
        /// Trae la información de todos los datos históricos, independientemente de su estado de habilitación, de la empresa.
        /// </summary>
        /// <returns>Una lista de objetos de tipo <see cref="EmpresaDatosHistoricos"/>> cargado con los datos históricos de la empresa encontrados. Si no existen datos históricos, retorna un null.</returns>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public List<EmpresaDatosHistoricos> GetAllIncludingDisabled()
        {
            try
            {
                List<EmpresaDatosHistoricos> provincias = null;

                using (SqlDataReader dr = SqlHelper.ExecuteReader(SelectAllStatement, System.Data.CommandType.StoredProcedure,
                    new SqlParameter("@IncluirDeshabilitados", true)))
                {
                    while (dr.Read())
                    {
                        object[] campos = new object[dr.FieldCount];
                        dr.GetSqlValues(campos);

                        //Usamos el adaptador para HIDRATAR el objeto EmpresaDatosHistoricos
                        provincias.Add(EmpresaDatosHistoricosAdapter.Current.Adapt(campos));
                    }

                }

                return provincias;
            }
            catch (Exception ex)
            {
                //ex.HandleException();
                //ExceptionService.Current.HandleException(new DALException(ex));
                throw;
            }

        }

        /// <summary>
        /// Trae un dato histórico, independientemente de su estado de habilitación, de la empresa.
        /// </summary>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID del dato histórico de la empresa.</param>
        /// <returns>Un objeto de tipo <see cref="EmpresaDatosHistoricos"/>> cargado con sus respectivos datos. Si no existe el dato histórico, retorna un null.</returns> ??????????? HACER EXCEPCIÓN
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public EmpresaDatosHistoricos GetByIdIncludingDisabled(Guid id)
        {
            try
            {
                EmpresaDatosHistoricos provincia = null;

                SqlParameter[] parametros = new SqlParameter[2];
                parametros[0] = new SqlParameter("@IdEmpresaDatosHistoricos", id);
                parametros[1] = new SqlParameter("@IncluirDeshabilitados", true);

                using (SqlDataReader dr = SqlHelper.ExecuteReader(SelectOneStatement, System.Data.CommandType.StoredProcedure, parametros))
                {
                    if (dr.Read())
                    {
                        object[] campos = new object[dr.FieldCount];
                        dr.GetSqlValues(campos);

                        //Usamos el adaptador para HIDRATAR el objeto EmpresaDatosHistoricos
                        provincia = EmpresaDatosHistoricosAdapter.Current.Adapt(campos);
                    }
                }
                return provincia;
            }
            catch (Exception ex)
            {
                //ex.HandleException();
                //ExceptionService.Current.HandleException(new DALException(ex));
                throw;
            }
        }
    }
}
