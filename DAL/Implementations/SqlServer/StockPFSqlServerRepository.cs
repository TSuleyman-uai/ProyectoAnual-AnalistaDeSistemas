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
    /// Esta clase provee los métodos necesarios para gestionar la información de los stocks de productos finales en SQL Server mediante stored procedures.
    /// </summary>
    internal sealed class StockPFSqlServerRepository : IStockPFRepository
    {
        #region Singleton
        /// <summary>
        /// Instancia única del repositorio.
        /// </summary>
        /// <remarks>
        /// Implementa el patrón de diseño Singleton para garantizar que exista una única instancia de <see cref="StockPFSqlServerRepository"/> durante todo el ciclo de vida de la aplicación.
        /// </remarks>
        private readonly static StockPFSqlServerRepository _instance = new StockPFSqlServerRepository();

        /// <summary>
        /// Obtiene la instancia única del repositorio de los stocks de productos finales.
        /// </summary>
        public static StockPFSqlServerRepository Current
        {
            get
            {
                return _instance;
            }
        }

        /// <summary>
        /// Constructor privado para evitar la creación de instancias externas.
        /// </summary>
        private StockPFSqlServerRepository()
        {
            //Implent here the initialization of your singleton
        }
        #endregion

        #region Statements
        // Nombres de los stored procedures utilizados por este repositorio.
        // Cada propiedad retorna el nombre exacto del stored procedure en la base de datos SQL correspondiente a cada operación.

        private string InsertStatement
        {
            get => "StockPFInsert";
        }

        private string AsignarSucursalStatement
        {
            get => "StockPFAsignarSucursal";
        }

        private string UpdateStatement
        {
            get => "StockPFUpdate";
        }

        private string DisableStatement
        {
            get => "StockPFDisable";
        }
        private string DisableByIdSucursalStatement
        {
            get => "StockPFDisableByIdSucursal";
        }

        private string DisableByIdProductoFinalStatement
        {
            get => "StockPFDisableByIdProductoFinal";
        }

        private string EnableStatement
        {
            get => "StockPFEnable";
        }

        private string EnableByIdSucursalStatement
        {
            get => "StockPFEnableByIdSucursal";
        }

        private string EnableByIdProductoFinalStatement
        {
            get => "StockPFEnableByIdProductoFinal";
        }

        private string SelectOneStatement
        {
            get => "StockPFSelect";
        }

        private string SelectAllStatement
        {
            get => "StockPFSelectAll";
        }

        private string SelectByIdSucursalStatement
        {
            get => "StockPFSelectByIdSucursal";
        }

        private string SelectByIdProductoFinalStatement
        {
            get => "StockPFSelectByIdProductoFinal";
        }
        #endregion

        /// <summary>
        /// Inserta un nuevo stock de producto final.
        /// </summary>
        /// <param name="obj">Objeto de tipo <see cref="StockPF"/>> cargado con los datos del nuevo stock de producto final.</param>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public void Add(StockPF obj)
        {
            try
            {
                SqlParameter[] parametros = new SqlParameter[4];
                parametros[0] = new SqlParameter("@IdStockPF", obj.IdStockPF);
                parametros[1] = new SqlParameter("@IdSucursal", obj.IdSucursalAsignada);
                parametros[2] = new SqlParameter("@IdProductoFinal", obj.ProductoFinal.IdProductoFinal);
                parametros[3] = new SqlParameter("@Cantidad", obj.Cantidad);

                SqlHelper.ExecuteNonQuery(InsertStatement, System.Data.CommandType.StoredProcedure, parametros);
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        ///// <summary>
        ///// Asigna el stock de producto final a una sucursal existente.
        ///// </summary>
        ///// <param name="idstockmp">Objeto de tipo <see cref="Guid"/>> cargado con el ID del stock de producto final.</param>
        ///// <param name="idsucursal">Objeto de tipo <see cref="Guid"/>> cargado con el ID de la sucursal.</param>
        ///// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        ///// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        //public void AsignarSucursal(Guid idstockpf, Guid idsucursal)
        //{
        //    try
        //    {
        //        SqlParameter[] parametros = new SqlParameter[2];
        //        parametros[0] = new SqlParameter("@IdStockPF", idstockpf);
        //        parametros[1] = new SqlParameter("@IdSucursal", idsucursal);

        //        SqlHelper.ExecuteNonQuery(AsignarSucursalStatement, System.Data.CommandType.StoredProcedure, parametros);
        //    }
        //    catch (Exception ex)
        //    {

        //        throw;
        //    }
        //}

        /// <summary>
        /// Actualiza los datos de un stock de producto final existente.
        /// </summary>
        /// <param name="obj">Objeto de tipo <see cref="StockPF"/>> cargado con los nuevos datos del stock de producto final.</param>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public void Update(StockPF obj)
        {
            try
            {
                SqlParameter[] parametros = new SqlParameter[4];
                parametros[0] = new SqlParameter("@IdStockPF", obj.IdStockPF);
                parametros[1] = new SqlParameter("@IdSucursal", obj.IdSucursalAsignada);
                parametros[2] = new SqlParameter("@IdProductoFinal", obj.ProductoFinal.IdProductoFinal);
                parametros[3] = new SqlParameter("@Cantidad", obj.Cantidad);

                SqlHelper.ExecuteNonQuery(UpdateStatement, System.Data.CommandType.StoredProcedure, parametros);
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        /// <summary>
        /// Deshabilita un stock habilitado de producto final.
        /// </summary>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID del stock de producto final habilitado.</param>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public void Disable(Guid id)
        {
            try
            {
                SqlParameter[] parametros = new SqlParameter[1];
                parametros[0] = new SqlParameter("@IdStockPF", id);

                SqlHelper.ExecuteNonQuery(DisableStatement, System.Data.CommandType.StoredProcedure, parametros);
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        /// <summary>
        /// Deshabilita todos los stocks habilitados de productos finales asociados a una sucursal.
        /// </summary>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID de la sucursal habilitado.</param>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public void DisableByIdSucursal(Guid id)
        {
            try
            {
                SqlParameter[] parametros = new SqlParameter[1];
                parametros[0] = new SqlParameter("@IdStockMP", id);

                SqlHelper.ExecuteNonQuery(DisableByIdSucursalStatement, System.Data.CommandType.StoredProcedure, parametros);
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        /// <summary>
        /// Deshabilita todos los stocks habilitados asociados a un producto final.
        /// </summary>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID de la producto final habilitado.</param>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public void DisableByIdProductoFinal(Guid id)
        {
            try
            {
                SqlParameter[] parametros = new SqlParameter[1];
                parametros[0] = new SqlParameter("@IdStockMP", id);

                SqlHelper.ExecuteNonQuery(DisableByIdProductoFinalStatement, System.Data.CommandType.StoredProcedure, parametros);
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        /// <summary>
        /// Habilita un stock de producto final deshabilitado.
        /// </summary>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID del stock de producto final deshabilitado.</param>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public void Enable(Guid id)
        {
            try
            {
                SqlParameter[] parametros = new SqlParameter[1];
                parametros[0] = new SqlParameter("@IdStockPF", id);

                SqlHelper.ExecuteNonQuery(EnableStatement, System.Data.CommandType.StoredProcedure, parametros);
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        /// <summary>
        /// Habilita todos los stocks deshabilitados de productos finales asociados a una sucursal.
        /// </summary>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID de la sucursal.</param>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public void EnableListByIdSucursal(Guid id)
        {
            try
            {
                SqlParameter[] parametros = new SqlParameter[1];
                parametros[0] = new SqlParameter("@IdStockMP", id);

                SqlHelper.ExecuteNonQuery(EnableByIdSucursalStatement, System.Data.CommandType.StoredProcedure, parametros);
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        /// <summary>
        /// Habilita todos los stocks deshabilitados asociados a un producto final.
        /// </summary>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID de la producto final.</param>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public void EnableListByIdProductoFinal(Guid id)
        {
            try
            {
                SqlParameter[] parametros = new SqlParameter[1];
                parametros[0] = new SqlParameter("@IdStockMP", id);

                SqlHelper.ExecuteNonQuery(EnableByIdProductoFinalStatement, System.Data.CommandType.StoredProcedure, parametros);
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        /// <summary>
        /// Trae la información de todos los stocks habilitados de productos finales.
        /// </summary>
        /// <returns>Una lista de objetos de tipo <see cref="StockPF"/>> cargado con los datos de los stocks de productos finales encontrados. Si no existen stocks de productos finales habilitados, retorna un null.</returns>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public List<StockPF> GetAll()
        {
            try
            {
                List<StockPF> stocksprod = null;

                using (SqlDataReader dr = SqlHelper.ExecuteReader(SelectAllStatement, System.Data.CommandType.StoredProcedure,
                    new SqlParameter[] { }))
                {
                    while (dr.Read())
                    {
                        object[] campos = new object[dr.FieldCount];
                        dr.GetSqlValues(campos);

                        //Usamos el adaptador para HIDRATAR el objeto StockPF
                        stocksprod.Add(StockProdAdapter.Current.Adapt(campos));
                    }

                }

                return stocksprod;
            }
            catch (Exception ex)
            {
                //ex.HandleException();
                //ExceptionService.Current.HandleException(new DALException(ex));
                throw;
            }
        }

        /// <summary>
        /// Trae la información completa de un stock habilitado de producto final.
        /// </summary>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID del stock de producto final.</param>
        /// <returns>Un objeto de tipo <see cref="StockPF"/>> cargado con sus respectivos datos. Si no existe el stock de producto final habilitado, retorna un null.</returns> ??????????? HACER EXCEPCIÓN
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public StockPF GetById(Guid id)
        {
            try
            {
                StockPF stockprod = null;

                using (SqlDataReader dr = SqlHelper.ExecuteReader(SelectOneStatement, System.Data.CommandType.StoredProcedure,
                    new SqlParameter("@IdStockPF", id)))
                {
                    if (dr.Read())
                    {
                        object[] campos = new object[dr.FieldCount];
                        dr.GetSqlValues(campos);

                        //Usamos el adaptador para HIDRATAR el objeto StockPF
                        stockprod = StockProdAdapter.Current.Adapt(campos);
                    }

                }

                return stockprod;
            }
            catch (Exception ex)
            {
                //ex.HandleException();
                //ExceptionService.Current.HandleException(new DALException(ex));
                throw;
            }
        }

        /// <summary>
        /// Trae la información de todos los stocks habilitados de productos finales asociados a una sucursal.
        /// </summary>
        /// <returns>Una lista de objetos de tipo <see cref="StockPF"/>> cargado con los datos de los stocks de productos finales encontrados. Si no existen stocks de productos finales habilitados, retorna un null.</returns>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID de la sucursal.</param>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public List<StockPF> GetListByIdSucursal(Guid id)
        {
            try
            {
                List<StockPF> stocksprod = null;

                using (SqlDataReader dr = SqlHelper.ExecuteReader(SelectByIdSucursalStatement, System.Data.CommandType.StoredProcedure,
                    new SqlParameter("@IdSucursal", id)))
                {
                    while (dr.Read())
                    {
                        object[] campos = new object[dr.FieldCount];
                        dr.GetSqlValues(campos);

                        //Usamos el adaptador para HIDRATAR el objeto StockPF
                        stocksprod.Add(StockProdAdapter.Current.Adapt(campos));
                    }

                }

                return stocksprod;
            }
            catch (Exception ex)
            {
                //ex.HandleException();
                //ExceptionService.Current.HandleException(new DALException(ex));
                throw;
            }
        }

        /// <summary>
        /// Trae la información de todos los stocks habilitados asociados a una producto final.
        /// </summary>
        /// <returns>Una lista de objetos de tipo <see cref="StockPF"/>> cargado con los datos de los stocks de productos finales encontrados. Si no existen stocks de productos finales habilitados, retorna un null.</returns>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID de la producto final habilitado.</param>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public List<StockPF> GetListByIdProductoFinal(Guid id)
        {
            try
            {
                List<StockPF> stocksprod = null;

                using (SqlDataReader dr = SqlHelper.ExecuteReader(SelectByIdProductoFinalStatement, System.Data.CommandType.StoredProcedure,
                    new SqlParameter("@IdProductoFinal", id)))
                {
                    while (dr.Read())
                    {
                        object[] campos = new object[dr.FieldCount];
                        dr.GetSqlValues(campos);

                        //Usamos el adaptador para HIDRATAR el objeto StockPF
                        stocksprod.Add(StockProdAdapter.Current.Adapt(campos));
                    }

                }

                return stocksprod;
            }
            catch (Exception ex)
            {
                //ex.HandleException();
                //ExceptionService.Current.HandleException(new DALException(ex));
                throw;
            }
        }

        /// <summary>
        /// Trae la información de todos los stocks, independientemente de su estado de habilitación, de productos finales.
        /// </summary>
        /// <returns>Una lista de objetos de tipo <see cref="StockPF"/>> cargado con los datos de los stocks de productos finales encontrados. Si no existen stocks de productos finales, retorna un null.</returns>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public List<StockPF> GetAllIncludingDisabled()
        {
            try
            {
                List<StockPF> stocksprod = null;

                using (SqlDataReader dr = SqlHelper.ExecuteReader(SelectAllStatement, System.Data.CommandType.StoredProcedure,
                    new SqlParameter("@IncluirDeshabilitados", true)))
                {
                    while (dr.Read())
                    {
                        object[] campos = new object[dr.FieldCount];
                        dr.GetSqlValues(campos);

                        //Usamos el adaptador para HIDRATAR el objeto StockPF
                        stocksprod.Add(StockProdAdapter.Current.Adapt(campos));
                    }

                }

                return stocksprod;
            }
            catch (Exception ex)
            {
                //ex.HandleException();
                //ExceptionService.Current.HandleException(new DALException(ex));
                throw;
            }
        }

        /// <summary>
        /// Trae la información completa de un stock, independientemente de su estado de habilitación, de producto final.
        /// </summary>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID del stock de producto final.</param>
        /// <returns>Un objeto de tipo <see cref="StockPF"/>> cargado con sus respectivos datos. Si no existe el stock de producto final, retorna un null.</returns> ??????????? HACER EXCEPCIÓN
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public StockPF GetByIdIncludingDisabled(Guid id)
        {
            try
            {
                StockPF stockprod = null;

                SqlParameter[] parametros = new SqlParameter[2];
                parametros[0] = new SqlParameter("@IdStockMP", id);
                parametros[1] = new SqlParameter("@IncluirDeshabilitados", true);

                using (SqlDataReader dr = SqlHelper.ExecuteReader(SelectOneStatement, System.Data.CommandType.StoredProcedure,
                    parametros))
                {
                    if (dr.Read())
                    {
                        object[] campos = new object[dr.FieldCount];
                        dr.GetSqlValues(campos);

                        //Usamos el adaptador para HIDRATAR el objeto StockPF
                        stockprod = StockProdAdapter.Current.Adapt(campos);
                    }

                }

                return stockprod;
            }
            catch (Exception ex)
            {
                //ex.HandleException();
                //ExceptionService.Current.HandleException(new DALException(ex));
                throw;
            }
        }

        /// <summary>
        /// Trae la información de todos los stocks, independientemente de su estado de habilitación, de productos finales asociados a una sucursal.
        /// </summary>
        /// <returns>Una lista de objetos de tipo <see cref="StockPF"/>> cargado con los datos de los stocks de productos finales encontrados. Si no existen stocks de productos finales, retorna un null.</returns>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID de la sucursal.</param>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public List<StockPF> GetListByIdSucursalIncludingDisabled(Guid id)
        {
            try
            {
                List<StockPF> stocksprod = null;

                SqlParameter[] parametros = new SqlParameter[2];
                parametros[0] = new SqlParameter("@IdSucursal", id);
                parametros[1] = new SqlParameter("@IncluirDeshabilitados", true);

                using (SqlDataReader dr = SqlHelper.ExecuteReader(SelectByIdSucursalStatement, System.Data.CommandType.StoredProcedure,
                    parametros))
                {
                    while (dr.Read())
                    {
                        object[] campos = new object[dr.FieldCount];
                        dr.GetSqlValues(campos);

                        //Usamos el adaptador para HIDRATAR el objeto StockPF
                        stocksprod.Add(StockProdAdapter.Current.Adapt(campos));
                    }

                }

                return stocksprod;
            }
            catch (Exception ex)
            {
                //ex.HandleException();
                //ExceptionService.Current.HandleException(new DALException(ex));
                throw;
            }
        }

        /// <summary>
        /// Trae la información de todos los stocks, independientemente de su estado de habilitación, asociados a un producto final.
        /// </summary>
        /// <returns>Una lista de objetos de tipo <see cref="StockPF"/>> cargado con los datos de los stocks de productos finales encontrados. Si no existen stocks de productos finales, retorna un null.</returns>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID de la producto final.</param>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public List<StockPF> GetListByIdProductoFinalIncludingDisabled(Guid id)
        {
            try
            {
                List<StockPF> stocksprod = null;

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

                        //Usamos el adaptador para HIDRATAR el objeto StockPF
                        stocksprod.Add(StockProdAdapter.Current.Adapt(campos));
                    }

                }

                return stocksprod;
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
