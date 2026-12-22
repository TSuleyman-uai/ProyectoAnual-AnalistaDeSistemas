using DAL.Implementations.SqlServer.Adapters;
using DAL.Interfaces;
using DAL.Tools;
using Domain;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAL.Interfaces.RepositoryInterfaces;

namespace DAL.Implementations.SqlServer
{
    /// <summary>
    /// Esta clase provee los métodos necesarios para gestionar la información de las facturas en SQL Server mediante stored procedures.
    /// </summary>
    internal sealed class FacturaSqlServerRepository : IFacturaRepository
    {
        #region Singleton
        /// <summary>
        /// Instancia única del repositorio.
        /// </summary>
        /// <remarks>
        /// Implementa el patrón de diseño Singleton para garantizar que exista una única instancia de <see cref="FacturaSqlServerRepository"/> durante todo el ciclo de vida de la aplicación.
        /// </remarks>
        private readonly static FacturaSqlServerRepository _instance = new FacturaSqlServerRepository();

        /// <summary>
        /// Obtiene la instancia única del repositorio de las facturas.
        /// </summary>
        public static FacturaSqlServerRepository Current
        {
            get
            {
                return _instance;
            }
        }

        /// <summary>
        /// Constructor privado para evitar la creación de instancias externas.
        /// </summary>
        private FacturaSqlServerRepository()
        {
            //Implent here the initialization of your singleton
        }
        #endregion

        #region Statements
        // Nombres de los stored procedures utilizados por este repositorio.
        // Cada propiedad retorna el nombre exacto del stored procedure en la base de datos SQL correspondiente a cada operación.

        private string InsertStatement
        {
            get => "FacturaInsert";
        }

        private string UpdateStatement
        {
            get => "FacturaUpdate";
        }

        private string DisableStatement
        {
            get => "FacturaDisable";
        }

        private string DisableByIdClienteStatement
        {
            get => "FacturaDisableByIdCliente";
        }

        private string EnableStatement
        {
            get => "FacturaEnable";
        }

        private string EnableByIdClienteStatement
        {
            get => "FacturaEnableByIdCliente";
        }

        private string SelectOneStatement
        {
            get => "FacturaSelect";
        }

        private string SelectAllStatement
        {
            get => "FacturaSelectAll";
        }

        private string SelectByIdClienteStatement
        {
            get => "FacturaSelectByIdCliente";
        }

        private string GetDescripcionStatement
        {
            get => "FacturaDescripcion";
        }
        #endregion

        /// <summary>
        /// Inserta una nueva factura.
        /// </summary>
        /// <param name="obj">Objeto de tipo <see cref="Factura"/>> cargado con los datos de la nueva factura.</param>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public void Add(Factura obj)
        {
            try
            {
                SqlParameter[] parametros = new SqlParameter[14];
                parametros[0] = new SqlParameter("@IdFactura", obj.IdFactura);
                parametros[1] = new SqlParameter("@Codigo", obj.Codigo);
                parametros[2] = new SqlParameter("@FechaEmision", obj.FechaEmision);
                parametros[3] = new SqlParameter("@IdEmpresaDatosHistoricos", obj.EmpresaDatos.IdEmpresaDatosHistoricos);
                parametros[4] = new SqlParameter("@CAE", obj.CAE);
                parametros[5] = new SqlParameter("@FechaVencimiento", obj.FechaVencimiento);
                parametros[6] = new SqlParameter("@IdCliente", obj.Cliente.IdCliente);
                parametros[7] = new SqlParameter("@CondIVACliente", obj.Cliente.CondicionFiscal.ToString());
                parametros[8] = new SqlParameter("@CondVenta", obj.CondVenta);
                parametros[9] = new SqlParameter("@SubtotalFact", obj.SubtotalFact);
                parametros[10] = new SqlParameter("@PorcenBonifFact", obj.PorcentajeBonificacion);
                parametros[11] = new SqlParameter("@BonifFact", obj.BonifFact);
                parametros[12] = new SqlParameter("@Total", obj.Total);
                parametros[13] = new SqlParameter("@Moneda", obj.Moneda);

                SqlHelper.ExecuteNonQuery(InsertStatement, System.Data.CommandType.StoredProcedure, parametros);
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        /// <summary>
        /// Actualiza los datos de una factura existente.
        /// </summary>
        /// <param name="obj">Objeto de tipo <see cref="Factura"/>> cargado con los nuevos datos de la factura.</param>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public void Update(Factura obj)
        {
            try
            {
                SqlParameter[] parametros = new SqlParameter[13];
                parametros[0] = new SqlParameter("@IdFactura", obj.IdFactura);
                parametros[1] = new SqlParameter("@Codigo", obj.Codigo);
                parametros[2] = new SqlParameter("@FechaEmision", obj.FechaEmision);
                parametros[3] = new SqlParameter("@CAE", obj.CAE);
                parametros[4] = new SqlParameter("@FechaVencimiento", obj.FechaVencimiento);
                parametros[5] = new SqlParameter("@IdCliente", obj.Cliente.IdCliente);
                parametros[6] = new SqlParameter("@CondIVACliente", obj.Cliente.CondicionFiscal.ToString());
                parametros[7] = new SqlParameter("@CondVenta", obj.CondVenta);
                parametros[8] = new SqlParameter("@SubtotalFact", obj.SubtotalFact);
                parametros[9] = new SqlParameter("@PorcenBonifFact", obj.PorcentajeBonificacion);
                parametros[10] = new SqlParameter("@BonifFact", obj.BonifFact);
                parametros[11] = new SqlParameter("@Total", obj.Total);
                parametros[12] = new SqlParameter("@Moneda", obj.Moneda);

                SqlHelper.ExecuteNonQuery(UpdateStatement, System.Data.CommandType.StoredProcedure, parametros);
            }
            catch (Exception ex)
            {

                throw;
            }
        }


        /// <summary>
        /// Deshabilita una factura habilitada.
        /// </summary>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID de la factura habilitado.</param>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public void Disable(Guid id)
        {
            try
            {
                SqlParameter[] parametros = new SqlParameter[1];
                parametros[0] = new SqlParameter("@IdFactura", id);

                SqlHelper.ExecuteNonQuery(DisableStatement, System.Data.CommandType.StoredProcedure, parametros);
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        /// <summary>
        /// Deshabilita todas las facturas habilitadas asociados a un cliente.
        /// </summary>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID del cliente.</param>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public void DisableByIdCliente(Guid id)
        {
            try
            {
                SqlParameter[] parametros = new SqlParameter[1];
                parametros[0] = new SqlParameter("@IdCliente", id);

                SqlHelper.ExecuteNonQuery(DisableByIdClienteStatement, System.Data.CommandType.StoredProcedure, parametros);
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        /// <summary>
        /// Habilita una factura deshabilitada.
        /// </summary>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID de la factura deshabilitada.</param>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public void Enable(Guid id)
        {
            try
            {
                SqlParameter[] parametros = new SqlParameter[1];
                parametros[0] = new SqlParameter("@IdFactura", id);

                SqlHelper.ExecuteNonQuery(EnableStatement, System.Data.CommandType.StoredProcedure, parametros);
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        /// <summary>
        /// Habilita todas las facturas deshabilitadas asociados a un cliente.
        /// </summary>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID del cliente.</param>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public void EnableByIdCliente(Guid id)
        {
            try
            {
                SqlParameter[] parametros = new SqlParameter[1];
                parametros[0] = new SqlParameter("@IdCliente", id);

                SqlHelper.ExecuteNonQuery(EnableByIdClienteStatement, System.Data.CommandType.StoredProcedure, parametros);
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        /// <summary>
        /// Trae la información de todas las facturas habilitados.
        /// </summary>
        /// <returns>Una lista de objetos de tipo <see cref="Factura"/>> cargado con los datos de las facturas encontradas. Si no existen facturas habilitadas, retorna un null.</returns>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public List<Factura> GetAll()
        {
            try
            {
                List<Factura> facturas = null;

                using (SqlDataReader dr = SqlHelper.ExecuteReader(SelectAllStatement, System.Data.CommandType.StoredProcedure,
                    new SqlParameter[] { }))
                {
                    while (dr.Read())
                    {
                        object[] campos = new object[dr.FieldCount];
                        dr.GetSqlValues(campos);

                        //Usamos el adaptador para HIDRATAR el objeto Factura
                        facturas.Add(FacturaAdapter.Current.Adapt(campos));
                    }

                }

                return facturas;
            }
            catch (Exception ex)
            {
                //ex.HandleException();
                //ExceptionService.Current.HandleException(new DALException(ex));
                throw;
            }
        }

        /// <summary>
        /// Trae la información completa de una factura habilitado.
        /// </summary>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID de la factura habilitado.</param>
        /// <returns>Un objeto de tipo <see cref="Factura"/>> cargado con sus respectivos datos. Si no existe la factura habilitada, retorna un null.</returns> ??????????? HACER EXCEPCIÓN
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public Factura GetById(Guid id)
        {
            try
            {
                Factura factura = null;

                using (SqlDataReader dr = SqlHelper.ExecuteReader(SelectOneStatement, System.Data.CommandType.StoredProcedure,
                    new SqlParameter("@IdFactura", id)))
                {
                    if (dr.Read())
                    {
                        object[] campos = new object[dr.FieldCount];
                        dr.GetSqlValues(campos);

                        //Usamos el adaptador para HIDRATAR el objeto Factura
                        factura = FacturaAdapter.Current.Adapt(campos);
                    }

                }

                return factura;
            }
            catch (Exception ex)
            {
                //ex.HandleException();
                //ExceptionService.Current.HandleException(new DALException(ex));
                throw;
            }
        }

        /// <summary>
        /// Trae la información de todas las facturas habilitados asociados a un cliente.
        /// </summary>
        /// <returns>Una lista de objetos de tipo <see cref="Factura"/>> cargado con los datos de las facturas encontradas. Si no existen facturas habilitadas, retorna un null.</returns>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID del cliente habilitado.</param>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public List<Factura> GetListByIdCliente(Guid id)
        {
            try
            {
                List<Factura> facturas = null;

                using (SqlDataReader dr = SqlHelper.ExecuteReader(SelectByIdClienteStatement, System.Data.CommandType.StoredProcedure,
                    new SqlParameter("@IdCliente", id)))
                {
                    while (dr.Read())
                    {
                        object[] campos = new object[dr.FieldCount];
                        dr.GetSqlValues(campos);

                        //Usamos el adaptador para HIDRATAR el objeto Factura
                        facturas.Add(FacturaAdapter.Current.Adapt(campos));
                    }

                }

                return facturas;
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
        /// <param name="id"></param>
        /// <returns></returns>
        public string GetDescripcion(Guid id)
        {
            try
            {
                string desc = "";

                using (SqlDataReader dr = SqlHelper.ExecuteReader(GetDescripcionStatement, System.Data.CommandType.StoredProcedure,
                   new SqlParameter("@IdFactura", id)))
                {
                    while (dr.Read())
                    {
                        object[] campos = new object[dr.FieldCount];
                        dr.GetSqlValues(campos);

                        desc = campos[0].ToString();
                    }

                }

                return desc;
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        /// <summary>
        /// Trae la información de todas las facturas, independientemente de su estado de habilitación.
        /// </summary>
        /// <returns>Una lista de objetos de tipo <see cref="Factura"/>> cargado con los datos de las facturas encontradas. Si no existen facturas, retorna un null.</returns>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public List<Factura> GetAllIncludingDisabled()
        {
            try
            {
                List<Factura> facturas = null;

                using (SqlDataReader dr = SqlHelper.ExecuteReader(SelectAllStatement, System.Data.CommandType.StoredProcedure,
                    new SqlParameter("@IncluirDeshabilitados", true)))
                {
                    while (dr.Read())
                    {
                        object[] campos = new object[dr.FieldCount];
                        dr.GetSqlValues(campos);

                        //Usamos el adaptador para HIDRATAR el objeto Factura
                        facturas.Add(FacturaAdapter.Current.Adapt(campos));
                    }

                }

                return facturas;
            }
            catch (Exception ex)
            {
                //ex.HandleException();
                //ExceptionService.Current.HandleException(new DALException(ex));
                throw;
            }
        }

        /// <summary>
        /// Trae la información completa de una factura, independientemente de su estado de habilitación.
        /// </summary>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID de la factura.</param>
        /// <returns>Un objeto de tipo <see cref="Factura"/>> cargado con sus respectivos datos. Si no existe la factura, retorna un null.</returns> ??????????? HACER EXCEPCIÓN
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public Factura GetByIdIncludingDisabled(Guid id)
        {
            try
            {
                Factura factura = null;

                SqlParameter[] parametros = new SqlParameter[2];
                parametros[0] = new SqlParameter("@IdFactura", id);
                parametros[1] = new SqlParameter("@IncluirDeshabilitados", true);

                using (SqlDataReader dr = SqlHelper.ExecuteReader(SelectOneStatement, System.Data.CommandType.StoredProcedure,
                    parametros))
                {
                    if (dr.Read())
                    {
                        object[] campos = new object[dr.FieldCount];
                        dr.GetSqlValues(campos);

                        //Usamos el adaptador para HIDRATAR el objeto Factura
                        factura = FacturaAdapter.Current.Adapt(campos);
                    }

                }

                return factura;
            }
            catch (Exception ex)
            {
                //ex.HandleException();
                //ExceptionService.Current.HandleException(new DALException(ex));
                throw;
            }
        }

        /// <summary>
        /// Trae la información de todas las facturas habilitadas o deshabilitadas asociados a un cliente.
        /// </summary>
        /// <returns>Una lista de objetos de tipo <see cref="Factura"/>> cargado con los datos de las facturas encontradas. Si no existen facturas, retorna un null.</returns>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID del cliente.</param>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public List<Factura> GetListByIdClienteIncludingDisabled(Guid id)
        {
            try
            {
                List<Factura> facturas = null;

                SqlParameter[] parametros = new SqlParameter[2];
                parametros[0] = new SqlParameter("@IdCliente", id);
                parametros[1] = new SqlParameter("@IncluirDeshabilitados", true);

                using (SqlDataReader dr = SqlHelper.ExecuteReader(SelectByIdClienteStatement, System.Data.CommandType.StoredProcedure,
                    parametros))
                {
                    while (dr.Read())
                    {
                        object[] campos = new object[dr.FieldCount];
                        dr.GetSqlValues(campos);

                        //Usamos el adaptador para HIDRATAR el objeto Factura
                        facturas.Add(FacturaAdapter.Current.Adapt(campos));
                    }

                }

                return facturas;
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
        /// <param name="id"></param>
        /// <returns></returns>
        public string GetDescripcionIncludingDisabled(Guid id)
        {
            try
            {
                string desc = "";

                SqlParameter[] parametros = new SqlParameter[2];
                parametros[0] = new SqlParameter("@IdFactura", id);
                parametros[1] = new SqlParameter("@IncluirDeshabilitados", true);

                using (SqlDataReader dr = SqlHelper.ExecuteReader(GetDescripcionStatement, System.Data.CommandType.StoredProcedure,
                   parametros))
                {
                    while (dr.Read())
                    {
                        object[] campos = new object[dr.FieldCount];
                        dr.GetSqlValues(campos);

                        desc = campos[0].ToString();
                    }

                }

                return desc;
            }
            catch (Exception ex)
            {

                throw;
            }
        }

    }

}
