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
    /// Esta clase provee los métodos necesarios para gestionar la información de los subtipos de producto final en SQL Server mediante stored procedures.
    /// </summary>
    public sealed class ProductoFinalSubtipoSqlServerRepository : IProductoFinalSubtipoRepository
    {
        #region Singleton
        /// <summary>
        /// Instancia única del repositorio.
        /// </summary>
        /// <remarks>
        /// Implementa el patrón de diseño Singleton para garantizar que exista una única instancia de <see cref="ProductoFinalSubtipoSqlServerRepository"/> durante todo el ciclo de vida de la aplicación.
        /// </remarks>
        private readonly static ProductoFinalSubtipoSqlServerRepository _instance = new ProductoFinalSubtipoSqlServerRepository();

        /// <summary>
        /// Obtiene la instancia única del repositorio de los subtipos de producto final.
        /// </summary>
        public static ProductoFinalSubtipoSqlServerRepository Current
        {
            get
            {
                return _instance;
            }
        }

        /// <summary>
        /// Constructor privado para evitar la creación de instancias externas.
        /// </summary>
        private ProductoFinalSubtipoSqlServerRepository()
        {
            //Implent here the initialization of your singleton
        }
        #endregion


        #region Statements
        // Nombres de los stored procedures utilizados por este repositorio.
        // Cada propiedad retorna el nombre exacto del stored procedure en la base de datos SQL correspondiente a cada operación.

        private string InsertStatement
        {
            get => "ProductoFinalSubtipoInsert";
        }

        private string UpdateStatement
        {
            get => "ProductoFinalSubtipoUpdate";
        }

        private string DisableStatement
        {
            get => "ProductoFinalSubtipoDisable";
        }

        private string DisableByIdProductoFinalTipoStatement
        {
            get => "ProductoFinalSubtipoDisableByIdProductoFinalTipo";
        }

        private string EnableStatement
        {
            get => "ProductoFinalSubtipoEnable";
        }

        private string EnableByIdProductoFinalTipoStatement
        {
            get => "ProductoFinalSubtipoEnableByIdProductoFinalTipo";
        }

        private string SelectOneStatement
        {
            get => "ProductoFinalSubtipoSelect";
        }

        private string SelectAllStatement
        {
            get => "ProductoFinalSubtipoSelectAll";
        }

        private string SelectByIdProductoFinalTipoStatement
        {
            get => "ProductoFinalSubtipoSelectByIdProductoFinalTipo";
        }
        #endregion

        /// <summary>
        /// Inserta un nuevo subtipo de producto final.
        /// </summary>
        /// <param name="obj">Objeto de tipo <see cref="ProductoFinalSubtipo"/>> cargado con los datos del nuevo subtipo de producto final.</param>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public void Add(ProductoFinalSubtipo obj)
        {
            try
            {
                SqlParameter[] parametros = new SqlParameter[3];
                parametros[0] = new SqlParameter("@IdProductoFinalSubtipo", obj.IdProductoFinalSubtipo);
                parametros[1] = new SqlParameter("@IdProductoFinalTipo", obj.PFTipo.IdProductoFinalTipo);
                parametros[2] = new SqlParameter("@Descripcion", obj.Descripcion);

                SqlHelper.ExecuteNonQuery(InsertStatement, System.Data.CommandType.StoredProcedure, parametros);
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        /// <summary>
        /// Actualiza los datos de un subtipo de producto final existente.
        /// </summary>
        /// <param name="obj">Objeto de tipo <see cref="ProductoFinalSubtipo"/>> cargado con los nuevos datos del subtipo de producto final.</param>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public void Update(ProductoFinalSubtipo obj)
        {
            try
            {
                SqlParameter[] parametros = new SqlParameter[3];
                parametros[0] = new SqlParameter("@IdProductoFinalSubtipo", obj.IdProductoFinalSubtipo);
                parametros[1] = new SqlParameter("@IdProductoFinalTipo", obj.PFTipo.IdProductoFinalTipo);
                parametros[2] = new SqlParameter("@Descripcion", obj.Descripcion);

                SqlHelper.ExecuteNonQuery(UpdateStatement, System.Data.CommandType.StoredProcedure, parametros);
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        /// <summary>
        /// Deshabilita un subtipo de producto final habilitado.
        /// </summary>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID del subtipo de producto final habilitado.</param>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public void Disable(Guid id)
        {
            try
            {
                SqlParameter[] parametros = new SqlParameter[1];
                parametros[0] = new SqlParameter("@IdProductoFinalSubtipo", id);

                SqlHelper.ExecuteNonQuery(DisableStatement, System.Data.CommandType.StoredProcedure, parametros);
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        /// <summary>
        /// Deshabilita todos los subtipos habilitados asociados a un tipo de producto final.
        /// </summary>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID del tipo de producto final.</param>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public void DisableByIdProductoFinalTipo(Guid id)
        {
            try
            {
                SqlParameter[] parametros = new SqlParameter[1];
                parametros[0] = new SqlParameter("@IdProductoFinalTipo", id);

                SqlHelper.ExecuteNonQuery(DisableByIdProductoFinalTipoStatement, System.Data.CommandType.StoredProcedure, parametros);
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        /// <summary>
        /// Habilita un subtipo de producto final deshabilitado.
        /// </summary>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID del subtipo de producto final deshabilitado.</param>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public void Enable(Guid id)
        {
            try
            {
                SqlParameter[] parametros = new SqlParameter[1];
                parametros[0] = new SqlParameter("@IdProductoFinalSubtipo", id);

                SqlHelper.ExecuteNonQuery(EnableStatement, System.Data.CommandType.StoredProcedure, parametros);
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        /// <summary>
        /// Habilita todos los subtipos deshabilitados asociados a un tipo de producto final.
        /// </summary>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID del tipo de producto final.</param>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public void EnableByIdProductoFinalTipo(Guid id)
        {
            try
            {
                SqlParameter[] parametros = new SqlParameter[1];
                parametros[0] = new SqlParameter("@IdProductoFinalTipo", id);

                SqlHelper.ExecuteNonQuery(EnableByIdProductoFinalTipoStatement, System.Data.CommandType.StoredProcedure, parametros);
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        /// <summary>
        /// Trae la información de todos los subtipos de producto final habilitados.
        /// </summary>
        /// <returns>Una lista de objetos de tipo <see cref="ProductoFinalSubtipo"/>> cargado con los datos de los subtipos de producto final encontrados. Si no existen subtipos habilitadas, retorna un null.</returns>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public List<ProductoFinalSubtipo> GetAll()
        {
            try
            {
                List<ProductoFinalSubtipo> productosst = new List<ProductoFinalSubtipo>();

                using (SqlDataReader dr = SqlHelper.ExecuteReader(SelectAllStatement, System.Data.CommandType.StoredProcedure,
                    new SqlParameter[] { }))
                {
                    while (dr.Read())
                    {
                        object[] campos = new object[dr.FieldCount];
                        dr.GetSqlValues(campos);

                        //Usamos el adaptador para HIDRATAR el objeto ProductoFinalSubtipo
                        productosst.Add(ProductoFinalSubtipoAdapter.Current.Adapt(campos));
                    }

                }

                return productosst;
            }
            catch (Exception ex)
            {
                //ex.HandleException();
                //ExceptionService.Current.HandleException(new DALException(ex));
                throw;
            }
        }

        /// <summary>
        /// Trae la información completa de un subtipo de producto final habilitado.
        /// </summary>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID del subtipo de producto final habilitado.</param>
        /// <returns>Un objeto de tipo <see cref="ProductoFinalSubtipo"/>> cargado con sus respectivos datos. Si no existe el subtipo de producto final habilitada, retorna un null.</returns> ??????????? HACER EXCEPCIÓN
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public ProductoFinalSubtipo GetById(Guid id)
        {
            try
            {
                ProductoFinalSubtipo productost = new ProductoFinalSubtipo();

                using (SqlDataReader dr = SqlHelper.ExecuteReader(SelectOneStatement, System.Data.CommandType.StoredProcedure,
                    new SqlParameter("@IdProductoFinalSubtipo", id)))
                {
                    while (dr.Read())
                    {
                        object[] campos = new object[dr.FieldCount];
                        dr.GetSqlValues(campos);

                        //Usamos el adaptador para HIDRATAR el objeto ProductoFinalSubtipo
                        productost = ProductoFinalSubtipoAdapter.Current.Adapt(campos);
                    }

                }

                return productost;
            }
            catch (Exception ex)
            {
                //ex.HandleException();
                //ExceptionService.Current.HandleException(new DALException(ex));
                throw;
            }
        }

        /// <summary>
        /// Trae la información de todos los subtipos habilitados asociados a un tipo de producto final.
        /// </summary>
        /// <returns>Una lista de objetos de tipo <see cref="ProductoFinalSubtipo"/>> cargado con los datos de los subtipos de producto final encontrados. Si no existen subtipos habilitadas, retorna un null.</returns>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID del tipo de producto final habilitado.</param>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public List<ProductoFinalSubtipo> GetListByIdProductoFinalTipo(Guid id)
        {
            try
            {
                List<ProductoFinalSubtipo> productosst = new List<ProductoFinalSubtipo>();

                using (SqlDataReader dr = SqlHelper.ExecuteReader(SelectByIdProductoFinalTipoStatement, System.Data.CommandType.StoredProcedure,
                    new SqlParameter("@IdProductoFinalTipo", id)))
                {
                    while (dr.Read())
                    {
                        object[] campos = new object[dr.FieldCount];
                        dr.GetSqlValues(campos);

                        //Usamos el adaptador para HIDRATAR el objeto Sucursal
                        productosst.Add(ProductoFinalSubtipoAdapter.Current.Adapt(campos));
                    }

                }

                return productosst;
            }
            catch (Exception ex)
            {
                //ex.HandleException();
                //ExceptionService.Current.HandleException(new DALException(ex));
                throw;
            }
        }

        /// <summary>
        /// Trae la información de todos los subtipos de producto final, independientemente de su estado de habilitación.
        /// </summary>
        /// <returns>Una lista de objetos de tipo <see cref="ProductoFinalSubtipo"/>> cargado con los datos de los subtipos de producto final encontrados. Si no existen subtipos, retorna un null.</returns>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public List<ProductoFinalSubtipo> GetAllIncludingDisabled()
        {
            try
            {
                List<ProductoFinalSubtipo> productosst = new List<ProductoFinalSubtipo>();

                using (SqlDataReader dr = SqlHelper.ExecuteReader(SelectAllStatement, System.Data.CommandType.StoredProcedure,
                    new SqlParameter("@IncluirDeshabilitados", true)))
                {
                    while (dr.Read())
                    {
                        object[] campos = new object[dr.FieldCount];
                        dr.GetSqlValues(campos);

                        //Usamos el adaptador para HIDRATAR el objeto ProductoFinalSubtipo
                        productosst.Add(ProductoFinalSubtipoAdapter.Current.Adapt(campos));
                    }

                }

                return productosst;
            }
            catch (Exception ex)
            {
                //ex.HandleException();
                //ExceptionService.Current.HandleException(new DALException(ex));
                throw;
            }
        }

        /// <summary>
        /// Trae la información completa de un subtipo de producto final, independientemente de su estado de habilitación.
        /// </summary>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID del subtipo de producto final.</param>
        /// <returns>Un objeto de tipo <see cref="ProductoFinalSubtipo"/>> cargado con sus respectivos datos. Si no existe el subtipo de producto final, retorna un null.</returns> ??????????? HACER EXCEPCIÓN
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public ProductoFinalSubtipo GetByIdIncludingDisabled(Guid id)
        {
            try
            {
                ProductoFinalSubtipo productost = new ProductoFinalSubtipo();

                SqlParameter[] parametros = new SqlParameter[2];
                parametros[0] = new SqlParameter("@IdProductoFinalSubtipo", id);
                parametros[1] = new SqlParameter("@IncluirDeshabilitados", true);

                using (SqlDataReader dr = SqlHelper.ExecuteReader(SelectOneStatement, System.Data.CommandType.StoredProcedure,
                    parametros))
                {
                    while (dr.Read())
                    {
                        object[] campos = new object[dr.FieldCount];
                        dr.GetSqlValues(campos);

                        //Usamos el adaptador para HIDRATAR el objeto ProductoFinalSubtipo
                        productost = ProductoFinalSubtipoAdapter.Current.Adapt(campos);
                    }

                }

                return productost;
            }
            catch (Exception ex)
            {
                //ex.HandleException();
                //ExceptionService.Current.HandleException(new DALException(ex));
                throw;
            }
        }

        /// <summary>
        /// Trae la información de todos los subtipos, independientemente de su estado de habilitación, asociados a un tipo de producto final.
        /// </summary>
        /// <returns>Una lista de objetos de tipo <see cref="ProductoFinalSubtipo"/>> cargado con los datos de los subtipos de producto final encontrados. Si no existen subtipos, retorna un null.</returns>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID del tipo de producto final habilitado.</param>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public List<ProductoFinalSubtipo> GetListByIdProductoFinalTipoIncludingDisabled(Guid id)
        {
            try
            {
                List<ProductoFinalSubtipo> productosst = new List<ProductoFinalSubtipo>();

                SqlParameter[] parametros = new SqlParameter[2];
                parametros[0] = new SqlParameter("@IdProductoFinalTipo", id);
                parametros[1] = new SqlParameter("@IncluirDeshabilitados", true);

                using (SqlDataReader dr = SqlHelper.ExecuteReader(SelectByIdProductoFinalTipoStatement, System.Data.CommandType.StoredProcedure,
                    parametros))
                {
                    while (dr.Read())
                    {
                        object[] campos = new object[dr.FieldCount];
                        dr.GetSqlValues(campos);

                        //Usamos el adaptador para HIDRATAR el objeto Sucursal
                        productosst.Add(ProductoFinalSubtipoAdapter.Current.Adapt(campos));
                    }

                }

                return productosst;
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
