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

    public sealed class StockPFService : IGenericBusinessLogic<StockPF>
    {
        #region Singleton
        private readonly static StockPFService _instance = new StockPFService();

        public static StockPFService Current
        {
            get
            {
                return _instance;
            }
        }

        private StockPFService()
        {
            //Implent here the initialization of your singleton
        }
        #endregion

        IStockPFRepository stockpfrepository = FactoryDAL.Current.GetStockPFRepository();

        public void Add(StockPF obj)
        {
            try
            {
                stockpfrepository.Add(obj);
            }
            catch (Exception ex)
            {

                ExceptionService.Current.HandleException(new BLLException(ex));
                throw;
            }
        }

        //public void AsignarSucursal(Guid idstockprod, Guid idsucursal)
        //{
        //    try
        //    {
        //        stockpfrepository.AsignarSucursal(idstockprod, idsucursal);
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
                stockpfrepository.Disable(id);
            }
            //catch (StockPFNoExisteException ex)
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

        public void Update(StockPF obj)
        {
            try
            {
                stockpfrepository.Update(obj);
            }
            //catch (StockPFNoExisteException ex)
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

        public List<StockPF> GetAll()
        {
            try
            {
                return stockpfrepository.GetAll();
            }
            //catch (StocksPFNoExistenException ex)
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

        public StockPF GetOne(Guid id)
        {
            try
            {
                return stockpfrepository.GetById(id);
            }
            //catch (StockPFNoExisteException ex)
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

        public List<StockPF> GetListByIdSucursal(Guid id)
        {
            try
            {
                return stockpfrepository.GetListByIdSucursal(id);
            }
            //catch (StockPFNoExisteException ex)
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

        public List<StockPF> GetListByIdProductoFinal(Guid id)
        {
            try
            {
                return stockpfrepository.GetListByIdProductoFinal(id);
            }
            //catch (StockPFNoExisteException ex)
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
