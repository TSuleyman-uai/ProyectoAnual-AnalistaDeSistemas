using DAL.Implementations.SqlServer.Adapters;
using DAL.Interfaces;
using DAL.Tools;
using Domain;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAL.Interfaces.RepositoryInterfaces;

namespace DAL.Implementations.SqlServer
{
    /// <summary>
    /// Esta clase provee los métodos necesarios para gestionar la información de las sucursales en SQL Server mediante stored procedures.
    /// </summary>
    internal sealed class SucursalSqlServerRepository : ISucursalRepository
    {
        #region Singleton
        /// <summary>
        /// Instancia única del repositorio.
        /// </summary>
        /// <remarks>
        /// Implementa el patrón de diseño Singleton para garantizar que exista una única instancia de <see cref="SucursalSqlServerRepository"/> durante todo el ciclo de vida de la aplicación.
        /// </remarks>
        private readonly static SucursalSqlServerRepository _instance = new SucursalSqlServerRepository();

        /// <summary>
        /// Obtiene la instancia única del repositorio de las sucursales.
        /// </summary>
        public static SucursalSqlServerRepository Current
        {
            get
            {
                return _instance;
            }
        }

        /// <summary>
        /// Constructor privado para evitar la creación de instancias externas.
        /// </summary>
        private SucursalSqlServerRepository()
        {
            //Implent here the initialization of your singleton
        }
        #endregion


        #region Statements
        // Nombres de los stored procedures utilizados por este repositorio.
        // Cada propiedad retorna el nombre exacto del stored procedure en la base de datos SQL correspondiente a cada operación.

        private string InsertStatement
        {
            get => "SucursalInsert";
        }

        private string UpdateStatement
        {
            get => "SucursalUpdate";
        }

        private string DisableStatement
        {
            get => "SucursalDisable";
        }

        private string DisableByIdLocalidadStatement
        {
            get => "SucursalDisableByIdLocalidad";
        }

        private string EnableStatement
        {
            get => "SucursalEnable";
        }

        private string EnableByIdLocalidadStatement
        {
            get => "SucursalEnableByIdLocalidad";
        }

        private string SelectOneStatement
        {
            get => "SucursalSelect";
        }

        private string SelectAllStatement
        {
            get => "SucursalSelectAll";
        }

        private string SelectByIdLocalidadStatement
        {
            get => "SucursalSelectByIdLocalidad";
        }

        private string GetDescripcionStatement
        {
            get => "SucursalDescripcion";
        }
        #endregion

        /// <summary>
        /// Inserta una nueva sucursal.
        /// </summary>
        /// <param name="obj">Objeto de tipo <see cref="Sucursal"/>> cargado con los datos de la nueva sucursal.</param>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public void Add(Sucursal obj)
        {
            try
            {
                SqlParameter[] parametros = new SqlParameter[3];
                parametros[0] = new SqlParameter("@IdSucursal", obj.IdSucursal);
                parametros[1] = new SqlParameter("@Direccion", obj.Direccion);
                parametros[2] = new SqlParameter("@IdLocalidad", obj.Localidad.IdLocalidad);

                SqlHelper.ExecuteNonQuery(InsertStatement, System.Data.CommandType.StoredProcedure, parametros);
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        /// <summary>
        /// Actualiza los datos de una sucursal existente.
        /// </summary>
        /// <param name="obj">Objeto de tipo <see cref="Sucursal"/>> cargado con los nuevos datos de la sucursal.</param>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public void Update(Sucursal obj)
        {
            try
            {
                SqlParameter[] parametros = new SqlParameter[3];
                parametros[0] = new SqlParameter("@IdSucursal", obj.IdSucursal);
                parametros[1] = new SqlParameter("@Direccion", obj.Direccion);
                parametros[2] = new SqlParameter("@IdLocalidad", obj.Localidad.IdLocalidad);

                SqlHelper.ExecuteNonQuery(UpdateStatement, System.Data.CommandType.StoredProcedure, parametros);
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        /// <summary>
        /// Deshabilita una sucursal habilitada.
        /// </summary>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID de la sucursal habilitado.</param>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public void Disable(Guid id)
        {
            try
            {
                SqlParameter[] parametros = new SqlParameter[1];
                parametros[0] = new SqlParameter("@IdSucursal", id);

                SqlHelper.ExecuteNonQuery(DisableStatement, System.Data.CommandType.StoredProcedure, parametros);
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        /// <summary>
        /// Deshabilita todas las sucursales habilitadas asociadas a una localidad.
        /// </summary>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID de la localidad.</param>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public void DisableByIdLocalidad(Guid id)
        {
            try
            {
                SqlParameter[] parametros = new SqlParameter[1];
                parametros[0] = new SqlParameter("@IdLocalidad", id);

                SqlHelper.ExecuteNonQuery(DisableByIdLocalidadStatement, System.Data.CommandType.StoredProcedure, parametros);
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        /// <summary>
        /// Habilita una sucursal deshabilitada.
        /// </summary>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID de la sucursal deshabilitado.</param>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public void Enable(Guid id)
        {
            try
            {
                SqlParameter[] parametros = new SqlParameter[1];
                parametros[0] = new SqlParameter("@IdSucursal", id);

                SqlHelper.ExecuteNonQuery(EnableStatement, System.Data.CommandType.StoredProcedure, parametros);
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        /// <summary>
        /// Habilita todas las sucursales deshabilitadas asociadas a una localidad.
        /// </summary>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID de la localidad.</param>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public void EnableByIdLocalidad(Guid id)
        {
            try
            {
                SqlParameter[] parametros = new SqlParameter[1];
                parametros[0] = new SqlParameter("@IdLocalidad", id);

                SqlHelper.ExecuteNonQuery(EnableByIdLocalidadStatement, System.Data.CommandType.StoredProcedure, parametros);
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        /// <summary>
        /// Trae la información de todas las sucursales habilitadas.
        /// </summary>
        /// <returns>Una lista de objetos de tipo <see cref="Sucursal"/>> cargado con los datos de las sucursales encontradas. Si no existen sucursales habilitadas, retorna un null.</returns>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public List<Sucursal> GetAll()
        {
            try
            {
                List<Sucursal> sucursales = null;

                using (SqlDataReader dr = SqlHelper.ExecuteReader(SelectAllStatement, System.Data.CommandType.StoredProcedure,
                    new SqlParameter[] { }))
                {
                    while (dr.Read())
                    {
                        object[] campos = new object[dr.FieldCount];
                        dr.GetSqlValues(campos);

                        //Usamos el adaptador para HIDRATAR el objeto Sucursal
                        sucursales.Add(SucursalAdapter.Current.Adapt(campos));
                    }

                }

                return sucursales;
            }
            catch (Exception ex)
            {
                //ex.HandleException();
                //ExceptionService.Current.HandleException(new DALException(ex));
                throw;
            }
        }

        /// <summary>
        /// Trae la información completa de una sucursal habilitada.
        /// </summary>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID de la sucursal habilitado.</param>
        /// <returns>Un objeto de tipo <see cref="Sucursal"/>> cargado con sus respectivos datos. Si no existe la sucursal habilitada, retorna un null.</returns> ??????????? HACER EXCEPCIÓN
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public Sucursal GetById(Guid id)
        {
            try
            {
                Sucursal sucursal = null;

                using (SqlDataReader dr = SqlHelper.ExecuteReader(SelectOneStatement, System.Data.CommandType.StoredProcedure,
                    new SqlParameter("@IdSucursal", id)))
                {
                    if (dr.Read())
                    {
                        object[] campos = new object[dr.FieldCount];
                        dr.GetSqlValues(campos);

                        //Usamos el adaptador para HIDRATAR el objeto Sucursal
                        sucursal = SucursalAdapter.Current.Adapt(campos);
                    }

                }

                return sucursal;
            }
            catch (Exception ex)
            {
                //ex.HandleException();
                //ExceptionService.Current.HandleException(new DALException(ex));
                throw;
            }
        }

        /// <summary>
        /// Trae la información de todas las sucursales habilitadas asociadas a una localidad.
        /// </summary>
        /// <returns>Una lista de objetos de tipo <see cref="Sucursal"/>> cargado con los datos de las sucursales encontradas. Si no existen sucursales habilitadas, retorna un null.</returns>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID de la localidad.</param>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public List<Sucursal> GetListByIdLocalidad(Guid id)
        {
            try
            {
                List<Sucursal> sucursales = null;

                using (SqlDataReader dr = SqlHelper.ExecuteReader(SelectByIdLocalidadStatement, System.Data.CommandType.StoredProcedure,
                    new SqlParameter("@IdLocalidad", id)))
                {
                    while (dr.Read())
                    {
                        object[] campos = new object[dr.FieldCount];
                        dr.GetSqlValues(campos);

                        //Usamos el adaptador para HIDRATAR el objeto Sucursal
                        sucursales.Add(SucursalAdapter.Current.Adapt(campos));
                    }

                }

                return sucursales;
            }
            catch (Exception ex)
            {
                //ex.HandleException();
                //ExceptionService.Current.HandleException(new DALException(ex));
                throw;
            }
        }

        /// <summary>
        /// ????
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public string GetDescripcion(Guid id)
        {
            try
            {
                string desc = "";

                using (SqlDataReader dr = SqlHelper.ExecuteReader(GetDescripcionStatement, System.Data.CommandType.StoredProcedure,
                   new SqlParameter("@IdSucursal", id)))
                {
                    while (dr.Read())
                    {
                        object[] campos = new object[dr.FieldCount];
                        dr.GetSqlValues(campos);

                        desc = campos[0].ToString();
                    }

                }

                return desc;
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        /// <summary>
        /// Trae la información de todas las sucursales, independientemente de su estado de habilitación.
        /// </summary>
        /// <returns>Una lista de objetos de tipo <see cref="Sucursal"/>> cargado con los datos de las sucursales encontradas. Si no existen sucursales, retorna un null.</returns>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public List<Sucursal> GetAllIncludingDisabled()
        {

            try
            {
                List<Sucursal> sucursales = null;

                using (SqlDataReader dr = SqlHelper.ExecuteReader(SelectAllStatement, System.Data.CommandType.StoredProcedure,
                    new SqlParameter("@IncluirDeshabilitados", true)))
                {
                    while (dr.Read())
                    {
                        object[] campos = new object[dr.FieldCount];
                        dr.GetSqlValues(campos);

                        //Usamos el adaptador para HIDRATAR el objeto Sucursal
                        sucursales.Add(SucursalAdapter.Current.Adapt(campos));
                    }

                }

                return sucursales;
            }
            catch (Exception ex)
            {
                //ex.HandleException();
                //ExceptionService.Current.HandleException(new DALException(ex));
                throw;
            }
        }

        /// <summary>
        /// Trae la información completa de una sucursal, independientemente de su estado de habilitación.
        /// </summary>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID de la sucursal.</param>
        /// <returns>Un objeto de tipo <see cref="Sucursal"/>> cargado con sus respectivos datos. Si no existe la sucursal, retorna un null.</returns> ??????????? HACER EXCEPCIÓN
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public Sucursal GetByIdIncludingDisabled(Guid id)
        {
            try
            {
                Sucursal sucursal = null;

                SqlParameter[] parametros = new SqlParameter[2];
                parametros[0] = new SqlParameter("@IdSucursal", id);
                parametros[1] = new SqlParameter("@IncluirDeshabilitados", true);

                using (SqlDataReader dr = SqlHelper.ExecuteReader(SelectOneStatement, System.Data.CommandType.StoredProcedure,
                    parametros))
                {
                    if (dr.Read())
                    {
                        object[] campos = new object[dr.FieldCount];
                        dr.GetSqlValues(campos);

                        //Usamos el adaptador para HIDRATAR el objeto Sucursal
                        sucursal = SucursalAdapter.Current.Adapt(campos);
                    }

                }

                return sucursal;
            }
            catch (Exception ex)
            {
                //ex.HandleException();
                //ExceptionService.Current.HandleException(new DALException(ex));
                throw;
            }
        }

        /// <summary>
        /// Trae la información de todas las sucursales, independientemente de su estado de habilitación, asociadas a una localidad.
        /// </summary>
        /// <returns>Una lista de objetos de tipo <see cref="Sucursal"/>> cargado con los datos de las sucursales encontradas. Si no existen sucursales, retorna un null.</returns>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID de la localidad.</param>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public List<Sucursal> GetListByIdLocalidadIncludingDisabled(Guid id)
        {
            try
            {
                List<Sucursal> sucursales = null;

                SqlParameter[] parametros = new SqlParameter[2];
                parametros[0] = new SqlParameter("@IdLocalidad", id);
                parametros[1] = new SqlParameter("@IncluirDeshabilitados", true);

                using (SqlDataReader dr = SqlHelper.ExecuteReader(SelectByIdLocalidadStatement, System.Data.CommandType.StoredProcedure,
                    parametros))
                {
                    while (dr.Read())
                    {
                        object[] campos = new object[dr.FieldCount];
                        dr.GetSqlValues(campos);

                        //Usamos el adaptador para HIDRATAR el objeto Sucursal
                        sucursales.Add(SucursalAdapter.Current.Adapt(campos));
                    }

                }

                return sucursales;
            }
            catch (Exception ex)
            {
                //ex.HandleException();
                //ExceptionService.Current.HandleException(new DALException(ex));
                throw;
            }
        }

        /// <summary>
        /// ????
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public string GetDescripcionIncludingDisabled(Guid id)
        {
            try
            {
                string desc = "";

                SqlParameter[] parametros = new SqlParameter[2];
                parametros[0] = new SqlParameter("@IdSucursal", id);
                parametros[1] = new SqlParameter("@IncluirDeshabilitados", true);

                using (SqlDataReader dr = SqlHelper.ExecuteReader(GetDescripcionStatement, System.Data.CommandType.StoredProcedure,
                   parametros))
                {
                    while (dr.Read())
                    {
                        object[] campos = new object[dr.FieldCount];
                        dr.GetSqlValues(campos);

                        desc = campos[0].ToString();
                    }

                }

                return desc;
            }
            catch (Exception ex)
            {

                throw;
            }
        }

    }
}
