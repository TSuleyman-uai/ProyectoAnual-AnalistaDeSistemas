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

    public sealed class PresupuestoService : IGenericBusinessLogic<Presupuesto>
    {
        #region Singleton
        private readonly static PresupuestoService _instance = new PresupuestoService();

        public static PresupuestoService Current
        {
            get
            {
                return _instance;
            }
        }

        private PresupuestoService()
        {
            //Implent here the initialization of your singleton
        }
        #endregion

        IPresupuestoRepository presupuestorepository = FactoryDAL.Current.GetPresupuestoRepository();

        public void Add(Presupuesto obj)
        {
            try
            {
                presupuestorepository.Add(obj);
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
                presupuestorepository.Disable(id);
            }
            //catch (PresupuestoNoExisteException ex)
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

        public void Update(Presupuesto obj)
        {
            try
            {
                presupuestorepository.Update(obj);
            }
            //catch (PresupuestoNoExisteException ex)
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

        public List<Presupuesto> GetAll()
        {
            try
            {
               return presupuestorepository.GetAll();
            }
            //catch (PresupuestosNoExistenException ex)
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

        public Presupuesto GetOne(Guid id)
        {
            try
            {
                return presupuestorepository.GetById(id);
            }
            //catch (PresupuestoNoExisteException ex)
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

        // IdEmpleado
        public List<Presupuesto> GetListByIdEmpleado(Guid id)
        {
            try
            {
                return presupuestorepository.GetListByIdEmpleado(id);
            }
            //catch (PresupuestoNoExisteException ex)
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
