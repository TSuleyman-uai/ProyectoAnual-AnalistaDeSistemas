using DAL.Implementations.SqlServer.Adapters.EnumAdapters;
using DAL.Interfaces;
using DAL.Tools;
using Domain.Enums;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Implementations.SqlServer.Enums
{
    /// <summary>
    /// Esta clase provee los métodos necesarios para gestionar la información de los tipos de materia prima en SQL Server mediante stored procedures.
    /// </summary>
    internal sealed class MateriaPrimaTipoSqlServerRepository : IGenericRepository<MateriaPrimaTipo>
    {
        #region Singleton
        /// <summary>
        /// Instancia única del repositorio.
        /// </summary>
        /// <remarks>
        /// Implementa el patrón de diseño Singleton para garantizar que exista una única instancia de <see cref="MateriaPrimaTipoSqlServerRepository"/> durante todo el ciclo de vida de la aplicación.
        /// </remarks>
        private readonly static MateriaPrimaTipoSqlServerRepository _instance = new MateriaPrimaTipoSqlServerRepository();

        /// <summary>
        /// Obtiene la instancia única del repositorio de los tipos de materia prima.
        /// </summary>
        public static MateriaPrimaTipoSqlServerRepository Current
        {
            get
            {
                return _instance;
            }
        }

        /// <summary>
        /// Constructor privado para evitar la creación de instancias externas.
        /// </summary>
        private MateriaPrimaTipoSqlServerRepository()
        {
            //Implent here the initialization of your singleton
        }
        #endregion


        #region Statements
        // Nombres de los stored procedures utilizados por este repositorio.
        // Cada propiedad retorna el nombre exacto del stored procedure en la base de datos SQL correspondiente a cada operación.

        private string InsertStatement
        {
            get => "MateriaPrimaTipoInsert";
        }

        private string UpdateStatement
        {
            get => "MateriaPrimaTipoUpdate";
        }

        private string DisableStatement
        {
            get => "MateriaPrimaTipoDisable";
        }

        private string EnableStatement
        {
            get => "MateriaPrimaTipoEnable";
        }

        private string SelectOneStatement
        {
            get => "MateriaPrimaTipoSelect";
        }

        private string SelectAllStatement
        {
            get => "MateriaPrimaTipoSelectAll";
        }
        #endregion

        /// <summary>
        /// Inserta un nuevo tipo de materia prima.
        /// </summary>
        /// <param name="obj">Objeto de tipo <see cref="MateriaPrimaTipo"/>> cargado con los datos del nuevo tipo de materia prima.</param>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public void Add(MateriaPrimaTipo obj)
        {
            try
            {
                SqlParameter[] parametros = new SqlParameter[3];
                parametros[0] = new SqlParameter("@IdMateriaPrimaTipo", obj.IdMateriaPrimaTipo);
                parametros[1] = new SqlParameter("@Descripcion", obj.Descripcion);
                parametros[2] = new SqlParameter("@Habilitado", 1);

                SqlHelper.ExecuteNonQuery(InsertStatement, System.Data.CommandType.StoredProcedure, parametros);
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        /// <summary>
        /// Actualiza los datos de un tipo de materia prima existente.
        /// </summary>
        /// <param name="obj">Objeto de tipo <see cref="MateriaPrimaTipo"/>> cargado con los nuevos datos del tipo de materia prima.</param>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public void Update(MateriaPrimaTipo obj)
        {
            try
            {
                SqlParameter[] parametros = new SqlParameter[2];
                parametros[0] = new SqlParameter("@IdMateriaPrimaTipo", obj.IdMateriaPrimaTipo);
                parametros[1] = new SqlParameter("@Descripcion", obj.Descripcion);

                SqlHelper.ExecuteNonQuery(UpdateStatement, System.Data.CommandType.StoredProcedure, parametros);
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        /// <summary>
        /// Deshabilita un tipo de materia prima habilitado.
        /// </summary>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID del tipo de materia prima habilitado.</param>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public void Disable(Guid id)
        {
            try
            {
                SqlParameter[] parametros = new SqlParameter[1];
                parametros[0] = new SqlParameter("@IdMateriaPrimaTipo", id);

                SqlHelper.ExecuteNonQuery(DisableStatement, System.Data.CommandType.StoredProcedure, parametros);
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        /// <summary>
        /// Habilita un tipo de materia prima deshabilitado.
        /// </summary>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID del tipo de materia prima deshabilitado.</param>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public void Enable(Guid id)
        {
            try
            {
                SqlParameter[] parametros = new SqlParameter[1];
                parametros[0] = new SqlParameter("@IdMateriaPrimaTipo", id);

                SqlHelper.ExecuteNonQuery(EnableStatement, System.Data.CommandType.StoredProcedure, parametros);
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        /// <summary>
        /// Trae la información de todos los tipos de materia prima habilitados.
        /// </summary>
        /// <returns>Una lista de objetos de tipo <see cref="MateriaPrimaTipo"/>> cargado con los datos de los tipo de materia prima encontrados. Si no existen tipos habilitadas, retorna un null.</returns>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public List<MateriaPrimaTipo> GetAll()
        {
            try
            {
                List<MateriaPrimaTipo> materiast = new List<MateriaPrimaTipo>();

                using (SqlDataReader dr = SqlHelper.ExecuteReader(SelectAllStatement, System.Data.CommandType.StoredProcedure,
                    new SqlParameter[] { }))
                {
                    while (dr.Read())
                    {
                        object[] campos = new object[dr.FieldCount];
                        dr.GetSqlValues(campos);

                        //Usamos el adaptador para HIDRATAR el objeto MateriaPrimaTipo
                        materiast.Add(MateriaPrimaTipoAdapter.Current.Adapt(campos));
                    }

                }

                return materiast;
            }
            catch (Exception ex)
            {
                //ex.HandleException();
                //ExceptionService.Current.HandleException(new DALException(ex));
                throw;
            }
        }

        /// <summary>
        /// Trae la información completa de un tipo de materia prima habilitado.
        /// </summary>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID del tipo de materia prima habilitado.</param>
        /// <returns>Un objeto de tipo <see cref="MateriaPrimaTipo"/>> cargado con sus respectivos datos. Si no existe el tipo de materia prima habilitada, retorna un null.</returns> ??????????? HACER EXCEPCIÓN
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public MateriaPrimaTipo GetById(Guid id)
        {
            try
            {
                MateriaPrimaTipo materiat = new MateriaPrimaTipo();

                using (SqlDataReader dr = SqlHelper.ExecuteReader(SelectOneStatement, System.Data.CommandType.StoredProcedure,
                    new SqlParameter("@IdMateriaPrimaTipo", id)))
                {
                    while (dr.Read())
                    {
                        object[] campos = new object[dr.FieldCount];
                        dr.GetSqlValues(campos);

                        //Usamos el adaptador para HIDRATAR el objeto MateriaPrimaTipo
                        materiat = MateriaPrimaTipoAdapter.Current.Adapt(campos);
                    }

                }

                return materiat;
            }
            catch (Exception ex)
            {
                //ex.HandleException();
                //ExceptionService.Current.HandleException(new DALException(ex));
                throw;
            }
        }

        /// <summary>
        /// Trae la información de todos los tipo de materia prima, independientemente de su estado de habilitación.
        /// </summary>
        /// <returns>Una lista de objetos de tipo <see cref="MateriaPrimaTipo"/>> cargado con los datos de los tipo de materia prima encontrados. Si no existen tipos, retorna un null.</returns>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public List<MateriaPrimaTipo> GetAllIncludingDisabled()
        {
            try
            {
                List<MateriaPrimaTipo> materiast = new List<MateriaPrimaTipo>();

                using (SqlDataReader dr = SqlHelper.ExecuteReader(SelectAllStatement, System.Data.CommandType.StoredProcedure,
                    new SqlParameter("@IncluirDeshabilitados", true)))
                {
                    while (dr.Read())
                    {
                        object[] campos = new object[dr.FieldCount];
                        dr.GetSqlValues(campos);

                        //Usamos el adaptador para HIDRATAR el objeto MateriaPrimaTipo
                        materiast.Add(MateriaPrimaTipoAdapter.Current.Adapt(campos));
                    }

                }

                return materiast;
            }
            catch (Exception ex)
            {
                //ex.HandleException();
                //ExceptionService.Current.HandleException(new DALException(ex));
                throw;
            }
        }

        /// <summary>
        /// Trae la información completa de un tipo de materia prima, independientemente de su estado de habilitación.
        /// </summary>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID del tipo de materia prima.</param>
        /// <returns>Un objeto de tipo <see cref="MateriaPrimaTipo"/>> cargado con sus respectivos datos. Si no existe el tipo de materia prima, retorna un null.</returns> ??????????? HACER EXCEPCIÓN
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public MateriaPrimaTipo GetByIdIncludingDisabled(Guid id)
        {
            try
            {
                MateriaPrimaTipo materiat = new MateriaPrimaTipo();

                SqlParameter[] parametros = new SqlParameter[2];
                parametros[0] = new SqlParameter("@IdMateriaPrimaTipo", id);
                parametros[1] = new SqlParameter("@IncluirDeshabilitados", true);

                using (SqlDataReader dr = SqlHelper.ExecuteReader(SelectOneStatement, System.Data.CommandType.StoredProcedure,
                    parametros))
                {
                    while (dr.Read())
                    {
                        object[] campos = new object[dr.FieldCount];
                        dr.GetSqlValues(campos);

                        //Usamos el adaptador para HIDRATAR el objeto MateriaPrimaTipo
                        materiat = MateriaPrimaTipoAdapter.Current.Adapt(campos);
                    }

                }

                return materiat;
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
