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

    public sealed class MedidaService : IGenericBusinessLogic<Medida>
    {
        #region Singleton
        private readonly static MedidaService _instance = new MedidaService();

        public static MedidaService Current
        {
            get
            {
                return _instance;
            }
        }

        private MedidaService()
        {
            //Implent here the initialization of your singleton
        }
        #endregion

        IMedidaRepository medidarepository = FactoryDAL.Current.GetMedidaRepository();

        public void Add(Medida obj)
        {
            try
            {
                medidarepository.Add(obj);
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
                medidarepository.Disable(id);
            }
            //catch (MedidaExisteException ex)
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

        public void Update(Medida obj)
        {
            try
            {
                medidarepository.Update(obj);
            }
            //catch (MedidaExisteException ex)
            //{
            //    ExceptionService.Current.HandleException(ex);
            //    throw;
            //}
            catch (Exception ex)
            {

                ExceptionService.Current.HandleException(new BLLException(ex));
            }
        }

        public List<Medida> GetAll()
        {
            try
            {
                return medidarepository.GetAll();
            }
            //catch (MedidasExistenException ex)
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

        public Medida GetOne(Guid id)
        {
            try
            {
                return medidarepository.GetById(id);
            }
            //catch (MedidaExisteException ex)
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

        public List<Medida> GetListByIdProductoFinal(Guid id)
        {
            try
            {
                return medidarepository.GetListByIdProductoFinal(id);
            }
            //catch (MedidasExistenException ex)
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
