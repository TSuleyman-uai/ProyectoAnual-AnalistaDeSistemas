using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAL.Implementations.SqlServer.Adapters;
using DAL.Interfaces;
using DAL.Tools;
using Domain;
using DAL.Interfaces.RepositoryInterfaces;

namespace DAL.Implementations.SqlServer
{
    /// <summary>
    /// Esta clase provee los métodos necesarios para gestionar la información de las localidades en SQL Server mediante stored procedures.
    /// </summary>
    internal sealed class LocalidadSqlServerRepository : ILocalidadRepository
    {
        #region Singleton
        /// <summary>
        /// Instancia única del repositorio.
        /// </summary>
        /// <remarks>
        /// Implementa el patrón de diseño Singleton para garantizar que exista una única instancia de <see cref="LocalidadSqlServerRepository"/> durante todo el ciclo de vida de la aplicación.
        /// </remarks>
        private readonly static LocalidadSqlServerRepository _instance = new LocalidadSqlServerRepository();

        /// <summary>
        /// Obtiene la instancia única del repositorio de localidades.
        /// </summary>
        public static LocalidadSqlServerRepository Current
        {
            get
            {
                return _instance;
            }
        }

        /// <summary>
        /// Constructor privado para evitar la creación de instancias externas.
        /// </summary>
        private LocalidadSqlServerRepository()
        {
            //Implent here the initialization of your singleton
        }
        #endregion


        #region Statements
        // Nombres de los stored procedures utilizados por este repositorio.
        // Cada propiedad retorna el nombre exacto del stored procedure en la base de datos SQL correspondiente a cada operación.

        private string InsertStatement
        {
            get => "LocalidadInsert";
        }

        private string UpdateStatement
        {
            get => "LocalidadUpdate";
        }

        private string DisableStatement
        {
            get => "LocalidadDisable";
        }

        private string DisableByIdProvinciaStatement
        {
            get => "LocalidadDisableByIdProvincia";
        }

        private string EnableStatement
        {
            get => "LocalidadEnable";
        }

        private string EnableByIdProvinciaStatement
        {
            get => "LocalidadEnableByIdProvincia";
        }

        private string SelectOneStatement
        {
            get => "LocalidadSelect";
        }

        private string SelectAllStatement
        {
            get => "LocalidadSelectAll";
        }

        private string SelectByIdProvinciaStatement
        {
            get => "LocalidadSelectByIdProvincia";
        }
        #endregion

        /// <summary>
        /// Inserta una nueva localidad.
        /// </summary>
        /// <param name="obj">Objeto de tipo <see cref="Localidad"/>> cargado con los datos de la nueva localidad.</param>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public void Add(Localidad obj)
        {
            try
            {
                SqlParameter[] parametros = new SqlParameter[4];
                parametros[0] = new SqlParameter("@IdLocalidad", obj.IdLocalidad);
                parametros[1] = new SqlParameter("@Nombre", obj.Nombre);
                parametros[2] = new SqlParameter("@CodigoPostal", obj.CodigoPostal);
                parametros[3] = new SqlParameter("@IdProvincia", obj.Provincia.IdProvincia);

                SqlHelper.ExecuteNonQuery(InsertStatement, System.Data.CommandType.StoredProcedure, parametros);
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        /// <summary>
        /// Actualiza los datos de una localidad existente.
        /// </summary>
        /// <param name="obj">Objeto de tipo <see cref="Localidad"/>> cargado con los nuevos datos de la localidad.</param>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public void Update(Localidad obj)
        {
            try
            {
                SqlParameter[] parametros = new SqlParameter[4];
                parametros[0] = new SqlParameter("@IdLocalidad", obj.IdLocalidad);
                parametros[1] = new SqlParameter("@Nombre", obj.Nombre);
                parametros[2] = new SqlParameter("@CodigoPostal", obj.CodigoPostal);
                parametros[3] = new SqlParameter("@IdProvincia", obj.Provincia.IdProvincia);

                SqlHelper.ExecuteNonQuery(UpdateStatement, System.Data.CommandType.StoredProcedure, parametros);
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        /// <summary>
        /// Deshabilita una localidad habilitada.
        /// </summary>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID de la localidad habilitada.</param>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public void Disable(Guid id)
        {
            try
            {
                SqlParameter[] parametros = new SqlParameter[1];
                parametros[0] = new SqlParameter("@IdLocalidad", id);

                SqlHelper.ExecuteNonQuery(DisableStatement, System.Data.CommandType.StoredProcedure, parametros);
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        /// <summary>
        /// Deshabilita todas las localidades habilitadas asociadas a una provincia.
        /// </summary>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID de la provincia.</param>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public void DisableByIdProvincia(Guid id)
        {
            try
            {
                SqlParameter[] parametros = new SqlParameter[1];
                parametros[0] = new SqlParameter("@IdProvincia", id);

                SqlHelper.ExecuteNonQuery(DisableByIdProvinciaStatement, System.Data.CommandType.StoredProcedure, parametros);
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        /// <summary>
        /// Habilita una localidad deshabilitada.
        /// </summary>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID de la localidad deshabilitada.</param>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public void Enable(Guid id)
        {
            try
            {
                SqlParameter[] parametros = new SqlParameter[1];
                parametros[0] = new SqlParameter("@IdLocalidad", id);

                SqlHelper.ExecuteNonQuery(EnableStatement, System.Data.CommandType.StoredProcedure, parametros);
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        /// <summary>
        /// Habilita todas las localidades deshabilitadas asociadas a un provincia.
        /// </summary>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID del provincia.</param>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public void EnableByIdProvincia(Guid id)
        {
            try
            {
                SqlParameter[] parametros = new SqlParameter[1];
                parametros[0] = new SqlParameter("@IdProvincia", id);

                SqlHelper.ExecuteNonQuery(EnableByIdProvinciaStatement, System.Data.CommandType.StoredProcedure, parametros);
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        /// <summary>
        /// Trae la información de todas las localidades habilitados.
        /// </summary>
        /// <returns>Una lista de objetos de tipo <see cref="Localidad"/>> cargado con los datos de las localidades encontrados. Si no existen localidades habilitadas, retorna un null.</returns>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public List<Localidad> GetAll()
        {
            try
            {
                List<Localidad> localidades = null;

                using (SqlDataReader dr = SqlHelper.ExecuteReader(SelectAllStatement, System.Data.CommandType.StoredProcedure,
                    new SqlParameter[] { }))
                {
                    while (dr.Read())
                    {
                        object[] campos = new object[dr.FieldCount];
                        dr.GetSqlValues(campos);

                        //Usamos el adaptador para HIDRATAR el objeto Localidad
                        localidades.Add(LocalidadAdapter.Current.Adapt(campos));
                    }

                }

                return localidades;
            }
            catch (Exception ex)
            {
                //ex.HandleException();
                //ExceptionService.Current.HandleException(new DALException(ex));
                throw;
            }
        }

        /// <summary>
        /// Trae la información completa de la localidad habilitados.
        /// </summary>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID de la localidad habilitado.</param>
        /// <returns>Un objeto de tipo <see cref="Localidad"/>> cargado con sus respectivos datos. Si no existe la localidad habilitada, retorna un null.</returns> ??????????? HACER EXCEPCIÓN
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public Localidad GetById(Guid id)
        {
            try
            {
                Localidad localidad = null;

                using (SqlDataReader dr = SqlHelper.ExecuteReader(SelectOneStatement, System.Data.CommandType.StoredProcedure,
                    new SqlParameter("@IdLocalidad", id)))
                {
                    if (dr.Read())
                    {
                        object[] campos = new object[dr.FieldCount];
                        dr.GetSqlValues(campos);

                        //Usamos el adaptador para HIDRATAR el objeto Localidad
                        localidad = LocalidadAdapter.Current.Adapt(campos);
                    }

                }

                return localidad;
            }
            catch (Exception ex)
            {
                //ex.HandleException();
                //ExceptionService.Current.HandleException(new DALException(ex));
                throw;
            }
        }

        /// <summary>
        /// Trae la información de todas las localidades asociadas a un provincia.
        /// </summary>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID del provincia.</param>
        /// <returns>Una lista de objetos de tipo <see cref="Localidad"/>> cargado con los datos de las localidades encontrados. Si no existen localidades habilitadas, retorna un null.</returns>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public List<Localidad> GetListByIdProvincia(Guid id)
        {
            try
            {
                List<Localidad> localidades = null;

                using (SqlDataReader dr = SqlHelper.ExecuteReader(SelectByIdProvinciaStatement, System.Data.CommandType.StoredProcedure,
                    new SqlParameter("@IdProvincia", id)))
                {
                    while (dr.Read())
                    {
                        object[] campos = new object[dr.FieldCount];
                        dr.GetSqlValues(campos);

                        //Usamos el adaptador para HIDRATAR el objeto Localidad
                        localidades.Add(LocalidadAdapter.Current.Adapt(campos));
                    }

                }

                return localidades;
            }
            catch (Exception ex)
            {
                //ex.HandleException();
                //ExceptionService.Current.HandleException(new DALException(ex));
                throw;
            }
        }

        /// <summary>
        /// Trae la información de todas las localidades, independientemente de su estado de habilitación.
        /// </summary>
        /// <returns>Una lista de objetos de tipo <see cref="Localidad"/>> cargado con los datos de las localidades encontrados. Si no existen localidades, retorna un null.</returns>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public List<Localidad> GetAllIncludingDisabled()
        {
            try
            {
                List<Localidad> localidades = null;

                using (SqlDataReader dr = SqlHelper.ExecuteReader(SelectAllStatement, System.Data.CommandType.StoredProcedure,
                    new SqlParameter("@IncluirDeshabilitados", true)))
                {
                    while (dr.Read())
                    {
                        object[] campos = new object[dr.FieldCount];
                        dr.GetSqlValues(campos);

                        //Usamos el adaptador para HIDRATAR el objeto Localidad
                        localidades.Add(LocalidadAdapter.Current.Adapt(campos));
                    }

                }

                return localidades;
            }
            catch (Exception ex)
            {
                //ex.HandleException();
                //ExceptionService.Current.HandleException(new DALException(ex));
                throw;
            }
        }

        /// <summary>
        /// Trae la información completa de la localidad, independientemente de su estado de habilitación.
        /// </summary>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID de la localidad habilitado.</param>
        /// <returns>Un objeto de tipo <see cref="Localidad"/>> cargado con sus respectivos datos. Si no existe la localidad, retorna un null.</returns> ??????????? HACER EXCEPCIÓN
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public Localidad GetByIdIncludingDisabled(Guid id)
        {
            try
            {
                Localidad localidad = null;

                SqlParameter[] parametros = new SqlParameter[2];
                parametros[0] = new SqlParameter("@IdLocalidad", id);
                parametros[1] = new SqlParameter("@IncluirDeshabilitados", true);

                using (SqlDataReader dr = SqlHelper.ExecuteReader(SelectOneStatement, System.Data.CommandType.StoredProcedure,
                    new SqlParameter("@IdLocalidad", id)))
                {
                    if (dr.Read())
                    {
                        object[] campos = new object[dr.FieldCount];
                        dr.GetSqlValues(campos);

                        //Usamos el adaptador para HIDRATAR el objeto Localidad
                        localidad = LocalidadAdapter.Current.Adapt(campos);
                    }

                }

                return localidad;
            }
            catch (Exception ex)
            {
                //ex.HandleException();
                //ExceptionService.Current.HandleException(new DALException(ex));
                throw;
            }
        }

        /// <summary>
        /// Trae la información de todas las localidades, independientemente de su estado de habilitación, asociadas a una provincia.
        /// </summary>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID de la provincia.</param>
        /// <returns>Una lista de objetos de tipo <see cref="Localidad"/>> cargado con los datos de las localidades encontrados. Si no existen localidades, retorna un null.</returns>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public List<Localidad> GetListByIdProvinciaIncludingDisabled(Guid id)
        {
            try
            {
                List<Localidad> localidades = null;

                SqlParameter[] parametros = new SqlParameter[2];
                parametros[0] = new SqlParameter("@IdProvincia", id);
                parametros[1] = new SqlParameter("@IncluirDeshabilitados", true);

                using (SqlDataReader dr = SqlHelper.ExecuteReader(SelectByIdProvinciaStatement, System.Data.CommandType.StoredProcedure,
                    new SqlParameter("@IdProvincia", id)))
                {
                    while (dr.Read())
                    {
                        object[] campos = new object[dr.FieldCount];
                        dr.GetSqlValues(campos);

                        //Usamos el adaptador para HIDRATAR el objeto Localidad
                        localidades.Add(LocalidadAdapter.Current.Adapt(campos));
                    }

                }

                return localidades;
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
