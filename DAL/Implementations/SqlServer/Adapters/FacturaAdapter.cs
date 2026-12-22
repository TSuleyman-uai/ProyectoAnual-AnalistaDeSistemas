using DAL.Interfaces;
using Domain;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Implementations.SqlServer.Adapters
{
    /// <summary>
    /// Implementación del patrón Adapter encargada de construir objetos de tipo <see cref="Factura"/> a partir de la información obtenida de la base de datos.
    /// </summary>
    internal sealed class FacturaAdapter : IGenericAdapter<Factura>
    {
        #region Singleton
        /// <summary>
        /// Instancia única del adaptador.
        /// </summary>
        /// <remarks>
        /// Implementa el patrón de diseño Singleton para garantizar que exista una única instancia de <see cref="FacturaAdapter"/> durante todo el ciclo de vida de la aplicación.
        /// </remarks>
        private readonly static FacturaAdapter _instance = new FacturaAdapter();

        /// <summary>
        /// Obtiene la instancia única del adaptador de facturas.
        /// </summary>
        public static FacturaAdapter Current
        {
            get
            {
                return _instance;
            }
        }

        /// <summary>
        /// Constructor privado para evitar la creación de instancias externas.
        /// </summary>
        private FacturaAdapter()
        {
            //Implent here the initialization of your singleton
        }
        #endregion

        /// <summary>
        /// Adapta la información obtenida de la base de datos a un objeto de tipo <see cref="Factura"/>.
        /// </summary>
        /// <param name="obj">Datos recuperados de la consulta SQL.</param>
        /// <returns> Un objeto de tipo <see cref="Factura"/>.</returns>
        public Factura Adapt(object[] obj)
        {
            try
            {
                return new Factura()
                {
                    IdFactura = Guid.Parse(obj[(int)FACTURACOLUMNA.idfactura].ToString()),
                    Codigo = (obj[(int)FACTURACOLUMNA.idfactura].ToString()),
                    FechaEmision = Convert.ToDateTime(obj[(int)FACTURACOLUMNA.fechaemision]),
                    CAE = Convert.ToInt64(obj[(int)FACTURACOLUMNA.cae]),
                    FechaVencimiento = Convert.ToDateTime(obj[(int)FACTURACOLUMNA.fechavencimiento]),
                    EmpresaDatos = EmpresaDatosHistoricosSqlServerRepository.Current.GetById(Guid.Parse(obj[(int)FACTURACOLUMNA.idempresadatoshistoricos].ToString())),
                    Cliente = ClienteSqlServerRepository.Current.GetById(Guid.Parse(obj[(int)FACTURACOLUMNA.idcliente].ToString())),
                    CondVenta = obj[(int)FACTURACOLUMNA.condventa].ToString(),
                    DetalleProductos = FacturaDetalleSqlServerRepository.Current.GetListByIdFactura(Guid.Parse(obj[(int)FACTURACOLUMNA.idfactura].ToString())),
                    SubtotalFact = Convert.ToDecimal(obj[(int)FACTURACOLUMNA.subtotalfact]),
                    PorcentajeBonificacion = Convert.ToDecimal(obj[(int)FACTURACOLUMNA.porcenboniffact]),
                    BonifFact = Convert.ToDecimal(obj[(int)FACTURACOLUMNA.boniffact]),
                    Total = Convert.ToDecimal(obj[(int)FACTURACOLUMNA.total]),
                    Moneda = obj[(int)FACTURACOLUMNA.moneda].ToString()
                };
                //Factura fac = new Factura();
                //fac.IdFactura = Guid.Parse(obj[(int)FACTURACOLUMNA.idfactura].ToString());
                //fac.Numero = Int32.Parse(obj[(int)FACTURACOLUMNA.numero].ToString());
                //fac.FechaEmision = DateTime.Parse(obj[(int)FACTURACOLUMNA.fechaemision].ToString());
                //fac.CAE = Int64.Parse(obj[(int)FACTURACOLUMNA.cae].ToString());
                //fac.FechaVencimiento = DateTime.Parse(obj[(int)FACTURACOLUMNA.fechavencimiento].ToString());
                //fac.EmpresaDatos = EmpresaDatosHistoricosSqlServerRepository.Current.GetById(Guid.Parse(obj[(int)FACTURACOLUMNA.idempresadatoshistoricos].ToString())),
                //fac.Cliente = ClienteSqlServerRepository.Current.GetById(Guid.Parse(obj[(int)FACTURACOLUMNA.cliente].ToString()));
                //fac.CondVenta = obj[(int)FACTURACOLUMNA.condventa].ToString();
                //fac.DetalleProductos = FacturaDetalleSqlServerRepository.Current.GetListByIdFactura(Guid.Parse(obj[(int)FACTURACOLUMNA.idfactura].ToString()));
                //fac.SubtotalFact = Int32.Parse(obj[(int)FACTURACOLUMNA.subtotalfact].ToString());
                //fac.PorcenBonifFact = Convert.ToSingle(obj[(int)FACTURACOLUMNA.porcenboniffact].ToString());
                //fac.BonifFact = Convert.ToSingle(obj[(int)FACTURACOLUMNA.boniffact].ToString());
                //fac.Total = Single.Parse(obj[(int)FACTURACOLUMNA.total].ToString());
                //fac.Moneda = obj[(int)FACTURACOLUMNA.moneda].ToString();

                //return fac;
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        /// <summary>
        /// Representa la posición de cada dato del factura dentro del vector de datos obtenido de la base de datos.
        /// </summary>
        /// <remarks>El orden de los elementos debe coincidir con el orden de las columnas devueltas por el stored procedure correspondiente.</remarks>
        public enum FACTURACOLUMNA
        {
            idfactura,
            codigo,
            fechaemision,
            idempresadatoshistoricos,
            cae,
            fechavencimiento,
            idcliente,
            condivacliente,
            condventa,
            subtotalfact,
            porcenboniffact,
            boniffact,
            total,
            moneda

        }

    }
}
