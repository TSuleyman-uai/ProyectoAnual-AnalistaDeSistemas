using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAL.Interfaces.RepositoryInterfaces;
using Domain;
using DAL.Implementations.SqlServer.Adapters;
using DAL.Tools;
using System.Data.SqlClient;

namespace DAL.Implementations.SqlServer
{
    /// <summary>
    /// Esta clase provee los métodos necesarios para gestionar la información de las personas en SQL Server mediante stored procedures.
    /// </summary>
    internal sealed class PersonaSqlServerRepository : IPersonaRepository
    {
        #region Singleton
        /// <summary>
        /// Instancia única del repositorio.
        /// </summary>
        /// <remarks>
        /// Implementa el patrón de diseño Singleton para garantizar que exista una única instancia de <see cref="PersonaSqlServerRepository"/> durante todo el ciclo de vida de la aplicación.
        /// </remarks>
        private readonly static PersonaSqlServerRepository _instance = new PersonaSqlServerRepository();

        /// <summary>
        /// Obtiene la instancia única del repositorio de las personas.
        /// </summary>
        public static PersonaSqlServerRepository Current
        {
            get
            {
                return _instance;
            }
        }

        /// <summary>
        /// Constructor privado para evitar la creación de instancias externas.
        /// </summary>
        private PersonaSqlServerRepository()
        {
            //Implent here the initialization of your singleton
        }
        #endregion


        #region Statements
        // Nombres de los stored procedures utilizados por este repositorio.
        // Cada propiedad retorna el nombre exacto del stored procedure en la base de datos SQL correspondiente a cada operación.

        private string InsertStatement
        {
            get => "PersonaInsert";
        }

        private string UpdateStatement
        {
            get => "PersonaUpdate";
        }

        private string DisableStatement
        {
            get => "PersonaDisable";
        }

        private string DisableByIdLocalidadStatement
        {
            get => "PersonaDisableByIdLocalidad";
        }

        private string EnableStatement
        {
            get => "PersonaEnable";
        }

        private string EnableByIdLocalidadStatement
        {
            get => "PersonaEnableByIdLocalidad";
        }

        private string SelectOneStatement
        {
            get => "PersonaSelect";
        }

        private string SelectAllStatement
        {
            get => "PersonaSelectAll";
        }

        private string SelectByIdLocalidadStatement
        {
            get => "PersonaSelectByIdLocalidad";
        }
        #endregion

        /// <summary>
        /// Inserta una nueva persona.
        /// </summary>
        /// <param name="obj">Objeto de tipo <see cref="Persona"/>> cargado con los datos de la nueva persona.</param>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public void Add(Persona obj)
        {
            try
            {
                SqlParameter[] parametros = new SqlParameter[8];
                parametros[0] = new SqlParameter("@IdPersona", obj.IdPersona);
                parametros[1] = new SqlParameter("@Nombre", obj.Nombre);
                parametros[2] = new SqlParameter("@Apellido", obj.Apellido);
                parametros[3] = new SqlParameter("@CUIL", obj.CUIL);
                parametros[4] = new SqlParameter("@Domicilio", obj.Domicilio);
                parametros[5] = new SqlParameter("@IdLocalidad", obj.Localidad.IdLocalidad);
                parametros[6] = new SqlParameter("@Email", obj.Email);
                parametros[7] = new SqlParameter("@Telefono", obj.Telefono);

                SqlHelper.ExecuteNonQuery(InsertStatement, System.Data.CommandType.StoredProcedure, parametros);
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        /// <summary>
        /// Actualiza los datos de una persona existente.
        /// </summary>
        /// <param name="obj">Objeto de tipo <see cref="Persona"/>> cargado con los nuevos datos de la persona.</param>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public void Update(Persona obj)
        {
            try
            {
                SqlParameter[] parametros = new SqlParameter[8];
                parametros[0] = new SqlParameter("@IdPersona", obj.IdPersona);
                parametros[1] = new SqlParameter("@Nombre", obj.Nombre);
                parametros[2] = new SqlParameter("@Apellido", obj.Apellido);
                parametros[3] = new SqlParameter("@CUIL", obj.CUIL);
                parametros[4] = new SqlParameter("@Domicilio", obj.Domicilio);
                parametros[5] = new SqlParameter("@IdLocalidad", obj.Localidad.IdLocalidad);
                parametros[6] = new SqlParameter("@Email", obj.Email);
                parametros[7] = new SqlParameter("@Telefono", obj.Telefono);

                SqlHelper.ExecuteNonQuery(UpdateStatement, System.Data.CommandType.StoredProcedure, parametros);
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        /// <summary>
        /// Deshabilita una persona habilitada.
        /// </summary>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID de la persona habilitada.</param>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public void Disable(Guid id)
        {
            try
            {
                SqlParameter[] parametros = new SqlParameter[1];
                parametros[0] = new SqlParameter("@IdPersona", id);

                SqlHelper.ExecuteNonQuery(DisableStatement, System.Data.CommandType.StoredProcedure, parametros);
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        /// <summary>
        /// Habilita una persona deshabilitada.
        /// </summary>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID de la persona deshabilitada.</param>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public void Enable(Guid id)
        {
            try
            {
                SqlParameter[] parametros = new SqlParameter[1];
                parametros[0] = new SqlParameter("@IdPersona", id);

                SqlHelper.ExecuteNonQuery(EnableStatement, System.Data.CommandType.StoredProcedure, parametros);
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        /// <summary>
        /// Trae la información de todas las personas habilitadas.
        /// </summary>
        /// <returns>Una lista de objetos de tipo <see cref="Persona"/>> cargado con los datos de las personas encontradas. Si no existen personas habilitadas, retorna un null.</returns>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public List<Persona> GetAll()
        {
            try
            {
                List<Persona> personas = null;

                using (SqlDataReader dr = SqlHelper.ExecuteReader(SelectAllStatement, System.Data.CommandType.StoredProcedure,
                    new SqlParameter[] { }))
                {
                    while (dr.Read())
                    {
                        object[] campos = new object[dr.FieldCount];
                        dr.GetSqlValues(campos);

                        //Usamos el adaptador para HIDRATAR el objeto Persona
                        personas.Add(PersonaAdapter.Current.Adapt(campos));
                    }

                }

                return personas;
            }
            catch (Exception ex)
            {
                //ex.HandleException();
                //ExceptionService.Current.HandleException(new DALException(ex));
                throw;
            }
        }

        /// <summary>
        /// Trae la información completa de una persona habilitada.
        /// </summary>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID de la persona.</param>
        /// <returns>Un objeto de tipo <see cref="Persona"/>> cargado con sus respectivos datos. Si no existe la persona habilitada, retorna un null.</returns> ??????????? HACER EXCEPCIÓN
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public Persona GetById(Guid id)
        {
            try
            {
                Persona persona = null;

                using (SqlDataReader dr = SqlHelper.ExecuteReader(SelectOneStatement, System.Data.CommandType.StoredProcedure,
                    new SqlParameter("@IdPersona", id)))
                {
                    if (dr.Read())
                    {
                        object[] campos = new object[dr.FieldCount];
                        dr.GetSqlValues(campos);

                        //Usamos el adaptador para HIDRATAR el objeto Persona
                        persona = PersonaAdapter.Current.Adapt(campos);
                    }

                }

                return persona;
            }
            catch (Exception ex)
            {
                //ex.HandleException();
                //ExceptionService.Current.HandleException(new DALException(ex));
                throw;
            }
        }

        /// <summary>
        /// Trae la información de todas las personas habilitados asociadas a una localidad.
        /// </summary>
        /// <returns>Una lista de objetos de tipo <see cref="Persona"/>> cargado con los datos las personas encontradas. Si no existen personas habilitadas, retorna un null.</returns>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID del localidad.</param>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public List<Persona> GetListByIdLocalidad(Guid id)
        {
            try
            {
                List<Persona> personas = null;

                using (SqlDataReader dr = SqlHelper.ExecuteReader(SelectByIdLocalidadStatement, System.Data.CommandType.StoredProcedure,
                    new SqlParameter("@IdLocalidad", id)))
                {
                    while (dr.Read())
                    {
                        object[] campos = new object[dr.FieldCount];
                        dr.GetSqlValues(campos);

                        //Usamos el adaptador para HIDRATAR el objeto Persona
                        personas.Add(PersonaAdapter.Current.Adapt(campos));
                    }

                }

                return personas;
            }
            catch (Exception ex)
            {
                //ex.HandleException();
                //ExceptionService.Current.HandleException(new DALException(ex));
                throw;
            }
        }
        /// <summary>
        /// Trae la información de todas las personas, independientemente de su estado de habilitación.
        /// </summary>
        /// <returns>Una lista de objetos de tipo <see cref="Persona"/>> cargado con los datos de las personas encontradas. Si no existen personas, retorna un null.</returns>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public List<Persona> GetAllIncludingDisabled()
        {
            try
            {
                List<Persona> personas = null;

                using (SqlDataReader dr = SqlHelper.ExecuteReader(SelectAllStatement, System.Data.CommandType.StoredProcedure,
                    new SqlParameter("@IncluirDeshabilitados", true)))
                {
                    while (dr.Read())
                    {
                        object[] campos = new object[dr.FieldCount];
                        dr.GetSqlValues(campos);

                        //Usamos el adaptador para HIDRATAR el objeto Persona
                        personas.Add(PersonaAdapter.Current.Adapt(campos));
                    }

                }

                return personas;
            }
            catch (Exception ex)
            {
                //ex.HandleException();
                //ExceptionService.Current.HandleException(new DALException(ex));
                throw;
            }
        }

        /// <summary>
        /// Trae la información completa de una persona, independientemente de su estado de habilitación.
        /// </summary>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID de la persona.</param>
        /// <returns>Un objeto de tipo <see cref="Persona"/>> cargado con sus respectivos datos. Si no existe el detalle de persona, retorna un null.</returns> ??????????? HACER EXCEPCIÓN
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public Persona GetByIdIncludingDisabled(Guid id)
        {
            try
            {
                Persona persona = null;

                SqlParameter[] parametros = new SqlParameter[2];
                parametros[0] = new SqlParameter("@IdPersona", id);
                parametros[1] = new SqlParameter("@IncluirDeshabilitados", true);

                using (SqlDataReader dr = SqlHelper.ExecuteReader(SelectOneStatement, System.Data.CommandType.StoredProcedure,
                    parametros))
                {
                    if (dr.Read())
                    {
                        object[] campos = new object[dr.FieldCount];
                        dr.GetSqlValues(campos);

                        //Usamos el adaptador para HIDRATAR el objeto Persona
                        persona = PersonaAdapter.Current.Adapt(campos);
                    }

                }

                return persona;
            }
            catch (Exception ex)
            {
                //ex.HandleException();
                //ExceptionService.Current.HandleException(new DALException(ex));
                throw;
            }
        }

        /// <summary>
        /// Trae la información de todas las personas, independientemente de su estado de habilitación, asociadas a una localidad.
        /// </summary>
        /// <returns>Una lista de objetos de tipo <see cref="Persona"/>> cargado con los datos las personas encontradas. Si no existen personas, retorna un null.</returns>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID del localidad.</param>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public List<Persona> GetListByIdLocalidadIncludingDisabled(Guid id)
        {
            try
            {
                List<Persona> personas = null;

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

                        //Usamos el adaptador para HIDRATAR el objeto Persona
                        personas.Add(PersonaAdapter.Current.Adapt(campos));
                    }

                }

                return personas;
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