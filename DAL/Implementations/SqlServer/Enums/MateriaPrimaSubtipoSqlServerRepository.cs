using DAL.Implementations.SqlServer.Adapters.EnumAdapters;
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
    /// Esta clase provee los métodos necesarios para gestionar la información de los subtipos de materia prima en SQL Server mediante stored procedures.
    /// </summary>
    public sealed class MateriaPrimaSubtipoSqlServerRepository : IMateriaPrimaSubtipoRepository
    {
        #region Singleton
        /// <summary>
        /// Instancia única del repositorio.
        /// </summary>
        /// <remarks>
        /// Implementa el patrón de diseño Singleton para garantizar que exista una única instancia de <see cref="MateriaPrimaSubtipoSqlServerRepository"/> durante todo el ciclo de vida de la aplicación.
        /// </remarks>
        private readonly static MateriaPrimaSubtipoSqlServerRepository _instance = new MateriaPrimaSubtipoSqlServerRepository();

        /// <summary>
        /// Obtiene la instancia única del repositorio de los subtipos de materia prima.
        /// </summary>
        public static MateriaPrimaSubtipoSqlServerRepository Current
        {
            get
            {
                return _instance;
            }
        }

        /// <summary>
        /// Constructor privado para evitar la creación de instancias externas.
        /// </summary>
        private MateriaPrimaSubtipoSqlServerRepository()
        {
            //Implent here the initialization of your singleton
        }
        #endregion


        #region Statements
        // Nombres de los stored procedures utilizados por este repositorio.
        // Cada propiedad retorna el nombre exacto del stored procedure en la base de datos SQL correspondiente a cada operación.

        private string InsertStatement
        {
            get => "MateriaPrimaSubtipoInsert";
        }

        private string UpdateStatement
        {
            get => "MateriaPrimaSubtipoUpdate";
        }

        private string DisableStatement
        {
            get => "MateriaPrimaSubtipoDisable";
        }

        private string DisableByIdMateriaPrimaTipoStatement
        {
            get => "MateriaPrimaSubtipoDisableByIdMateriaPrimaTipo";
        }

        private string EnableStatement
        {
            get => "MateriaPrimaSubtipoEnable";
        }

        private string EnableByIdMateriaPrimaTipoStatement
        {
            get => "MateriaPrimaSubtipoEnableByIdMateriaPrimaTipo";
        }

        private string SelectOneStatement
        {
            get => "MateriaPrimaSubtipoSelect";
        }

        private string SelectAllStatement
        {
            get => "MateriaPrimaSubtipoSelectAll";
        }

        private string SelectByIdMateriaPrimaTipoStatement
        {
            get => "MateriaPrimaSubtipoSelectByIdMateriaPrimaTipo";
        }
        #endregion

        /// <summary>
        /// Inserta un nuevo subtipo de materia prima.
        /// </summary>
        /// <param name="obj">Objeto de tipo <see cref="MateriaPrimaSubtipo"/>> cargado con los datos del nuevo subtipo de materia prima.</param>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public void Add(MateriaPrimaSubtipo obj)
        {
            try
            {
                SqlParameter[] parametros = new SqlParameter[4];
                parametros[0] = new SqlParameter("@IdMateriaPrimaSubtipo", obj.IdMateriaPrimaSubtipo);
                parametros[1] = new SqlParameter("@IdMateriaPrimaTipo", obj.MPTipo.IdMateriaPrimaTipo);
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
        /// Actualiza los datos de un subtipo de materia prima existente.
        /// </summary>
        /// <param name="obj">Objeto de tipo <see cref="MateriaPrimaSubtipo"/>> cargado con los nuevos datos del subtipo de materia prima.</param>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public void Update(MateriaPrimaSubtipo obj)
        {
            try
            {
                SqlParameter[] parametros = new SqlParameter[3];
                parametros[0] = new SqlParameter("@IdMateriaPrimaSubtipo", obj.IdMateriaPrimaSubtipo);
                parametros[1] = new SqlParameter("@IdMateriaPrimaTipo", obj.MPTipo.IdMateriaPrimaTipo);
                parametros[2] = new SqlParameter("@Descripcion", obj.Descripcion);

                SqlHelper.ExecuteNonQuery(UpdateStatement, System.Data.CommandType.StoredProcedure, parametros);
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        /// <summary>
        /// Deshabilita un subtipo de materia prima habilitado.
        /// </summary>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID del subtipo de materia prima .</param>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public void Disable(Guid id)
        {
            try
            {
                SqlParameter[] parametros = new SqlParameter[1];
                parametros[0] = new SqlParameter("@IdMateriaPrimaSubtipo", id);

                SqlHelper.ExecuteNonQuery(DisableStatement, System.Data.CommandType.StoredProcedure, parametros);
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        /// <summary>
        /// Deshabilita todos los subtipos habilitados asociados a un tipo de materia prima.
        /// </summary>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID de la tipo de materia prima.</param>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public void DisableByIdMateriaPrimaTipo(Guid id)
        {
            try
            {
                SqlParameter[] parametros = new SqlParameter[1];
                parametros[0] = new SqlParameter("@IdMateriaPrimaTipo", id);

                SqlHelper.ExecuteNonQuery(DisableByIdMateriaPrimaTipoStatement, System.Data.CommandType.StoredProcedure, parametros);
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        /// <summary>
        /// habilita un subtipo de materia prima deshabilitado.
        /// </summary>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID del subtipo de materia prima deshabilitado.</param>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public void Enable(Guid id)
        {
            try
            {
                SqlParameter[] parametros = new SqlParameter[1];
                parametros[0] = new SqlParameter("@IdMateriaPrimaSubtipo", id);

                SqlHelper.ExecuteNonQuery(EnableStatement, System.Data.CommandType.StoredProcedure, parametros);
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        /// <summary>
        /// Habilita todos los subtipos deshabilitados asociados a un tipo de materia prima.
        /// </summary>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID del tipo de materia prima.</param>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public void EnableByIdMateriaPrimaTipo(Guid id)
        {
            try
            {
                SqlParameter[] parametros = new SqlParameter[1];
                parametros[0] = new SqlParameter("@IdMateriaPrimaTipo", id);

                SqlHelper.ExecuteNonQuery(EnableByIdMateriaPrimaTipoStatement, System.Data.CommandType.StoredProcedure, parametros);
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        /// <summary>
        /// Trae la información de todos los subtipos de materia prima habilitados.
        /// </summary>
        /// <returns>Una lista de objetos de tipo <see cref="MateriaPrimaSubtipo"/>> cargado con los datos de los subtipos de materia prima encontrados. Si no existen subtipos, retorna un null.</returns>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public List<MateriaPrimaSubtipo> GetAll()
        {
            try
            {
                List<MateriaPrimaSubtipo> materiasst = new List<MateriaPrimaSubtipo>();

                using (SqlDataReader dr = SqlHelper.ExecuteReader(SelectAllStatement, System.Data.CommandType.StoredProcedure,
                    new SqlParameter[] { }))
                {
                    while (dr.Read())
                    {
                        object[] campos = new object[dr.FieldCount];
                        dr.GetSqlValues(campos);

                        //Usamos el adaptador para HIDRATAR el objeto MateriaPrimaSubtipo
                        materiasst.Add(MateriaPrimaSubtipoAdapter.Current.Adapt(campos));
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
        /// Trae la información completa de un subtipo de materia prima habilitado.
        /// </summary>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID del subtipo de materia prima habilitado.</param>
        /// <returns>Un objeto de tipo <see cref="MateriaPrimaSubtipo"/>> cargado con sus respectivos datos. Si no existe el subtipo de materia prima habilitado, retorna un null.</returns> ??????????? HACER EXCEPCIÓN
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public MateriaPrimaSubtipo GetById(Guid id)
        {
            try
            {
                MateriaPrimaSubtipo materiast = new MateriaPrimaSubtipo();

                using (SqlDataReader dr = SqlHelper.ExecuteReader(SelectOneStatement, System.Data.CommandType.StoredProcedure,
                    new SqlParameter("@IdMateriaPrimaSubtipo", id)))
                {
                    while (dr.Read())
                    {
                        object[] campos = new object[dr.FieldCount];
                        dr.GetSqlValues(campos);

                        //Usamos el adaptador para HIDRATAR el objeto MateriaPrimaSubtipo
                        materiast = MateriaPrimaSubtipoAdapter.Current.Adapt(campos);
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
        /// Trae la información de subtipos de materia prima asociados a un tipo de materia prima.
        /// </summary>
        /// <returns>Una lista de objetos de tipo <see cref="MateriaPrimaSubtipo"/>> cargado con los datos de los subtipos de materia prima encontrados. Si no existen subtipos habilitados, retorna un null.</returns>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID del tipo de materia prima.</param>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public List<MateriaPrimaSubtipo> GetListByIdMateriaPrimaTipo(Guid id)
        {
            try
            {
                List<MateriaPrimaSubtipo> materiasst = new List<MateriaPrimaSubtipo>();

                using (SqlDataReader dr = SqlHelper.ExecuteReader(SelectByIdMateriaPrimaTipoStatement, System.Data.CommandType.StoredProcedure,
                    new SqlParameter("@IdMateriaPrimaTipo", id)))
                {
                    while (dr.Read())
                    {
                        object[] campos = new object[dr.FieldCount];
                        dr.GetSqlValues(campos);

                        //Usamos el adaptador para HIDRATAR el objeto Sucursal
                        materiasst.Add(MateriaPrimaSubtipoAdapter.Current.Adapt(campos));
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
        /// Trae la información de todos los subtipos de materia prima, independientemente de su estado de habilitación.
        /// </summary>
        /// <returns>Una lista de objetos de tipo <see cref="MateriaPrimaSubtipo"/>> cargado con los datos de los subtipos de materia prima encontrados. Si no existen subtipos, retorna un null.</returns>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public List<MateriaPrimaSubtipo> GetAllIncludingDisabled()
        {
            try
            {
                List<MateriaPrimaSubtipo> materiasst = new List<MateriaPrimaSubtipo>();

                using (SqlDataReader dr = SqlHelper.ExecuteReader(SelectAllStatement, System.Data.CommandType.StoredProcedure,
                    new SqlParameter("@IncluirDeshabilitados", true)))
                {
                    while (dr.Read())
                    {
                        object[] campos = new object[dr.FieldCount];
                        dr.GetSqlValues(campos);

                        //Usamos el adaptador para HIDRATAR el objeto MateriaPrimaSubtipo
                        materiasst.Add(MateriaPrimaSubtipoAdapter.Current.Adapt(campos));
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
        /// Trae la información completa de un subtipo de materia prima, independientemente de su estado de habilitación.
        /// </summary>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID del subtipo de materia prima.</param>
        /// <returns>Un objeto de tipo <see cref="MateriaPrimaSubtipo"/>> cargado con sus respectivos datos. Si no existe el subtipo de materia prima, retorna un null.</returns> ??????????? HACER EXCEPCIÓN
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public MateriaPrimaSubtipo GetByIdIncludingDisabled(Guid id)
        {
            try
            {
                MateriaPrimaSubtipo materiast = new MateriaPrimaSubtipo();

                SqlParameter[] parametros = new SqlParameter[2];
                parametros[0] = new SqlParameter("@IdMateriaPrimaSubtipo", id);
                parametros[1] = new SqlParameter("@IncluirDeshabilitados", true);

                using (SqlDataReader dr = SqlHelper.ExecuteReader(SelectOneStatement, System.Data.CommandType.StoredProcedure,
                    parametros))
                {
                    while (dr.Read())
                    {
                        object[] campos = new object[dr.FieldCount];
                        dr.GetSqlValues(campos);

                        //Usamos el adaptador para HIDRATAR el objeto MateriaPrimaSubtipo
                        materiast = MateriaPrimaSubtipoAdapter.Current.Adapt(campos);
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
        /// Trae la información de todos los subtipos, independientemente de su estado de habilitación, asociados a un tipo de materia prima.
        /// </summary>
        /// <returns>Una lista de objetos de tipo <see cref="MateriaPrimaSubtipo"/>> cargado con los datos de los subtipos de materia prima encontrados. Si no existen subtipos, retorna un null.</returns>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID del tipo de materia prima.</param>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public List<MateriaPrimaSubtipo> GetListByIdMateriaPrimaTipoIncludingDisabled(Guid id)
        {
            try
            {
                List<MateriaPrimaSubtipo> materiasst = new List<MateriaPrimaSubtipo>();

                SqlParameter[] parametros = new SqlParameter[2];
                parametros[0] = new SqlParameter("@IdMateriaPrimaTipo", id);
                parametros[1] = new SqlParameter("@IncluirDeshabilitados", true);

                using (SqlDataReader dr = SqlHelper.ExecuteReader(SelectByIdMateriaPrimaTipoStatement, System.Data.CommandType.StoredProcedure,
                    parametros))
                {
                    while (dr.Read())
                    {
                        object[] campos = new object[dr.FieldCount];
                        dr.GetSqlValues(campos);

                        //Usamos el adaptador para HIDRATAR el objeto Sucursal
                        materiasst.Add(MateriaPrimaSubtipoAdapter.Current.Adapt(campos));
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
