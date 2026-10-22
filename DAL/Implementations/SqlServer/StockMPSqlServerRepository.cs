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
    /// Esta clase provee los métodos necesarios para gestionar la información de los stocks de materias primas en SQL Server mediante stored procedures.
    /// </summary>
    internal sealed class StockMPSqlServerRepository : IStockMPRepository
    {
        #region Singleton
        /// <summary>
        /// Instancia única del repositorio.
        /// </summary>
        /// <remarks>
        /// Implementa el patrón de diseño Singleton para garantizar que exista una única instancia de <see cref="StockMPSqlServerRepository"/> durante todo el ciclo de vida de la aplicación.
        /// </remarks>
        private readonly static StockMPSqlServerRepository _instance = new StockMPSqlServerRepository();

        /// <summary>
        /// Obtiene la instancia única del repositorio de los stocks de materia primas.
        /// </summary>
        public static StockMPSqlServerRepository Current
        {
            get
            {
                return _instance;
            }
        }

        /// <summary>
        /// Constructor privado para evitar la creación de instancias externas.
        /// </summary>
        private StockMPSqlServerRepository()
        {
            //Implent here the initialization of your singleton
        }
        #endregion

        #region Statements
        // Nombres de los stored procedures utilizados por este repositorio.
        // Cada propiedad retorna el nombre exacto del stored procedure en la base de datos SQL correspondiente a cada operación.

        private string InsertStatement
        {
            get => "StockMPInsert";
        }

        private string AsignarSucursalStatement
        {
            get => "StockMPAsignarSucursal";
        }

        private string UpdateStatement
        {
            get => "StockMPUpdate";
        }

        private string DisableStatement
        {
            get => "StockMPDisable";
        }

        private string DisableByIdSucursalStatement
        {
            get => "StockMPDisableByIdSucursal";
        }

        private string DisableByIdMateriaPrimaStatement
        {
            get => "StockMPDisableByIdMateriaPrima";
        }

        private string EnableStatement
        {
            get => "StockMPEnable";
        }

        private string EnableByIdSucursalStatement
        {
            get => "StockMPEnableByIdSucursal";
        }

        private string EnableByIdMateriaPrimaStatement
        {
            get => "StockMPEnableByIdMateriaPrima";
        }

        private string SelectOneStatement
        {
            get => "StockMPSelect";
        }

        private string SelectAllStatement
        {
            get => "StockMPSelectAll";
        }

        private string SelectByIdSucursalStatement
        {
            get => "StockMPSelectByIdSucursal";
        }

        private string SelectByIdMateriaPrimaStatement
        {
            get => "StockMPSelectByIdMateriaPrima";
        }

        private string SelectByIdMateriaPrimaCalidadStatement
        {
            get => "StockMPSelectByIdMateriaPrimaCalidad";
        }
        #endregion

        /// <summary>
        /// Inserta un nuevo stock de materia prima.
        /// </summary>
        /// <param name="obj">Objeto de tipo <see cref="StockMP"/>> cargado con los datos del nuevo stock de materia prima.</param>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public void Add(StockMP obj)
        {
            try
            {
                SqlParameter[] parametros = new SqlParameter[4];
                parametros[0] = new SqlParameter("@IdStockMP", obj.IdStockMP);
                parametros[1] = new SqlParameter("@IdSucursal", obj.IdSucursalAsignada);
                parametros[2] = new SqlParameter("@IdMateriaPrima", obj.MateriaPrima.IdMateriaPrima);
                parametros[3] = new SqlParameter("@Cantidad", obj.Cantidad);

                SqlHelper.ExecuteNonQuery(InsertStatement, System.Data.CommandType.StoredProcedure, parametros);
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        ///// <summary>
        ///// Asigna el stock de materia prima a una sucursal existente.
        ///// </summary>
        ///// <param name="idstockmp">Objeto de tipo <see cref="Guid"/>> cargado con el ID del stock de materia prima.</param>
        ///// <param name="idsucursal">Objeto de tipo <see cref="Guid"/>> cargado con el ID de la sucursal.</param>
        ///// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        ///// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        //public void AsignarSucursal(Guid idstockmp, Guid idsucursal)
        //{
        //    try
        //    {
        //        SqlParameter[] parametros = new SqlParameter[2];
        //        parametros[0] = new SqlParameter("@IdStockMP", idstockmp);
        //        parametros[1] = new SqlParameter("@IdSucursal", idsucursal);

        //        SqlHelper.ExecuteNonQuery(AsignarSucursalStatement, System.Data.CommandType.StoredProcedure, parametros);
        //    }
        //    catch (Exception ex)
        //    {

        //        throw;
        //    }
        //}

        /// <summary>
        /// Actualiza los datos de un stock de materia prima existente.
        /// </summary>
        /// <param name="obj">Objeto de tipo <see cref="StockMP"/>> cargado con los nuevos datos del stock de materia prima.</param>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public void Update(StockMP obj)
        {
            try
            {
                SqlParameter[] parametros = new SqlParameter[4];
                parametros[0] = new SqlParameter("@IdStockMP", obj.IdStockMP);
                parametros[1] = new SqlParameter("@IdSucursal", obj.IdSucursalAsignada);
                parametros[2] = new SqlParameter("@IdMateriaPrima", obj.MateriaPrima.IdMateriaPrima);
                parametros[3] = new SqlParameter("@Cantidad", obj.Cantidad);

                SqlHelper.ExecuteNonQuery(UpdateStatement, System.Data.CommandType.StoredProcedure, parametros);
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        /// <summary>
        /// Deshabilita un stock habilitado de materia prima.
        /// </summary>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID del stock de materia prima habilitado.</param>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public void Disable(Guid id)
        {
            try
            {
                SqlParameter[] parametros = new SqlParameter[1];
                parametros[0] = new SqlParameter("@IdStockMP", id);

                SqlHelper.ExecuteNonQuery(DisableStatement, System.Data.CommandType.StoredProcedure, parametros);
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        /// <summary>
        /// Deshabilita todos los stocks habilitados de materias primas asociados a una sucursal.
        /// </summary>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID de la sucursal habilitado.</param>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public void DisableByIdSucursal(Guid id)
        {
            try
            {
                SqlParameter[] parametros = new SqlParameter[1];
                parametros[0] = new SqlParameter("@IdSucursal", id);

                SqlHelper.ExecuteNonQuery(DisableByIdSucursalStatement, System.Data.CommandType.StoredProcedure, parametros);
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        /// <summary>
        /// Deshabilita todos los stocks habilitados asociados a una materia prima.
        /// </summary>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID de la materia prima.</param>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public void DisableByIdMateriaPrima(Guid id)
        {
            try
            {
                SqlParameter[] parametros = new SqlParameter[1];
                parametros[0] = new SqlParameter("@IdMateriaPrima", id);

                SqlHelper.ExecuteNonQuery(DisableByIdMateriaPrimaStatement, System.Data.CommandType.StoredProcedure, parametros);
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        /// <summary>
        /// Habilita un stock de materia prima deshabilitado.
        /// </summary>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID del stock de materia prima deshabilitado.</param>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public void Enable(Guid id)
        {
            try
            {
                SqlParameter[] parametros = new SqlParameter[1];
                parametros[0] = new SqlParameter("@IdStockMP", id);

                SqlHelper.ExecuteNonQuery(EnableStatement, System.Data.CommandType.StoredProcedure, parametros);
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        /// <summary>
        /// Habilita todos los stocks deshabilitados de materias primas asociados a una sucursal.
        /// </summary>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID de la sucursal.</param>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public void EnableByIdSucursal(Guid id)
        {
            try
            {
                SqlParameter[] parametros = new SqlParameter[1];
                parametros[0] = new SqlParameter("@IdSucursal", id);

                SqlHelper.ExecuteNonQuery(EnableByIdSucursalStatement, System.Data.CommandType.StoredProcedure, parametros);
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        /// <summary>
        /// Habilita todos los stocks deshabilitados asociados a una materia prima.
        /// </summary>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID de la materia prima.</param>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public void EnableByIdMateriaPrima(Guid id)
        {
            try
            {
                SqlParameter[] parametros = new SqlParameter[1];
                parametros[0] = new SqlParameter("@IdMateriaPrima", id);

                SqlHelper.ExecuteNonQuery(EnableByIdMateriaPrimaStatement, System.Data.CommandType.StoredProcedure, parametros);
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        /// <summary>
        /// Trae la información de todos los stocks habilitados de materias primas.
        /// </summary>
        /// <returns>Una lista de objetos de tipo <see cref="StockMP"/>> cargado con los datos de los stocks de materias primas encontrados. Si no existen stocks de materias primas habilitados, retorna un null.</returns>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public List<StockMP> GetAll()
        {
            try
            {
                List<StockMP> stocksmp = null;

                using (SqlDataReader dr = SqlHelper.ExecuteReader(SelectAllStatement, System.Data.CommandType.StoredProcedure,
                    new SqlParameter[] { }))
                {
                    while (dr.Read())
                    {
                        object[] campos = new object[dr.FieldCount];
                        dr.GetSqlValues(campos);

                        //Usamos el adaptador para HIDRATAR el objeto StockMP
                        stocksmp.Add(StockMPAdapter.Current.Adapt(campos));
                    }

                }

                return stocksmp;
            }
            catch (Exception ex)
            {
                //ex.HandleException();
                //ExceptionService.Current.HandleException(new DALException(ex));
                throw;
            }
        }

        /// <summary>
        /// Trae la información completa de un stock habilitado de materia prima.
        /// </summary>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID del stock de materia prima habilitado.</param>
        /// <returns>Un objeto de tipo <see cref="StockMP"/>> cargado con sus respectivos datos. Si no existe el stock de materia prima habilitado, retorna un null.</returns> ??????????? HACER EXCEPCIÓN
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public StockMP GetById(Guid id)
        {
            try
            {
                StockMP stockmp = null;

                using (SqlDataReader dr = SqlHelper.ExecuteReader(SelectOneStatement, System.Data.CommandType.StoredProcedure,
                    new SqlParameter("@IdStockMP", id)))
                {
                    if (dr.Read())
                    {
                        object[] campos = new object[dr.FieldCount];
                        dr.GetSqlValues(campos);

                        //Usamos el adaptador para HIDRATAR el objeto StockMP
                        stockmp = StockMPAdapter.Current.Adapt(campos);
                    }

                }

                return stockmp;
            }
            catch (Exception ex)
            {
                //ex.HandleException();
                //ExceptionService.Current.HandleException(new DALException(ex));
                throw;
            }
        }

        /// <summary>
        /// Trae la información de todos los stocks habilitados de materias primas asociados a una sucursal.
        /// </summary>
        /// <returns>Una lista de objetos de tipo <see cref="StockMP"/>> cargado con los datos de los stocks de materias primas encontrados. Si no existen stocks de materias primas habilitados, retorna un null.</returns>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID de la sucursal.</param>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public List<StockMP> GetListByIdSucursal(Guid id)
        {
            try
            {
                List<StockMP> stocksmp = null;

                using (SqlDataReader dr = SqlHelper.ExecuteReader(SelectByIdSucursalStatement, System.Data.CommandType.StoredProcedure,
                    new SqlParameter("@IdSucursal", id)))
                {
                    while (dr.Read())
                    {
                        object[] campos = new object[dr.FieldCount];
                        dr.GetSqlValues(campos);

                        //Usamos el adaptador para HIDRATAR el objeto StockMP
                        stocksmp.Add(StockMPAdapter.Current.Adapt(campos));
                    }

                }

                return stocksmp;
            }
            catch (Exception ex)
            {
                //ex.HandleException();
                //ExceptionService.Current.HandleException(new DALException(ex));
                throw;
            }
        }

        /// <summary>
        /// Trae la información de todos los stocks habilitados asociados a una materia prima.
        /// </summary>
        /// <returns>Una lista de objetos de tipo <see cref="StockMP"/>> cargado con los datos de los stocks de materias primas encontrados. Si no existen stocks de materias primas habilitados, retorna un null.</returns>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID de la materia prima.</param>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public List<StockMP> GetListByIdMateriaPrima(Guid id)
        {
            try
            {
                List<StockMP> stocksmp = null;

                using (SqlDataReader dr = SqlHelper.ExecuteReader(SelectByIdMateriaPrimaStatement, System.Data.CommandType.StoredProcedure,
                    new SqlParameter("@IdMateriaPrima", id)))
                {
                    while (dr.Read())
                    {
                        object[] campos = new object[dr.FieldCount];
                        dr.GetSqlValues(campos);

                        //Usamos el adaptador para HIDRATAR el objeto StockMP
                        stocksmp.Add(StockMPAdapter.Current.Adapt(campos));
                    }

                }

                return stocksmp;
            }
            catch (Exception ex)
            {
                //ex.HandleException();
                //ExceptionService.Current.HandleException(new DALException(ex));
                throw;
            }
        }

        /// <summary>
        /// Trae la información de todos los stocks habilitados asociados a una calidad de materia prima.
        /// </summary>
        /// <returns>Una lista de objetos de tipo <see cref="StockMP"/>> cargado con los datos de los stocks de materias primas encontrados. Si no existen stocks habilitados, retorna un null.</returns>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID de la calidad de materia prima.</param>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public List<StockMP> GetListByIdMateriaPrimaCalidad(Guid id)
        {
            try
            {
                List<StockMP> stocksmp = null;

                using (SqlDataReader dr = SqlHelper.ExecuteReader(SelectByIdMateriaPrimaCalidadStatement, System.Data.CommandType.StoredProcedure,
                    new SqlParameter("@IdMateriaPrimaCalidad", id)))
                {
                    while (dr.Read())
                    {
                        object[] campos = new object[dr.FieldCount];
                        dr.GetSqlValues(campos);

                        //Usamos el adaptador para HIDRATAR el objeto StockMP
                        stocksmp.Add(StockMPAdapter.Current.Adapt(campos));
                    }

                }

                return stocksmp;
            }
            catch (Exception ex)
            {
                //ex.HandleException();
                //ExceptionService.Current.HandleException(new DALException(ex));
                throw;
            }
        }

        /// <summary>
        /// Trae la información de todos los stocks, independientemente de su estado de habilitación, de materias primas.
        /// </summary>
        /// <returns>Una lista de objetos de tipo <see cref="StockMP"/>> cargado con los datos de los stocks de materias primas encontrados. Si no existen stocks de materias primas, retorna un null.</returns>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public List<StockMP> GetAllIncludingDisabled()
        {
            try
            {
                List<StockMP> stocksmp = null;

                using (SqlDataReader dr = SqlHelper.ExecuteReader(SelectAllStatement, System.Data.CommandType.StoredProcedure,
                    new SqlParameter("@IncluirDeshabilitados", true)))
                {
                    while (dr.Read())
                    {
                        object[] campos = new object[dr.FieldCount];
                        dr.GetSqlValues(campos);

                        //Usamos el adaptador para HIDRATAR el objeto StockMP
                        stocksmp.Add(StockMPAdapter.Current.Adapt(campos));
                    }

                }

                return stocksmp;
            }
            catch (Exception ex)
            {
                //ex.HandleException();
                //ExceptionService.Current.HandleException(new DALException(ex));
                throw;
            }
        }

        /// <summary>
        /// Trae la información completa de un stock, independientemente de su estado de habilitación, de materia prima.
        /// </summary>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID del stock de materia prima.</param>
        /// <returns>Un objeto de tipo <see cref="StockMP"/>> cargado con sus respectivos datos. Si no existe el stock de materia prima, retorna un null.</returns> ??????????? HACER EXCEPCIÓN
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public StockMP GetByIdIncludingDisabled(Guid id)
        {
            try
            {
                StockMP stockmp = null;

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

                        //Usamos el adaptador para HIDRATAR el objeto StockMP
                        stockmp = StockMPAdapter.Current.Adapt(campos);
                    }

                }

                return stockmp;
            }
            catch (Exception ex)
            {
                //ex.HandleException();
                //ExceptionService.Current.HandleException(new DALException(ex));
                throw;
            }
        }

        /// <summary>
        /// Trae la información de todos los stocks, independientemente de su estado de habilitación, de materias primas asociados a una sucursal.
        /// </summary>
        /// <returns>Una lista de objetos de tipo <see cref="StockMP"/>> cargado con los datos de los stocks de materias primas encontrados. Si no existen stocks de materias primas, retorna un null.</returns>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID de la sucursal.</param>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public List<StockMP> GetListByIdSucursalIncludingDisabled(Guid id)
        {
            try
            {
                List<StockMP> stocksmp = null;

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

                        //Usamos el adaptador para HIDRATAR el objeto StockMP
                        stocksmp.Add(StockMPAdapter.Current.Adapt(campos));
                    }

                }

                return stocksmp;
            }
            catch (Exception ex)
            {
                //ex.HandleException();
                //ExceptionService.Current.HandleException(new DALException(ex));
                throw;
            }
        }

        /// <summary>
        /// Trae la información de todos los stocks, independientemente de su estado de habilitación, asociados a una materia prima.
        /// </summary>
        /// <returns>Una lista de objetos de tipo <see cref="StockMP"/>> cargado con los datos de los stocks de materias primas encontrados. Si no existen stocks de materias primas, retorna un null.</returns>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID de la materia prima.</param>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public List<StockMP> GetListByIdMateriaPrimaIncludingDisabled(Guid id)
        {
            try
            {
                List<StockMP> stocksmp = null;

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

                        //Usamos el adaptador para HIDRATAR el objeto StockMP
                        stocksmp.Add(StockMPAdapter.Current.Adapt(campos));
                    }

                }

                return stocksmp;
            }
            catch (Exception ex)
            {
                //ex.HandleException();
                //ExceptionService.Current.HandleException(new DALException(ex));
                throw;
            }
        }

        /// <summary>
        /// Trae la información de todos los stocks, independientemente de su estado de habilitación, asociados a una calidad de materia prima.
        /// </summary>
        /// <returns>Una lista de objetos de tipo <see cref="StockMP"/>> cargado con los datos de los stocks de materias primas encontrados. Si no existen stocks, retorna un null.</returns>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID de la calidad de materia prima.</param>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public List<StockMP> GetListByIdMateriaPrimaCalidadIncludingDisabled(Guid id)
        {
            try
            {
                List<StockMP> stocksmp = null;

                SqlParameter[] parametros = new SqlParameter[2];
                parametros[0] = new SqlParameter("@IdMateriaPrimaCalidad", id);
                parametros[1] = new SqlParameter("@IncluirDeshabilitados", true);

                using (SqlDataReader dr = SqlHelper.ExecuteReader(SelectByIdMateriaPrimaCalidadStatement, System.Data.CommandType.StoredProcedure,
                    parametros))
                {
                    while (dr.Read())
                    {
                        object[] campos = new object[dr.FieldCount];
                        dr.GetSqlValues(campos);

                        //Usamos el adaptador para HIDRATAR el objeto StockMP
                        stocksmp.Add(StockMPAdapter.Current.Adapt(campos));
                    }

                }

                return stocksmp;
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
