using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BLL.BusinessExceptions;
using BLL.Interfaces;
using DAL.Factory;
using DAL.Interfaces.RepositoryInterfaces;
using Domain;
using Services.BaseService;
using Services.Domain.ServicesExceptions; //Esto ocurre porque toma el BLLException de Service, pero debería tomar de BLL.

namespace BLL.Services
{

    public sealed class StockMPService : IGenericBusinessLogic<StockMP>
    {
        #region Singleton
        private readonly static StockMPService _instance = new StockMPService();

        public static StockMPService Current
        {
            get
            {
                return _instance;
            }
        }

        private StockMPService()
        {
            //Implent here the initialization of your singleton
        }
        #endregion

        IStockMPRepository stockmprepository = FactoryDAL.Current.GetStockMPRepository();

        public void Add(StockMP obj)
        {
            try
            {
                stockmprepository.Add(obj);
            }
            catch (Exception ex)
            {

                ExceptionService.Current.HandleException(new BLLException(ex));
                throw;
            }
        }

        //public void AsignarSucursal(Guid idstockmp, Guid idsucursal)
        //{
        //    try
        //    {
        //        stockmprepository.AsignarSucursal(idstockmp, idsucursal);
        //    }
        //    catch (Exception ex)
        //    {

        //        ExceptionService.Current.HandleException(new BLLException(ex));
        //        throw;
        //    }
        //}

        public void Disable(Guid id)
        {
            try
            {
                stockmprepository.Disable(id);
            }
            //catch (StockMPNoExisteException ex)
            //{
            //    ExceptionService.Current.HandleException(ex);
            //    throw;
            //}
            catch (Exception ex)
            {

                ExceptionService.Current.HandleException(new BLLException(ex));
                throw;
            }
        }

        public void DisableByIdMateriaPrima(Guid id)
        {
            try
            {
                stockmprepository.DisableByIdMateriaPrima(id);
            }
            //catch (StockMPNoExisteException ex)
            //{
            //    ExceptionService.Current.HandleException(ex);
            //    throw;
            //}
            catch (Exception ex)
            {

                ExceptionService.Current.HandleException(new BLLException(ex));
                throw;
            }
        }

        public void Update(StockMP obj)
        {
            try
            {
                stockmprepository.Update(obj);
            }
            //catch (StockMPNoExisteException ex)
            //{
            //    ExceptionService.Current.HandleException(ex);
            //    throw;
            //}
            catch (Exception ex)
            {

                ExceptionService.Current.HandleException(new BLLException(ex));
                throw;
            }
        }

        public List<StockMP> GetAll()
        {
            try
            {
                return stockmprepository.GetAll();
            }
            //catch (StocksMPNoExistenException ex)
            //{
            //    ExceptionService.Current.HandleException(ex);
            //    throw;
            //}
            catch (Exception ex)
            {

                ExceptionService.Current.HandleException(new BLLException(ex));
                throw;
            }
        }

        public StockMP GetOne(Guid id)
        {
            try
            {
               return stockmprepository.GetById(id);
            }
            //catch (StockMPNoExisteException ex)
            //{
            //    ExceptionService.Current.HandleException(ex);
            //    throw;
            //}
            catch (Exception ex)
            {

                ExceptionService.Current.HandleException(new BLLException(ex));
                throw;
            }
        }

        public List<StockMP> GetListByIdSucursal(Guid id)
        {
            try
            {
                return stockmprepository.GetListByIdSucursal(id);
            }
            //catch (StockMPNoExisteException ex)
            //{
            //    ExceptionService.Current.HandleException(ex);
            //    throw;
            //}
            catch (Exception ex)
            {

                ExceptionService.Current.HandleException(new BLLException(ex));
                throw;
            }
        }

        public List<StockMP> GetListByIdMateriaPrima(Guid id)
        {
            try
            {
                return stockmprepository.GetListByIdMateriaPrima(id);
            }
            //catch (StockMPNoExisteException ex)
            //{
            //    ExceptionService.Current.HandleException(ex);
            //    throw;
            //}
            catch (Exception ex)
            {

                ExceptionService.Current.HandleException(new BLLException(ex));
                throw;
            }
        }
    }


}
