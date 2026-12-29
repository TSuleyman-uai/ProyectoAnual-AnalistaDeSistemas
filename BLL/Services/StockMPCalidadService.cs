using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Tablas_intermedias;
using BLL.Interfaces;
using DAL.Interfaces.RepositoryInterfaces;
using DAL.Factory;
using Services.BaseService;
using Services.Domain.ServicesExceptions;

namespace BLL.Services
{

	public sealed class StockMPCalidadService : IGenericBusinessLogic<StockMPCalidad>
    {
		#region Singleton
		private readonly static StockMPCalidadService _instance = new StockMPCalidadService();

		public static StockMPCalidadService Current
		{
			get
			{
				return _instance;
			}
		}

		private StockMPCalidadService()
		{
			//Implent here the initialization of your singleton
		}
        #endregion

        IStockMPCalidadRepository stockmpcalidadrepository = FactoryDAL.Current.GetStockMPCalidadRepository();

        public void Add(StockMPCalidad obj)
        {
            try
            {
                stockmpcalidadrepository.Add(obj);
            }
            catch (Exception ex)
            {

                ExceptionService.Current.HandleException(new BLLException(ex));
                throw;
            }
        }

        public void Disable(Guid idstockmp, Guid materiaprimacalidad)
        {
            try
            {
                stockmpcalidadrepository.Disable(idstockmp, materiaprimacalidad);
            }
            catch (Exception ex)
            {

                ExceptionService.Current.HandleException(new BLLException(ex));
                throw;
            }
        }

        public void DisableByIdStockMp(Guid idstockmp)
        {
            try
            {
                stockmpcalidadrepository.DisableByIdStockMP(idstockmp);
            }
            catch (Exception ex)
            {

                ExceptionService.Current.HandleException(new BLLException(ex));
                throw;
            }
        }

        public void DisableByIdMateriaPrimaCalidad(Guid materiaprimacalidad)
        {
            try
            {
                stockmpcalidadrepository.DisableByIdMateriaPrimaCalidad(materiaprimacalidad);
            }
            catch (Exception ex)
            {

                ExceptionService.Current.HandleException(new BLLException(ex));
                throw;
            }
        }

        public void Enable(Guid idstockmp, Guid materiaprimacalidad)
        {
            try
            {
                stockmpcalidadrepository.Enable(idstockmp, materiaprimacalidad);
            }
            catch (Exception ex)
            {

                ExceptionService.Current.HandleException(new BLLException(ex));
                throw;
            }
        }

        public void EnableByIdStockMp(Guid idstockmp)
        {
            try
            {
                stockmpcalidadrepository.EnableByIdStockMP(idstockmp);
            }
            catch (Exception ex)
            {

                ExceptionService.Current.HandleException(new BLLException(ex));
                throw;
            }
        }

        public void EnableByIdMateriaPrimaCalidad(Guid materiaprimacalidad)
        {
            try
            {
                stockmpcalidadrepository.EnableByIdMateriaPrimaCalidad(materiaprimacalidad);
            }
            catch (Exception ex)
            {

                ExceptionService.Current.HandleException(new BLLException(ex));
                throw;
            }
        }


        public void Update(StockMPCalidad obj)
        {
            aaaaaaaaaaaaaaaaaaaaa
        }

        public List<StockMPCalidad> GetAll()
        {
            aaaaaaaaaaaaaaaaaaaaaa
        }

        public StockMPCalidad GetOne(Guid id)
        {
            aaaaaaaaaaaaaaaaaaaaa
        }
    }

}
