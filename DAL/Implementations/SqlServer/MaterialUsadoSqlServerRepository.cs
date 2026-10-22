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
    /// Esta clase provee los métodos necesarios para gestionar la información de los materiales usados en SQL Server mediante stored procedures.
    /// </summary>
    internal sealed class MaterialUsadoSqlServerRepository : IMaterialUsadoRepository
    {
        #region Singleton
        /// <summary>
        /// Instancia única del repositorio.
        /// </summary>
        /// <remarks>
        /// Implementa el patrón de diseño Singleton para garantizar que exista una única instancia de <see cref="MaterialUsadoSqlServerRepository"/> durante todo el ciclo de vida de la aplicación.
        /// </remarks>
        private readonly static MaterialUsadoSqlServerRepository _instance = new MaterialUsadoSqlServerRepository();

        /// <summary>
        /// Obtiene la instancia única del repositorio de materiales usados en la fabricación de productos finales.
        /// </summary>
        public static MaterialUsadoSqlServerRepository Current
        {
            get
            {
                return _instance;
            }
        }

        /// <summary>
        /// Constructor privado para evitar la creación de instancias externas.
        /// </summary>
        private MaterialUsadoSqlServerRepository()
        {
            //Implent here the initialization of your singleton
        }
        #endregion


        #region Statements
        // Nombres de los stored procedures utilizados por este repositorio.
        // Cada propiedad retorna el nombre exacto del stored procedure en la base de datos SQL correspondiente a cada operación.
        private string InsertStatement
        {
            get => "MaterialUsadoInsert";
        }

        private string AsignarProductoFinalStatement
        {
            get => "MaterialUsadoAsignarProductoFinal";
        }

        private string UpdateStatement
        {
            get => "MaterialUsadoUpdate";
        }

        private string DisableStatement
        {
            get => "MaterialUsadoDisable";
        }

        private string DisableByIdMateriaPrimaStatement
        {
            get => "MaterialUsadoDisableByIdMateriaPrima";
        }

        private string DisableByIdProductoFinalStatement
        {
            get => "MaterialUsadoDisableByIdProductoFinal";
        }

        private string EnableStatement
        {
            get => "MaterialUsadoEnable";
        }

        private string EnableByIdMateriaPrimaStatement
        {
            get => "MaterialUsadoEnableByIdMateriaPrima";
        }

        private string EnableByIdProductoFinalStatement
        {
            get => "MaterialUsadoEnableByIdProductoFinal";
        }

        private string SelectOneStatement
        {
            get => "MaterialUsadoSelect";
        }

        private string SelectAllStatement
        {
            get => "MaterialUsadoSelectAll";
        }

        private string SelectByIdMateriaPrimaStatement
        {
            get => "MaterialUsadoSelectByIdMateriaPrima";
        }

        private string SelectByIdProductoFinalStatement
        {
            get => "MaterialUsadoSelectByIdProductoFinal";
        }
        #endregion

        /// <summary>
        /// Inserta un nuevo material usado.
        /// </summary>
        /// <param name="obj">Objeto de tipo <see cref="MaterialUsado"/>> cargado con los datos del nuevo empleado.</param>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public void Add(MaterialUsado obj)
        {
            try
            {
                SqlParameter[] parametros = new SqlParameter[4];
                parametros[0] = new SqlParameter("@IdMaterialUsado", obj.IdMaterialUsado);
                parametros[1] = new SqlParameter("@IdProductoFinal", obj.IdProductoFinalAsignado);
                parametros[2] = new SqlParameter("@IdMateriaPrima", obj.MateriaPrima.IdMateriaPrima);
                parametros[3] = new SqlParameter("@Cantidad", obj.CantidadMP);


                SqlHelper.ExecuteNonQuery(InsertStatement, System.Data.CommandType.StoredProcedure, parametros);
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        ///// <summary>
        ///// Asigna el material usado a un producto final existente.
        ///// </summary>
        ///// <param name="idmaterialusado">Objeto de tipo <see cref="Guid"/>> cargado con el ID del material usado.</param>
        ///// <param name="idproductofinal">Objeto de tipo <see cref="Guid"/>> cargado con el ID del producto final.</param>
        ///// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        ///// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        //public void AsignarProductoFinal(Guid idmaterialusado, Guid idproductofinal)
        //{
        //    try
        //    {
        //        SqlParameter[] parametros = new SqlParameter[2];
        //        parametros[0] = new SqlParameter("@IdMaterialUsado", idmaterialusado);
        //        parametros[1] = new SqlParameter("@IdProductoFinal", idproductofinal);

        //        SqlHelper.ExecuteNonQuery(AsignarProductoFinalStatement, System.Data.CommandType.StoredProcedure, parametros);
        //    }
        //    catch (Exception ex)
        //    {

        //        throw;
        //    }
        //}

        /// <summary>
        /// Actualiza los datos de un material usado existente.
        /// </summary>
        /// <param name="obj">Objeto de tipo <see cref="MaterialUsado"/>> cargado con los nuevos datos del material usado.</param>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public void Update(MaterialUsado obj)
        {
            try
            {
                SqlParameter[] parametros = new SqlParameter[4];
                parametros[0] = new SqlParameter("@IdMaterialUsado", obj.IdMaterialUsado);
                parametros[1] = new SqlParameter("@IdProductoFinal", obj.IdProductoFinalAsignado);
                parametros[2] = new SqlParameter("@IdMateriaPrima", obj.MateriaPrima.IdMateriaPrima);
                parametros[3] = new SqlParameter("@Cantidad", obj.CantidadMP);

                SqlHelper.ExecuteNonQuery(UpdateStatement, System.Data.CommandType.StoredProcedure, parametros);
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        /// <summary>
        /// Deshabilita un material usado habilitado.
        /// </summary>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID del material usado habilitado.</param>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public void Disable(Guid id)
        {
            try
            {
                SqlParameter[] parametros = new SqlParameter[1];
                parametros[0] = new SqlParameter("@IdMaterialUsado", id);

                SqlHelper.ExecuteNonQuery(DisableStatement, System.Data.CommandType.StoredProcedure, parametros);
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        /// <summary>
        /// Deshabilita todos los materiales usados habilitados asociados a un producto final.
        /// </summary>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID del producto final.</param>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public void DisableByIdProductoFinal(Guid id)
        {
            try
            {
                SqlParameter[] parametros = new SqlParameter[1];
                parametros[0] = new SqlParameter("@IdProductoFinal", id);

                SqlHelper.ExecuteNonQuery(DisableByIdProductoFinalStatement, System.Data.CommandType.StoredProcedure, parametros);
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        /// <summary>
        /// Habilita un material usado deshabilitado.
        /// </summary>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID del material usado deshabilitado.</param>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public void Enable(Guid id)
        {
            try
            {
                SqlParameter[] parametros = new SqlParameter[1];
                parametros[0] = new SqlParameter("@IdMaterialUsado", id);

                SqlHelper.ExecuteNonQuery(EnableStatement, System.Data.CommandType.StoredProcedure, parametros);
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        /// <summary>
        /// Habilita todos los materiales usados deshabilitados asociados a un producto final.
        /// </summary>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID del producto final.</param>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public void EnableByIdProductoFinal(Guid id)
        {
            try
            {
                SqlParameter[] parametros = new SqlParameter[1];
                parametros[0] = new SqlParameter("@IdProductoFinal", id);

                SqlHelper.ExecuteNonQuery(EnableByIdProductoFinalStatement, System.Data.CommandType.StoredProcedure, parametros);
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        /// <summary>
        /// Trae la información de todos los materiales usados habilitados.
        /// </summary>
        /// <returns>Una lista de objetos de tipo <see cref="MaterialUsado"/>> cargado con los datos de los materiales usados encontrados. Si no existen materiales usados habilitados, retorna un null.</returns>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public List<MaterialUsado> GetAll()
        {
            try
            {
                List<MaterialUsado> materialesusados = null;

                using (SqlDataReader dr = SqlHelper.ExecuteReader(SelectAllStatement, System.Data.CommandType.StoredProcedure,
                    new SqlParameter[] { }))
                {
                    while (dr.Read())
                    {
                        object[] campos = new object[dr.FieldCount];
                        dr.GetSqlValues(campos);

                        //Usamos el adaptador para HIDRATAR el objeto MaterialUsado
                        materialesusados.Add(MaterialUsadoAdapter.Current.Adapt(campos));
                    }

                }

                return materialesusados;
            }
            catch (Exception ex)
            {
                //ex.HandleException();
                //ExceptionService.Current.HandleException(new DALException(ex));
                throw;
            }
        }

        /// <summary>
        /// Trae la información completa de un material usado habilitado.
        /// </summary>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID del material usado habilitado.</param>
        /// <returns>Un objeto de tipo <see cref="MaterialUsado"/>> cargado con sus respectivos datos. Si no existe el material usado habilitado, retorna un null.</returns> ??????????? HACER EXCEPCIÓN
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public MaterialUsado GetById(Guid id)
        {
            try
            {
                MaterialUsado materialusado = null;

                using (SqlDataReader dr = SqlHelper.ExecuteReader(SelectOneStatement, System.Data.CommandType.StoredProcedure,
                    new SqlParameter("@IdMaterialUsado", id)))
                {
                    if (dr.Read())
                    {
                        object[] campos = new object[dr.FieldCount];
                        dr.GetSqlValues(campos);

                        //Usamos el adaptador para HIDRATAR el objeto MaterialUsado
                        materialusado = MaterialUsadoAdapter.Current.Adapt(campos);
                    }

                }

                return materialusado;
            }
            catch (Exception ex)
            {
                //ex.HandleException();
                //ExceptionService.Current.HandleException(new DALException(ex));
                throw;
            }
        }

        /// <summary>
        /// Trae la información de todos los materiales usados habilitados asociados a una materia prima.
        /// </summary>
        /// <returns>Una lista de objetos de tipo <see cref="MaterialUsado"/>> cargado con los materiales usados encontrados. Si no existen materiales usados habilitados, retorna un null.</returns>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID de la materia prima habilitado.</param>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public List<MaterialUsado> GetListByIdMateriaPrima(Guid id)
        {
            try
            {
                List<MaterialUsado> materialesusados = null;

                using (SqlDataReader dr = SqlHelper.ExecuteReader(SelectByIdMateriaPrimaStatement, System.Data.CommandType.StoredProcedure,
                    new SqlParameter("@IdMateriaPrima", id)))
                {
                    while (dr.Read())
                    {
                        object[] campos = new object[dr.FieldCount];
                        dr.GetSqlValues(campos);

                        //Usamos el adaptador para HIDRATAR el objeto MaterialUsado
                        materialesusados.Add(MaterialUsadoAdapter.Current.Adapt(campos));
                    }

                }

                return materialesusados;
            }
            catch (Exception ex)
            {
                //ex.HandleException();
                //ExceptionService.Current.HandleException(new DALException(ex));
                throw;
            }
        }

        /// <summary>
        /// Trae la información de todos los materiales usados habilitados asociados a un producto final.
        /// </summary>
        /// <returns>Una lista de objetos de tipo <see cref="MaterialUsado"/>> cargado con los materiales usados encontrados. Si no existen materiales usados habilitados, retorna un null.</returns>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID del producto final habilitado.</param>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public List<MaterialUsado> GetListByIdProductoFinal(Guid id)
        {
            try
            {
                List<MaterialUsado> materialesusados = null;

                using (SqlDataReader dr = SqlHelper.ExecuteReader(SelectByIdProductoFinalStatement, System.Data.CommandType.StoredProcedure,
                    new SqlParameter("@IdProductoFinal", id)))
                {
                    while (dr.Read())
                    {
                        object[] campos = new object[dr.FieldCount];
                        dr.GetSqlValues(campos);

                        //Usamos el adaptador para HIDRATAR el objeto MaterialUsado
                        materialesusados.Add(MaterialUsadoAdapter.Current.Adapt(campos));
                    }

                }

                return materialesusados;
            }
            catch (Exception ex)
            {
                //ex.HandleException();
                //ExceptionService.Current.HandleException(new DALException(ex));
                throw;
            }
        }

        /// <summary>
        /// Trae la información de todos los materiales usados, independientemente de su estado de habilitación.
        /// </summary>
        /// <returns>Una lista de objetos de tipo <see cref="MaterialUsado"/>> cargado con los datos de los materiales usados encontrados. Si no existen materiales usados, retorna un null.</returns>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public List<MaterialUsado> GetAllIncludingDisabled()
        {
            try
            {
                List<MaterialUsado> materialesusados = null;

                using (SqlDataReader dr = SqlHelper.ExecuteReader(SelectAllStatement, System.Data.CommandType.StoredProcedure,
                    new SqlParameter("@IncluirDeshabilitados", true)))
                {
                    while (dr.Read())
                    {
                        object[] campos = new object[dr.FieldCount];
                        dr.GetSqlValues(campos);

                        //Usamos el adaptador para HIDRATAR el objeto MaterialUsado
                        materialesusados.Add(MaterialUsadoAdapter.Current.Adapt(campos));
                    }

                }

                return materialesusados;
            }
            catch (Exception ex)
            {
                //ex.HandleException();
                //ExceptionService.Current.HandleException(new DALException(ex));
                throw;
            }
        }

        /// <summary>
        /// Trae la información completa de un material usado, independientemente de su estado de habilitación.
        /// </summary>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID del material usado.</param>
        /// <returns>Un objeto de tipo <see cref="MaterialUsado"/>> cargado con sus respectivos datos. Si no existe el material usado, retorna un null.</returns> ??????????? HACER EXCEPCIÓN
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public MaterialUsado GetByIdIncludingDisabled(Guid id)
        {
            try
            {
                MaterialUsado materialusado = null;

                SqlParameter[] parametros = new SqlParameter[2];
                parametros[0] = new SqlParameter("@IdMaterialUsado", id);
                parametros[1] = new SqlParameter("@IncluirDeshabilitados", true);

                using (SqlDataReader dr = SqlHelper.ExecuteReader(SelectOneStatement, System.Data.CommandType.StoredProcedure,
                    parametros))
                {
                    if (dr.Read())
                    {
                        object[] campos = new object[dr.FieldCount];
                        dr.GetSqlValues(campos);

                        //Usamos el adaptador para HIDRATAR el objeto MaterialUsado
                        materialusado = MaterialUsadoAdapter.Current.Adapt(campos);
                    }

                }

                return materialusado;
            }
            catch (Exception ex)
            {
                //ex.HandleException();
                //ExceptionService.Current.HandleException(new DALException(ex));
                throw;
            }
        }

        /// <summary>
        /// Trae la información de todos los materiales usados, independientemente de su estado de habilitación, asociados a una materia prima.
        /// </summary>
        /// <returns>Una lista de objetos de tipo <see cref="MaterialUsado"/>> cargado con los materiales usados encontrados. Si no existen materiales usados, retorna un null.</returns>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID de la materia prima.</param>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public List<MaterialUsado> GetListByIdMateriaPrimaIncludingDisabled(Guid id)
        {
            try
            {
                List<MaterialUsado> materialesusados = null;

                SqlParameter[] parametros = new SqlParameter[2];
                parametros[0] = new SqlParameter("@IdMateriaPrima", id);
                parametros[1] = new SqlParameter("@IncluirDeshabilitados", true);

                using (SqlDataReader dr = SqlHelper.ExecuteReader(SelectByIdMateriaPrimaStatement, System.Data.CommandType.StoredProcedure,
                    parametros))
                {
                    while (dr.Read())
                    {
                        object[] campos = new object[dr.FieldCount];
                        dr.GetSqlValues(campos);

                        //Usamos el adaptador para HIDRATAR el objeto MaterialUsado
                        materialesusados.Add(MaterialUsadoAdapter.Current.Adapt(campos));
                    }

                }

                return materialesusados;
            }
            catch (Exception ex)
            {
                //ex.HandleException();
                //ExceptionService.Current.HandleException(new DALException(ex));
                throw;
            }
        }

        /// <summary>
        /// Trae la información de todos los materiales usados, independientemente de su estado de habilitación, asociados a un producto final.
        /// </summary>
        /// <returns>Una lista de objetos de tipo <see cref="MaterialUsado"/>> cargado con los materiales usados encontrados. Si no existen materiales usados, retorna un null.</returns>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID del producto final.</param>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public List<MaterialUsado> GetListByIdProductoFinalIncludingDisabled(Guid id)
        {
            try
            {
                List<MaterialUsado> materialesusados = null;

                SqlParameter[] parametros = new SqlParameter[2];
                parametros[0] = new SqlParameter("@IdProductoFinal", id);
                parametros[1] = new SqlParameter("@IncluirDeshabilitados", true);

                using (SqlDataReader dr = SqlHelper.ExecuteReader(SelectByIdProductoFinalStatement, System.Data.CommandType.StoredProcedure,
                    parametros))
                {
                    while (dr.Read())
                    {
                        object[] campos = new object[dr.FieldCount];
                        dr.GetSqlValues(campos);

                        //Usamos el adaptador para HIDRATAR el objeto MaterialUsado
                        materialesusados.Add(MaterialUsadoAdapter.Current.Adapt(campos));
                    }

                }

                return materialesusados;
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
