using Services.DAL.Implementations.PlainText;
using Services.DAL.Implementations.SqlServer;
using Services.DAL.Interfaces;
using Services.Domain.Composite;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.DAL.Factory
{
    internal sealed class FactoryServices
    {
        #region Singleton
        private readonly static FactoryServices _instance = new FactoryServices();

        public static FactoryServices Current
        {
            get
            {
                return _instance;
            }
        }

        private FactoryServices()
        {
            //Implement here the initialization code
        }
        #endregion

        private String backend = ConfigurationManager.AppSettings["BackendSL"];

        public IGenericRepository<Patente> GetPatenteRepository()
        {
            switch (backend)
            {
                case "SqlServer":
                    return PatenteSqlServerRepository.Current;
                default:
                    return null;
            }
        }

        public IBitacora GetBitacoraRepository()
        {
            // Siempre va a ser PlainText
            // Acordarse de hacer la serialización
            return new BitacoraRepository();
        }
    }
}
