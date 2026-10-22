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

    public sealed class PresupuestoDetalleService : IGenericBusinessLogic<PresupuestoDetalle>
    {
        #region Singleton
        private readonly static PresupuestoDetalleService _instance = new PresupuestoDetalleService();

        public static PresupuestoDetalleService Current
        {
            get
            {
                return _instance;
            }
        }

        private PresupuestoDetalleService()
        {
            //Implent here the initialization of your singleton
        }
        #endregion

        IPresupuestoDetalleRepository presupuestodetallerepository = FactoryDAL.Current.GetPresupuestoDetalleRepository();

        public void Add(PresupuestoDetalle obj)
        {
            try
            {
                presupuestodetallerepository.Add(obj);
            }
            catch (Exception ex)
            {

                ExceptionService.Current.HandleException(new BLLException(ex));
                throw;
            }
        }

        //public void AsignarPresupuesto(Guid idpresupuestodetalle, Guid idpresupuesto)
        //{
        //    try
        //    {
        //        presupuestodetallerepository.AsignarPresupuesto(idpresupuestodetalle, idpresupuesto);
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
                presupuestodetallerepository.Disable(id);
            }
            //catch (PresupuestoDetalleNoExisteException ex)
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

        public void Update(PresupuestoDetalle obj)
        {
            try
            {
                presupuestodetallerepository.Update(obj);
            }
            //catch (PresupuestoDetalleNoExisteException ex)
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

        public List<PresupuestoDetalle> GetAll()
        {
            try
            {
               return presupuestodetallerepository.GetAll();
            }
            //catch (PresupuestosDetalleNoExistenException ex)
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

        public PresupuestoDetalle GetOne(Guid id)
        {
            try
            {
                return presupuestodetallerepository.GetById(id);
            }
            //catch (PresupuestoDetalleNoExisteException ex)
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

        // IdPresupuesto o IdProveedor
        public List<PresupuestoDetalle> GetListByIdProveedorMercaderia(Guid id)
        {
            try
            {
                return presupuestodetallerepository.GetListByIdProveedorMercaderia(id);
            }
            //catch (PresupuestoDetalleNoExisteException ex)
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

        public List<PresupuestoDetalle> GetListByIdPresupuesto(Guid id)
        {
            try
            {
                return presupuestodetallerepository.GetListByIdPresupuesto(id);
            }
            //catch (PresupuestoDetalleNoExisteException ex)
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
