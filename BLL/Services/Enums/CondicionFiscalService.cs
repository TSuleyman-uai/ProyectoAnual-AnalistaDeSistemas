using BLL.Interfaces;
using DAL.Factory;
using DAL.Interfaces;
using Domain.Enums;
using Services.BaseService;
using Services.Domain.ServicesExceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.Services.Enums
{

    public sealed class CondicionFiscalService : IGenericBusinessLogic<CondicionFiscal>
    {
        #region Singleton
        private readonly static CondicionFiscalService _instance = new CondicionFiscalService();

        public static CondicionFiscalService Current
        {
            get
            {
                return _instance;
            }
        }

        private CondicionFiscalService()
        {
            //Implent here the initialization of your singleton
        }
        #endregion

        IGenericRepository<CondicionFiscal> condicionfiscalRepository = FactoryDAL.Current.GetCondicionFiscalRepository();

        public void Add(CondicionFiscal obj)
        {
            try
            {
                condicionfiscalRepository.Add(obj);

            }
            catch (Exception ex)
            {

                ExceptionService.Current.HandleException(new BLLException(ex));
                throw;
            }
        }

        public void Disable(Guid id)
        {
            try
            {
                condicionfiscalRepository.Disable(id);
            }
            //catch (CondicionFiscalNoExisteException ex)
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

        public void Update(CondicionFiscal obj)
        {
            try
            {
                condicionfiscalRepository.Update(obj);
            }
            //catch (CondicionFiscalNoExisteException ex)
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

        public List<CondicionFiscal> GetAll()
        {
            try
            {
                return condicionfiscalRepository.GetAll();
            }
            //catch (CondicionFiscalNoExisteException ex)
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

        public CondicionFiscal GetOne(Guid id)
        {
            try
            {
                return condicionfiscalRepository.GetById(id);
            }
            //catch (CondicionFiscalNoExisteException ex)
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

        // IdCondicionFiscal
        //public List<CondicionFiscal> GetListByIdCondicionFiscal(Guid id)
        //{
        //    try
        //    {
        //        return condicionfiscalRepository.GetListByIdCondicionFiscal(id);
        //    }
        //    //catch (CondicionFiscalNoExisteException ex)
        //    //{
        //    //    ExceptionService.Current.HandleException(ex);
        //    //    throw;
        //    //}
        //    catch (Exception ex)
        //    {

        //        ExceptionService.Current.HandleException(new BLLException(ex));
        //        throw;
        //    }
        //}
    }

}
