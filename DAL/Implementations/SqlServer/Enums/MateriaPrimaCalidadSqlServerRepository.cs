using DAL.Implementations.SqlServer.Adapters.EnumAdapters;
using DAL.Interfaces;
using DAL.Interfaces.RepositoryInterfaces.Enums;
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
    /// Esta clase provee los métodos necesarios para gestionar la información de los calidades de materia prima en SQL Server mediante stored procedures.
    /// </summary>
    public sealed class MateriaPrimaCalidadSqlServerRepository : IMateriaPrimaCalidadRepository
    {
        #region Singleton
        /// <summary>
        /// Instancia única del repositorio.
        /// </summary>
        /// <remarks>
        /// Implementa el patrón de diseño Singleton para garantizar que exista una única instancia de <see cref="MateriaPrimaCalidadSqlServerRepository"/> durante todo el ciclo de vida de la aplicación.
        /// </remarks>
        private readonly static MateriaPrimaCalidadSqlServerRepository _instance = new MateriaPrimaCalidadSqlServerRepository();

        /// <summary>
        /// Obtiene la instancia única del repositorio de las calidades de materia prima.
        /// </summary>
        public static MateriaPrimaCalidadSqlServerRepository Current
        {
            get
            {
                return _instance;
            }
        }

        /// <summary>
        /// Constructor privado para evitar la creación de instancias externas.
        /// </summary>
        private MateriaPrimaCalidadSqlServerRepository()
        {
            //Implent here the initialization of your singleton
        }
        #endregion


        #region Statements
        // Nombres de los stored procedures utilizados por este repositorio.
        // Cada propiedad retorna el nombre exacto del stored procedure en la base de datos SQL correspondiente a cada operación.

        private string InsertStatement
        {
            get => "MateriaPrimaCalidadInsert";
        }

        private string UpdateStatement
        {
            get => "MateriaPrimaCalidadUpdate";
        }

        private string DisableStatement
        {
            get => "MateriaPrimaCalidadDisable";
        }

        private string EnableStatement
        {
            get => "MateriaPrimaCalidadEnable";
        }

        private string SelectOneStatement
        {
            get => "MateriaPrimaCalidadSelect";
        }

        private string SelectAllStatement
        {
            get => "MateriaPrimaCalidadSelectAll";
        }

        private string SelectByIdStockMPStatement
        {
            get => "MateriaPrimaCalidadSelectByIdStockMP";
        }
        
        #endregion

        /// <summary>
        /// Inserta un nueva calidad de materia prima.
        /// </summary>
        /// <param name="obj">Objeto de tipo <see cref="MateriaPrimaCalidad"/>> cargado con los datos del nueva calidad de materia prima.</param>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public void Add(MateriaPrimaCalidad obj)
        {
            try
            {
                SqlParameter[] parametros = new SqlParameter[3];
                parametros[1] = new SqlParameter("@IdMateriaPrimaCalidad", obj.IdMateriaPrimaCalidad);
                parametros[2] = new SqlParameter("@Descripcion", obj.Descripcion);
                parametros[3] = new SqlParameter("@Habilitado", 1);

                SqlHelper.ExecuteNonQuery(InsertStatement, System.Data.CommandType.StoredProcedure, parametros);
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        /// <summary>
        /// Actualiza los datos de un calidad de materia prima existente.
        /// </summary>
        /// <param name="obj">Objeto de tipo <see cref="MateriaPrimaCalidad"/>> cargado con los nuevos datos de la calidad de materia prima.</param>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public void Update(MateriaPrimaCalidad obj)
        {
            try
            {
                SqlParameter[] parametros = new SqlParameter[2];
                parametros[1] = new SqlParameter("@IdMateriaPrimaCalidad", obj.IdMateriaPrimaCalidad);
                parametros[2] = new SqlParameter("@Descripcion", obj.Descripcion);

                SqlHelper.ExecuteNonQuery(UpdateStatement, System.Data.CommandType.StoredProcedure, parametros);
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        /// <summary>
        /// Deshabilita un calidad habilitada de materia prima.
        /// </summary>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID de la calidad de materia prima habilitada.</param>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public void Disable(Guid id)
        {
            try
            {
                SqlParameter[] parametros = new SqlParameter[1];
                parametros[0] = new SqlParameter("@IdMateriaPrimaCalidad", id);

                SqlHelper.ExecuteNonQuery(DisableStatement, System.Data.CommandType.StoredProcedure, parametros);
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        /// <summary>
        /// Habilita un calidad deshabilitada de materia prima.
        /// </summary>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID de la calidad de materia prima deshabilitada.</param>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public void Enable(Guid id)
        {
            try
            {
                SqlParameter[] parametros = new SqlParameter[1];
                parametros[0] = new SqlParameter("@IdMateriaPrimaCalidad", id);

                SqlHelper.ExecuteNonQuery(EnableStatement, System.Data.CommandType.StoredProcedure, parametros);
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        /// <summary>
        /// Trae la información de todas los calidades de materia prima habilitados.
        /// </summary>
        /// <returns>Una lista de objetos de tipo <see cref="MateriaPrimaCalidad"/>> cargado con los datos de las calidades de materia prima encontrados. Si no existen calidades habilitadas, retorna un null.</returns>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public List<MateriaPrimaCalidad> GetAll()
        {
            try
            {
                List<MateriaPrimaCalidad> materiasst = new List<MateriaPrimaCalidad>();

                using (SqlDataReader dr = SqlHelper.ExecuteReader(SelectAllStatement, System.Data.CommandType.StoredProcedure,
                    new SqlParameter[] { }))
                {
                    while (dr.Read())
                    {
                        object[] campos = new object[dr.FieldCount];
                        dr.GetSqlValues(campos);

                        //Usamos el adaptador para HIDRATAR el objeto MateriaPrimaCalidad
                        materiasst.Add(MateriaPrimaCalidadAdapter.Current.Adapt(campos));
                    }

                }

                return materiasst;
            }
            catch (Exception ex)
            {
                //ex.HandleException();
                //ExceptionService.Current.HandleException(new DALException(ex));
                throw;
            }
        }

        /// <summary>
        /// Trae la información completa de una calidad de materia prima habilitada.
        /// </summary>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID del calidad de materia prima habilitada.</param>
        /// <returns>Un objeto de tipo <see cref="MateriaPrimaCalidad"/>> cargado con sus respectivos datos. Si no existe la calidad de materia prima habilitada, retorna un null.</returns> ??????????? HACER EXCEPCIÓN
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public MateriaPrimaCalidad GetById(Guid id)
        {
            try
            {
                MateriaPrimaCalidad materiast = new MateriaPrimaCalidad();

                using (SqlDataReader dr = SqlHelper.ExecuteReader(SelectOneStatement, System.Data.CommandType.StoredProcedure,
                    new SqlParameter("@IdMateriaPrimaCalidad", id)))
                {
                    while (dr.Read())
                    {
                        object[] campos = new object[dr.FieldCount];
                        dr.GetSqlValues(campos);

                        //Usamos el adaptador para HIDRATAR el objeto MateriaPrimaCalidad
                        materiast = MateriaPrimaCalidadAdapter.Current.Adapt(campos);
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
        /// Trae la información de todas los calidades habilitadas asociadas a un stock de materia prima.
        /// </summary>
        /// <returns>Una lista de objetos de tipo <see cref="MateriaPrimaCalidad"/>> cargado con los datos de las calidades de materia prima encontrados. Si no existen calidades habilitadas, retorna un null.</returns>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID del stock de materia prima.</param>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public List<MateriaPrimaCalidad> GetListByIdStockMP(Guid id)
        {
            try
            {
                List<MateriaPrimaCalidad> materiasst = new List<MateriaPrimaCalidad>();

                using (SqlDataReader dr = SqlHelper.ExecuteReader(SelectByIdStockMPStatement, System.Data.CommandType.StoredProcedure,
                    new SqlParameter("@IdStockMP", id)))
                {
                    while (dr.Read())
                    {
                        object[] campos = new object[dr.FieldCount];
                        dr.GetSqlValues(campos);

                        //Usamos el adaptador para HIDRATAR el objeto MateriaPrimaCalidad
                        materiasst.Add(MateriaPrimaCalidadAdapter.Current.Adapt(campos));
                    }

                }

                return materiasst;
            }
            catch (Exception ex)
            {
                //ex.HandleException();
                //ExceptionService.Current.HandleException(new DALException(ex));
                throw;
            }
        }

        /// <summary>
        /// Trae la información de todas las calidades de materia prima, independientemente de su estado de habilitación.
        /// </summary>
        /// <returns>Una lista de objetos de tipo <see cref="MateriaPrimaCalidad"/>> cargado con los datos de las calidades de materia prima. Si no existen calidades, retorna un null.</returns>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public List<MateriaPrimaCalidad> GetAllIncludingDisabled()
        {
            try
            {
                List<MateriaPrimaCalidad> materiasst = new List<MateriaPrimaCalidad>();

                using (SqlDataReader dr = SqlHelper.ExecuteReader(SelectAllStatement, System.Data.CommandType.StoredProcedure,
                    new SqlParameter("@IncluirDeshabilitados", true)))
                {
                    while (dr.Read())
                    {
                        object[] campos = new object[dr.FieldCount];
                        dr.GetSqlValues(campos);

                        //Usamos el adaptador para HIDRATAR el objeto MateriaPrimaCalidad
                        materiasst.Add(MateriaPrimaCalidadAdapter.Current.Adapt(campos));
                    }

                }

                return materiasst;
            }
            catch (Exception ex)
            {
                //ex.HandleException();
                //ExceptionService.Current.HandleException(new DALException(ex));
                throw;
            }
        }

        /// <summary>
        /// Trae la información completa de una calidad de materia prima, independientemente de su estado de habilitación.
        /// </summary>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID de la calidad de materia prima.</param>
        /// <returns>Un objeto de tipo <see cref="MateriaPrimaCalidad"/>> cargado con sus respectivos datos. Si no existe la calidad de materia prima, retorna un null.</returns> ??????????? HACER EXCEPCIÓN
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public MateriaPrimaCalidad GetByIdIncludingDisabled(Guid id)
        {
            try
            {
                MateriaPrimaCalidad materiast = new MateriaPrimaCalidad();

                SqlParameter[] parametros = new SqlParameter[2];
                parametros[0] = new SqlParameter("@IdMateriaPrimaCalidad", id);
                parametros[1] = new SqlParameter("@IncluirDeshabilitados", true);

                using (SqlDataReader dr = SqlHelper.ExecuteReader(SelectOneStatement, System.Data.CommandType.StoredProcedure,
                    parametros))
                {
                    while (dr.Read())
                    {
                        object[] campos = new object[dr.FieldCount];
                        dr.GetSqlValues(campos);

                        //Usamos el adaptador para HIDRATAR el objeto MateriaPrimaCalidad
                        materiast = MateriaPrimaCalidadAdapter.Current.Adapt(campos);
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
        /// Trae la información de todas los calidades, independientemente de su estado de habilitación, asociadas a un stock de materia prima.
        /// </summary>
        /// <returns>Una lista de objetos de tipo <see cref="MateriaPrimaCalidad"/>> cargado con los datos de las calidades de materia prima encontrados. Si no existen calidades, retorna un null.</returns>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID del stock de materia prima.</param>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public List<MateriaPrimaCalidad> GetListByIdStockMPIncludingDisabled(Guid id)
        {
            try
            {
                List<MateriaPrimaCalidad> materiasst = new List<MateriaPrimaCalidad>();

                SqlParameter[] parametros = new SqlParameter[2];
                parametros[0] = new SqlParameter("@IdStockMP", id);
                parametros[1] = new SqlParameter("@IncluirDeshabilitados", true);

                using (SqlDataReader dr = SqlHelper.ExecuteReader(SelectByIdStockMPStatement, System.Data.CommandType.StoredProcedure,
                    parametros))
                {
                    while (dr.Read())
                    {
                        object[] campos = new object[dr.FieldCount];
                        dr.GetSqlValues(campos);

                        //Usamos el adaptador para HIDRATAR el objeto MateriaPrimaCalidad
                        materiasst.Add(MateriaPrimaCalidadAdapter.Current.Adapt(campos));
                    }

                }

                return materiasst;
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
