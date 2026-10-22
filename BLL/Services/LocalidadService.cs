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

    public sealed class LocalidadService : IGenericBusinessLogic<Localidad>
    {
        #region Singleton
        private readonly static LocalidadService _instance = new LocalidadService();

        public static LocalidadService Current
        {
            get
            {
                return _instance;
            }
        }

        private LocalidadService()
        {
            //Implent here the initialization of your singleton
        }
        #endregion

        ILocalidadRepository localidadrepository = FactoryDAL.Current.GetLocalidadRepository();

        public void Add(Localidad obj)
        {
            try
            {
                localidadrepository.Add(obj);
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
                localidadrepository.Disable(id);
            }
            //catch (LocalidadNoExisteException ex)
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

        public void Update(Localidad obj)
        {
            try
            {
                localidadrepository.Update(obj);
            }
            //catch (LocalidadNoExisteException ex)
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

        public List<Localidad> GetAll()
        {
            try
            {
                return localidadrepository.GetAll();
            }
            //catch (LocalidadesNoExistenException ex)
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

        public Localidad GetOne(Guid id)
        {
            try
            {
                return localidadrepository.GetById(id);
            }
            //catch (LocalidadNoExisteException ex)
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

        public List<Localidad> GetListByIdProvincia(Guid id)
        {
            try
            {
                return localidadrepository.GetListByIdProvincia(id);
            }
            //catch (LocalidadNoExisteException ex)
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
