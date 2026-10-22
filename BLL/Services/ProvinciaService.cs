using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BLL.BusinessExceptions;
using BLL.Interfaces;
using DAL.Factory;
using DAL.Interfaces;
using Domain;
using Services.BaseService;
using Services.Domain.ServicesExceptions; //Esto ocurre porque toma el BLLException de Service, pero debería tomar de BLL.

namespace BLL.Services
{

    public sealed class ProvinciaService : IGenericBusinessLogic<Provincia>
    {
        #region Singleton
        private readonly static ProvinciaService _instance = new ProvinciaService();

        public static ProvinciaService Current
        {
            get
            {
                return _instance;
            }
        }

        private ProvinciaService()
        {
            //Implent here the initialization of your singleton
        }
        #endregion

        IGenericRepository<Provincia> provinciarepository = FactoryDAL.Current.GetProvinciaRepository();

        public void Add(Provincia obj)
        {
            try
            {
                provinciarepository.Add(obj);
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
                provinciarepository.Disable(id);
            }
            //catch (ProvinciaNoExisteException ex)
            //{
            //    ExceptionService.Current.HandleException(ex);
            //    throw;
            //}
            catch (Exception ex)
            {

                throw;
            }
        }

        public void Update(Provincia obj)
        {
            try
            {
                provinciarepository.Update(obj);
            }
            //catch (ProvinciaNoExisteException ex)
            //{
            //    ExceptionService.Current.HandleException(ex);
            //    throw;
            //}
            catch (Exception ex)
            {

                throw;
            }
        }

        public List<Provincia> GetAll()
        {
            try
            {
                return provinciarepository.GetAll();
            }
            //catch (ProvinciasNoExistenException ex)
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

        public Provincia GetOne(Guid id)
        {
            try
            {
                return provinciarepository.GetById(id);
            }
            //catch (ProvinciaNoExisteException ex)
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
