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
    /// Esta clase provee los métodos necesarios para gestionar la información de los tipos de medida en SQL Server mediante stored procedures.
    /// </summary>
    internal sealed class ProductoFinalTipoSqlServerRepository : IGenericRepository<ProductoFinalTipo>
    {
        #region Singleton
        /// <summary>
        /// Instancia única del repositorio.
        /// </summary>
        /// <remarks>
        /// Implementa el patrón de diseño Singleton para garantizar que exista una única instancia de <see cref="ProductoFinalTipoSqlServerRepository"/> durante todo el ciclo de vida de la aplicación.
        /// </remarks>
        private readonly static ProductoFinalTipoSqlServerRepository _instance = new ProductoFinalTipoSqlServerRepository();

        /// <summary>
        /// Obtiene la instancia única del repositorio de los tipos de productos finales.
        /// </summary>
        public static ProductoFinalTipoSqlServerRepository Current
        {
            get
            {
                return _instance;
            }
        }

        /// <summary>
        /// Constructor privado para evitar la creación de instancias externas.
        /// </summary>
        private ProductoFinalTipoSqlServerRepository()
        {
            //Implent here the initialization of your singleton
        }
        #endregion


        #region Statements
        // Nombres de los stored procedures utilizados por este repositorio.
        // Cada propiedad retorna el nombre exacto del stored procedure en la base de datos SQL correspondiente a cada operación.

        private string InsertStatement
        {
            get => "ProductoFinalTipoInsert";
        }

        private string UpdateStatement
        {
            get => "ProductoFinalTipoUpdate";
        }

        private string DisableStatement
        {
            get => "ProductoFinalTipoDisable";
        }

        private string EnableStatement
        {
            get => "ProductoFinalTipoDisable";
        }

        private string SelectOneStatement
        {
            get => "ProductoFinalTipoSelect";
        }

        private string SelectAllStatement
        {
            get => "ProductoFinalTipoSelectAll";
        }
        #endregion

        /// <summary>
        /// Inserta un nuevo tipo de producto final.
        /// </summary>
        /// <param name="obj">Objeto de tipo <see cref="ProductoFinalTipo"/>> cargado con los datos del nuevo tipo de producto final.</param>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public void Add(ProductoFinalTipo obj)
        {
            try
            {
                SqlParameter[] parametros = new SqlParameter[2];
                parametros[0] = new SqlParameter("@IdProductoFinalTipo", obj.IdProductoFinalTipo);
                parametros[1] = new SqlParameter("@Descripcion", obj.Descripcion);

                SqlHelper.ExecuteNonQuery(InsertStatement, System.Data.CommandType.StoredProcedure, parametros);
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        /// <summary>
        /// Actualiza los datos de un tipo de producto final existente.
        /// </summary>
        /// <param name="obj">Objeto de tipo <see cref="ProductoFinalTipo"/>> cargado con los nuevos datos del tipo de producto final.</param>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public void Update(ProductoFinalTipo obj)
        {
            try
            {
                SqlParameter[] parametros = new SqlParameter[2];
                parametros[0] = new SqlParameter("@IdProductoFinalTipo", obj.IdProductoFinalTipo);
                parametros[1] = new SqlParameter("@Descripcion", obj.Descripcion);

                SqlHelper.ExecuteNonQuery(UpdateStatement, System.Data.CommandType.StoredProcedure, parametros);
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        /// <summary>
        /// Deshabilita un tipo de producto final habilitado.
        /// </summary>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID del tipo de producto final habilitado.</param>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public void Disable(Guid id)
        {
            try
            {
                SqlParameter[] parametros = new SqlParameter[1];
                parametros[0] = new SqlParameter("@IdProductoFinalTipo", id);

                SqlHelper.ExecuteNonQuery(DisableStatement, System.Data.CommandType.StoredProcedure, parametros);
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        /// <summary>
        /// Habilita un tipo de producto final deshabilitado.
        /// </summary>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID del tipo de producto final deshabilitado.</param>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public void Enable(Guid id)
        {
            try
            {
                SqlParameter[] parametros = new SqlParameter[1];
                parametros[0] = new SqlParameter("@IdProductoFinalTipo", id);

                SqlHelper.ExecuteNonQuery(EnableStatement, System.Data.CommandType.StoredProcedure, parametros);
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        /// <summary>
        /// Trae la información de todos los tipos de productos finales habilitados.
        /// </summary>
        /// <returns>Una lista de objetos de tipo <see cref="ProductoFinalTipo"/>> cargado con los datos de los tipos de productos finales. Si no existen tipos habilitados, retorna un null.</returns>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public List<ProductoFinalTipo> GetAll()
        {
            try
            {
                List<ProductoFinalTipo> productost = new List<ProductoFinalTipo>();

                using (SqlDataReader dr = SqlHelper.ExecuteReader(SelectAllStatement, System.Data.CommandType.StoredProcedure,
                    new SqlParameter[] { }))
                {
                    while (dr.Read())
                    {
                        object[] campos = new object[dr.FieldCount];
                        dr.GetSqlValues(campos);

                        //Usamos el adaptador para HIDRATAR el objeto ProductoFinalTipo
                        productost.Add(ProductoFinalTipoAdapter.Current.Adapt(campos));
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
        /// Trae la información completa de un tipo de producto final habilitado.
        /// </summary>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID del tipo de producto final habilitado.</param>
        /// <returns>Un objeto de tipo <see cref="ProductoFinalTipo"/>> cargado con sus respectivos datos. Si no existe el tipo de producto final habilitada, retorna un null.</returns> ??????????? HACER EXCEPCIÓN
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public ProductoFinalTipo GetById(Guid id)
        {
            try
            {
                ProductoFinalTipo productot = new ProductoFinalTipo();

                using (SqlDataReader dr = SqlHelper.ExecuteReader(SelectOneStatement, System.Data.CommandType.StoredProcedure,
                    new SqlParameter("@IdProductoFinalTipo", id)))
                {
                    while (dr.Read())
                    {
                        object[] campos = new object[dr.FieldCount];
                        dr.GetSqlValues(campos);

                        //Usamos el adaptador para HIDRATAR el objeto ProductoFinalTipo
                        productot = ProductoFinalTipoAdapter.Current.Adapt(campos);
                    }

                }

                return productot;
            }
            catch (Exception ex)
            {
                //ex.HandleException();
                //ExceptionService.Current.HandleException(new DALException(ex));
                throw;
            }
        }

        /// <summary>
        /// Trae la información de todos los tipos de productos finales, independientemente de su estado de habilitación.
        /// </summary>
        /// <returns>Una lista de objetos de tipo <see cref="ProductoFinalTipo"/>> cargado con los datos de los tipos de productos finales encontrados. Si no existen tipos, retorna un null.</returns>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public List<ProductoFinalTipo> GetAllIncludingDisabled()
        {
            try
            {
                List<ProductoFinalTipo> productost = new List<ProductoFinalTipo>();

                using (SqlDataReader dr = SqlHelper.ExecuteReader(SelectAllStatement, System.Data.CommandType.StoredProcedure,
                    new SqlParameter("@IncluirDeshabilitados", true)))
                {
                    while (dr.Read())
                    {
                        object[] campos = new object[dr.FieldCount];
                        dr.GetSqlValues(campos);

                        //Usamos el adaptador para HIDRATAR el objeto ProductoFinalTipo
                        productost.Add(ProductoFinalTipoAdapter.Current.Adapt(campos));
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
        /// Trae la información completa de un tipo de producto final, independientemente de su estado de habilitación.
        /// </summary>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID del tipo de producto final.</param>
        /// <returns>Un objeto de tipo <see cref="ProductoFinalTipo"/>> cargado con sus respectivos datos. Si no existe el tipo de producto final, retorna un null.</returns> ??????????? HACER EXCEPCIÓN
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public ProductoFinalTipo GetByIdIncludingDisabled(Guid id)
        {
            try
            {
                ProductoFinalTipo productot = new ProductoFinalTipo();

                SqlParameter[] parametros = new SqlParameter[2];
                parametros[0] = new SqlParameter("@IdProductoFinalTipo", id);
                parametros[1] = new SqlParameter("@IncluirDeshabilitados", true);

                using (SqlDataReader dr = SqlHelper.ExecuteReader(SelectOneStatement, System.Data.CommandType.StoredProcedure,
                    parametros))
                {
                    while (dr.Read())
                    {
                        object[] campos = new object[dr.FieldCount];
                        dr.GetSqlValues(campos);

                        //Usamos el adaptador para HIDRATAR el objeto ProductoFinalTipo
                        productot = ProductoFinalTipoAdapter.Current.Adapt(campos);
                    }

                }

                return productot;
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
