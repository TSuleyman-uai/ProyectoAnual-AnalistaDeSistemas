using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAL.Implementations.SqlServer.Adapters;
using DAL.Interfaces.RepositoryInterfaces;
using DAL.Tools;
using Domain;

namespace DAL.Implementations.SqlServer
{
    /// <summary>
    /// Esta clase provee los métodos necesarios para gestionar la información de los productos finales en SQL Server mediante stored procedures.
    /// </summary>
    internal sealed class ProductoFinalSqlServerRepository : IProductoFinalRepository
    {
        #region Singleton
        /// <summary>
        /// Instancia única del repositorio.
        /// </summary>
        /// <remarks>
        /// Implementa el patrón de diseño Singleton para garantizar que exista una única instancia de <see cref="ProductoFinalSqlServerRepository"/> durante todo el ciclo de vida de la aplicación.
        /// </remarks>
        private readonly static ProductoFinalSqlServerRepository _instance = new ProductoFinalSqlServerRepository();

        /// <summary>
        /// Obtiene la instancia única del repositorio de los productos finales.
        /// </summary>
        public static ProductoFinalSqlServerRepository Current
        {
            get
            {
                return _instance;
            }
        }

        /// <summary>
        /// Constructor privado para evitar la creación de instancias externas.
        /// </summary>
        private ProductoFinalSqlServerRepository()
        {
            //Implent here the initialization of your singleton
        }
        #endregion

        #region Statements
        // Nombres de los stored procedures utilizados por este repositorio.
        // Cada propiedad retorna el nombre exacto del stored procedure en la base de datos SQL correspondiente a cada operación.

        private string InsertStatement
        {
            get => "ProductoFinalInsert";
        }

        private string UpdateStatement
        {
            get => "ProductoFinalUpdate";
        }

        private string DisableStatement
        {
            get => "ProductoFinalDisable";
        }

        private string EnableStatement
        {
            get => "ProductoFinalEnable";
        }

        private string SelectOneStatement
        {
            get => "ProductoFinalSelect";
        }

        private string SelectAllStatement
        {
            get => "ProductoFinalSelectAll";
        }

        private string SelectByIdMedidaStatement
        {
            get => "ProductoFinalSelectByIdMedida";
        }

        private string SelectByIdProductoFinalTipoStatement
        {
            get => "ProductoFinalSelectByIdProductoFinalTipo";
        }

        private string SelectByIdProductoFinalSubtipoStatement
        {
            get => "ProductoFinalSelectByIdProductoFinalSubtipo";
        }

        private string SelectByNombreYColorStatement
        {
            get => "ProductoFinalSelectByNombreYColor";
        }
        #endregion

        /// <summary>
        /// Inserta un nuevo producto final.
        /// </summary>
        /// <param name="obj">Objeto de tipo <see cref="ProductoFinal"/>> cargado con los datos del nuevo producto final.</param>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public void Add(ProductoFinal obj)
        {
            try
            {
                SqlParameter[] parametros = new SqlParameter[6];
                parametros[0] = new SqlParameter("@IdProductoFinal", obj.IdProductoFinal);
                parametros[1] = new SqlParameter("@Nombre", obj.Nombre);
                parametros[2] = new SqlParameter("@IdProductoFinalTipo", obj.Subtipo.IdProductoFinalSubtipo);
                parametros[3] = new SqlParameter("@Precio", obj.PrecioUnitario);
                parametros[4] = new SqlParameter("@Costo", obj.Costo);
                parametros[5] = new SqlParameter("@Extra", obj.Extra);

                SqlHelper.ExecuteNonQuery(InsertStatement, System.Data.CommandType.StoredProcedure, parametros);
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        /// <summary>
        /// Actualiza los datos de un producto final existente.
        /// </summary>
        /// <param name="obj">Objeto de tipo <see cref="ProductoFinal"/>> cargado con los nuevos datos del producto final.</param>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public void Update(ProductoFinal obj)
        {
            try
            {
                SqlParameter[] parametros = new SqlParameter[6];
                parametros[0] = new SqlParameter("@IdProductoFinal", obj.IdProductoFinal);
                parametros[1] = new SqlParameter("@Nombre", obj.Nombre);
                parametros[2] = new SqlParameter("@IdProductoFinalTipo", obj.Subtipo.IdProductoFinalSubtipo);
                parametros[3] = new SqlParameter("@Precio", obj.PrecioUnitario);
                parametros[4] = new SqlParameter("@Costo", obj.Costo);
                parametros[5] = new SqlParameter("@Extra", obj.Extra);

                SqlHelper.ExecuteNonQuery(UpdateStatement, System.Data.CommandType.StoredProcedure, parametros);
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        /// <summary>
        /// Deshabilita un producto final habilitado.
        /// </summary>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID del producto final habilitado.</param>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public void Disable(Guid id)
        {
            try
            {
                SqlParameter[] parametros = new SqlParameter[1];
                parametros[0] = new SqlParameter("@IdProductoFinal", id);

                SqlHelper.ExecuteNonQuery(DisableStatement, System.Data.CommandType.StoredProcedure, parametros);
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        /// <summary>
        /// Habilita un producto final deshabilitado.
        /// </summary>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID del producto final deshabilitado.</param>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public void Enable(Guid id)
        {
            try
            {
                SqlParameter[] parametros = new SqlParameter[1];
                parametros[0] = new SqlParameter("@IdProductoFinal", id);

                SqlHelper.ExecuteNonQuery(EnableStatement, System.Data.CommandType.StoredProcedure, parametros);
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        /// <summary>
        /// Trae la información de todos los productos finales habilitados.
        /// </summary>
        /// <returns>Una lista de objetos de tipo <see cref="ProductoFinal"/>> cargado con los datos de los productos finales encontradas. Si no existen productos finales habilitados, retorna un null.</returns>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public List<ProductoFinal> GetAll()
        {
            try
            {
                List<ProductoFinal> productosfinales = null;

                using (SqlDataReader dr = SqlHelper.ExecuteReader(SelectAllStatement, System.Data.CommandType.StoredProcedure,
                    new SqlParameter[] { }))
                {
                    while (dr.Read())
                    {
                        object[] campos = new object[dr.FieldCount];
                        dr.GetSqlValues(campos);

                        //Usamos el adaptador para HIDRATAR el objeto ProductoFinal
                        productosfinales.Add(ProductoFinalAdapter.Current.Adapt(campos));
                    }

                }

                return productosfinales;
            }
            catch (Exception ex)
            {
                //ex.HandleException();
                //ExceptionService.Current.HandleException(new DALException(ex));
                throw;
            }
        }

        /// <summary>
        /// Trae la información completa de un producto final habilitado.
        /// </summary>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID del producto final.</param>
        /// <returns>Un objeto de tipo <see cref="ProductoFinal"/>> cargado con sus respectivos datos. Si no existe el producto final habilitado, retorna un null.</returns> ??????????? HACER EXCEPCIÓN
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public ProductoFinal GetById(Guid id)
        {
            try
            {
                ProductoFinal productofinal = null;

                using (SqlDataReader dr = SqlHelper.ExecuteReader(SelectOneStatement, System.Data.CommandType.StoredProcedure,
                    new SqlParameter("@IdProductoFinal", id)))
                {
                    if (dr.Read())
                    {
                        object[] campos = new object[dr.FieldCount];
                        dr.GetSqlValues(campos);

                        //Usamos el adaptador para HIDRATAR el objeto ProductoFinal
                        productofinal = ProductoFinalAdapter.Current.Adapt(campos);
                    }

                }

                return productofinal;
            }
            catch (Exception ex)
            {
                //ex.HandleException();
                //ExceptionService.Current.HandleException(new DALException(ex));
                throw;
            }
        }

        /// <summary>
        /// Trae la información de todos los productos finales habilitados asociados a una medida.
        /// </summary>
        /// <returns>Una lista de objetos de tipo <see cref="ProductoFinal"/>> cargado con los datos de los productos finales encontradas. Si no existen productos finales habilitados, retorna un null.</returns>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID de la medida.</param>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public List<ProductoFinal> GetListByIdMedida(Guid id)
        {
            try
            {
                List<ProductoFinal> productos = null;

                using (SqlDataReader dr = SqlHelper.ExecuteReader(SelectByIdMedidaStatement, System.Data.CommandType.StoredProcedure,
                    new SqlParameter("@IdMedida", id)))
                {
                    while (dr.Read())
                    {
                        object[] campos = new object[dr.FieldCount];
                        dr.GetSqlValues(campos);

                        //Usamos el adaptador para HIDRATAR el objeto ProductoFinalMedidas
                        productos.Add(ProductoFinalAdapter.Current.Adapt(campos));
                    }

                }

                return productos;
            }
            catch (Exception ex)
            {
                //ex.HandleException();
                //ExceptionService.Current.HandleException(new DALException(ex));
                throw;
            }
        }

        /// <summary>
        /// Trae la información de todos los productos finales habilitados asociados a un tipo de producto final.
        /// </summary>
        /// <returns>Una lista de objetos de tipo <see cref="ProductoFinal"/>> cargado con los datos de las productos finales encontradas. Si no existen productos finales habilitados, retorna un null.</returns>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID del tipo de producto final.</param>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public List<ProductoFinal> GetListByIdProductoFinalTipo(Guid id)
        {
            try
            {
                List<ProductoFinal> productos = null;

                using (SqlDataReader dr = SqlHelper.ExecuteReader(SelectByIdProductoFinalTipoStatement, System.Data.CommandType.StoredProcedure,
                    new SqlParameter("@IdProductoFinalTipo", id)))
                {
                    while (dr.Read())
                    {
                        object[] campos = new object[dr.FieldCount];
                        dr.GetSqlValues(campos);

                        //Usamos el adaptador para HIDRATAR el objeto ProductoFinalMedidas
                        productos.Add(ProductoFinalAdapter.Current.Adapt(campos));
                    }

                }

                return productos;
            }
            catch (Exception ex)
            {
                //ex.HandleException();
                //ExceptionService.Current.HandleException(new DALException(ex));
                throw;
            }
        }

        /// <summary>
        /// Trae la información de todos los productos finales habilitados asociados a un subtipo de producto final.
        /// </summary>
        /// <returns>Una lista de objetos de tipo <see cref="ProductoFinal"/>> cargado con los datos de las productos finales encontradas. Si no existen productos finales habilitados, retorna un null.</returns>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID del subtipo de producto final.</param>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public List<ProductoFinal> GetListByIdProductoFinalSubtipo(Guid id)
        {
            try
            {
                List<ProductoFinal> productos = null;

                using (SqlDataReader dr = SqlHelper.ExecuteReader(SelectByIdProductoFinalSubtipoStatement, System.Data.CommandType.StoredProcedure,
                    new SqlParameter("@IdProductoFinalSubtipo", id)))
                {
                    while (dr.Read())
                    {
                        object[] campos = new object[dr.FieldCount];
                        dr.GetSqlValues(campos);

                        //Usamos el adaptador para HIDRATAR el objeto ProductoFinalMedidas
                        productos.Add(ProductoFinalAdapter.Current.Adapt(campos));
                    }

                }

                return productos;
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
        /// <param name="nombreycolor"></param>
        /// <returns></returns>
        public List<ProductoFinal> GetListBySelectByNombreYColor(string nombreycolor)
        {
            try
            {
                List<ProductoFinal> productos = null;

                using (SqlDataReader dr = SqlHelper.ExecuteReader(SelectByNombreYColorStatement, System.Data.CommandType.StoredProcedure,
                    new SqlParameter("@NombreyColor", nombreycolor)))
                {
                    while (dr.Read())
                    {
                        object[] campos = new object[dr.FieldCount];
                        dr.GetSqlValues(campos);

                        //Usamos el adaptador para HIDRATAR el objeto ProductoFinalMedidas
                        productos.Add(ProductoFinalAdapter.Current.Adapt(campos));
                    }

                }

                return productos;
            }
            catch (Exception ex)
            {
                //ex.HandleException();
                //ExceptionService.Current.HandleException(new DALException(ex));
                throw;
            }
        }

        /// <summary>
        /// Trae la información de todos los productos finales, independientemente de su estado de habilitación.
        /// </summary>
        /// <returns>Una lista de objetos de tipo <see cref="ProductoFinal"/>> cargado con los datos de los productos finales encontradas. Si no existen productos finales, retorna un null.</returns>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public List<ProductoFinal> GetAllIncludingDisabled()
        {
            try
            {
                List<ProductoFinal> productosfinales = null;

                using (SqlDataReader dr = SqlHelper.ExecuteReader(SelectAllStatement, System.Data.CommandType.StoredProcedure,
                    new SqlParameter("@IncluirDeshabilitados", true)))
                {
                    while (dr.Read())
                    {
                        object[] campos = new object[dr.FieldCount];
                        dr.GetSqlValues(campos);

                        //Usamos el adaptador para HIDRATAR el objeto ProductoFinal
                        productosfinales.Add(ProductoFinalAdapter.Current.Adapt(campos));
                    }

                }

                return productosfinales;
            }
            catch (Exception ex)
            {
                //ex.HandleException();
                //ExceptionService.Current.HandleException(new DALException(ex));
                throw;
            }
        }

        /// <summary>
        /// Trae la información completa de un producto final, independientemente de su estado de habilitación.
        /// </summary>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID del producto final.</param>
        /// <returns>Un objeto de tipo <see cref="ProductoFinal"/>> cargado con sus respectivos datos. Si no existe el producto final, retorna un null.</returns> ??????????? HACER EXCEPCIÓN
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public ProductoFinal GetByIdIncludingDisabled(Guid id)
        {
            try
            {
                ProductoFinal productofinal = null;

                SqlParameter[] parametros = new SqlParameter[2];
                parametros[0] = new SqlParameter("@IdProductoFinal", id);
                parametros[1] = new SqlParameter("@IncluirDeshabilitados", true);

                using (SqlDataReader dr = SqlHelper.ExecuteReader(SelectOneStatement, System.Data.CommandType.StoredProcedure,
                    parametros))
                {
                    if (dr.Read())
                    {
                        object[] campos = new object[dr.FieldCount];
                        dr.GetSqlValues(campos);

                        //Usamos el adaptador para HIDRATAR el objeto ProductoFinal
                        productofinal = ProductoFinalAdapter.Current.Adapt(campos);
                    }

                }

                return productofinal;
            }
            catch (Exception ex)
            {
                //ex.HandleException();
                //ExceptionService.Current.HandleException(new DALException(ex));
                throw;
            }
        }

        /// <summary>
        /// Trae la información de todos los productos finales, independientemente de su estado de habilitación, asociados a una medida.
        /// </summary>
        /// <returns>Una lista de objetos de tipo <see cref="ProductoFinal"/>> cargado con los datos de los productos finales encontradas. Si no existen productos finales, retorna un null.</returns>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID de la medida.</param>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public List<ProductoFinal> GetListByIdMedidaIncludingDisabled(Guid id)
        {
            try
            {
                List<ProductoFinal> productos = null;

                SqlParameter[] parametros = new SqlParameter[2];
                parametros[0] = new SqlParameter("@IdMedida", id);
                parametros[1] = new SqlParameter("@IncluirDeshabilitados", true);

                using (SqlDataReader dr = SqlHelper.ExecuteReader(SelectByIdMedidaStatement, System.Data.CommandType.StoredProcedure,
                    parametros))
                {
                    while (dr.Read())
                    {
                        object[] campos = new object[dr.FieldCount];
                        dr.GetSqlValues(campos);

                        //Usamos el adaptador para HIDRATAR el objeto ProductoFinalMedidas
                        productos.Add(ProductoFinalAdapter.Current.Adapt(campos));
                    }

                }

                return productos;
            }
            catch (Exception ex)
            {
                //ex.HandleException();
                //ExceptionService.Current.HandleException(new DALException(ex));
                throw;
            }
        }

        /// <summary>
        /// Trae la información de todos los productos finales, independientemente de su estado de habilitación, asociados a un tipo de producto final.
        /// </summary>
        /// <returns>Una lista de objetos de tipo <see cref="ProductoFinal"/>> cargado con los datos de las productos finales encontradas. Si no existen productos finales, retorna un null.</returns>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID del tipo de producto final.</param>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public List<ProductoFinal> GetListByIdProductoFinalTipoIncludingDisabled(Guid id)
        {
            try
            {
                List<ProductoFinal> productos = null;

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

                        //Usamos el adaptador para HIDRATAR el objeto ProductoFinalMedidas
                        productos.Add(ProductoFinalAdapter.Current.Adapt(campos));
                    }

                }

                return productos;
            }
            catch (Exception ex)
            {
                //ex.HandleException();
                //ExceptionService.Current.HandleException(new DALException(ex));
                throw;
            }
        }

        /// <summary>
        /// Trae la información de todos los productos finales, independientemente de su estado de habilitación, asociados a un sybtipo de producto final.
        /// </summary>
        /// <returns>Una lista de objetos de tipo <see cref="ProductoFinal"/>> cargado con los datos de las productos finales encontradas. Si no existen productos finales, retorna un null.</returns>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID del subtipo de producto final.</param>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public List<ProductoFinal> GetListByIdProductoFinalSubtipoIncludingDisabled(Guid id)
        {
            try
            {
                List<ProductoFinal> productos = null;

                SqlParameter[] parametros = new SqlParameter[2];
                parametros[0] = new SqlParameter("@IdProductoFinalSubtipo", id);
                parametros[1] = new SqlParameter("@IncluirDeshabilitados", true);

                using (SqlDataReader dr = SqlHelper.ExecuteReader(SelectByIdProductoFinalSubtipoStatement, System.Data.CommandType.StoredProcedure,
                    parametros))
                {
                    while (dr.Read())
                    {
                        object[] campos = new object[dr.FieldCount];
                        dr.GetSqlValues(campos);

                        //Usamos el adaptador para HIDRATAR el objeto ProductoFinalMedidas
                        productos.Add(ProductoFinalAdapter.Current.Adapt(campos));
                    }

                }

                return productos;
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
        /// <param name="nombreycolor"></param>
        /// <returns></returns>
        public List<ProductoFinal> GetListBySelectByNombreYColorIncludingDisabled(string nombreycolor)
        {
            try
            {
                List<ProductoFinal> productos = null;

                SqlParameter[] parametros = new SqlParameter[2];
                parametros[0] = new SqlParameter("@NombreyColor", nombreycolor);
                parametros[1] = new SqlParameter("@IncluirDeshabilitados", true);

                using (SqlDataReader dr = SqlHelper.ExecuteReader(SelectByNombreYColorStatement, System.Data.CommandType.StoredProcedure,
                    parametros))
                {
                    while (dr.Read())
                    {
                        object[] campos = new object[dr.FieldCount];
                        dr.GetSqlValues(campos);

                        //Usamos el adaptador para HIDRATAR el objeto ProductoFinalMedidas
                        productos.Add(ProductoFinalAdapter.Current.Adapt(campos));
                    }

                }

                return productos;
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

