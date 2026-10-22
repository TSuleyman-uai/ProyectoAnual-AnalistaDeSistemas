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

    public sealed class OrdenCompraDetalleService : IGenericBusinessLogic<OrdenCompraDetalle>
    {
        #region Singleton
        private readonly static OrdenCompraDetalleService _instance = new OrdenCompraDetalleService();

        public static OrdenCompraDetalleService Current
        {
            get
            {
                return _instance;
            }
        }

        private OrdenCompraDetalleService()
        {
            //Implent here the initialization of your singleton
        }
        #endregion

        IOrdenCompraDetalleRepository ordencompradetalle = FactoryDAL.Current.GetOrdenCompraDetalleRepository();

        public void Add(OrdenCompraDetalle obj)
        {
            try
            {
                ordencompradetalle.Add(obj);
            }
            catch (Exception ex)
            {

                ExceptionService.Current.HandleException(new BLLException(ex));
                throw;
            }
        }

        //public void AsignarOrdenCompra(Guid idocdetalle, Guid idoc)
        //{
        //    try
        //    {
        //        ordencompradetalle.AsignarOrdenCompra(idocdetalle, idoc);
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
                ordencompradetalle.Disable(id);
            }
            //catch (OrdenCompraDetalleNoExisteException ex)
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

        public void DisableByIdOrdenCompra(Guid id)
        {
            try
            {
                ordencompradetalle.DisableByIdOrdenCompra(id);
            }
            //catch (OrdenCompraDetalleNoExisteException ex)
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

        public void Update(OrdenCompraDetalle obj)
        {
            try
            {
                ordencompradetalle.Update(obj);
            }
            //catch (OrdenCompraDetalleNoExisteException ex)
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

        public List<OrdenCompraDetalle> GetAll()
        {
            try
            {
                return ordencompradetalle.GetAll();
            }
            //catch (OrdenesCompraDetalleNoExistenException ex)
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

        public OrdenCompraDetalle GetOne(Guid id)
        {
            try
            {
                return ordencompradetalle.GetById(id);
            }
            //catch (OrdenCompraDetalleNoExisteException ex)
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

        // IdMateriaPrima o IdOrdenCompra
        public List<OrdenCompraDetalle> GetListByIdProveedorMercaderia(Guid id)
        {
            try
            {
                return ordencompradetalle.GetListByIdProveedorMercaderia(id);
            }
            //catch (OrdenCompraDetalleNoExisteException ex)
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

        public List<OrdenCompraDetalle> GetListByIdOrdenCompra(Guid id)
        {
            try
            {
                return ordencompradetalle.GetListByIdOrdenCompra(id);
            }
            //catch (OrdenCompraDetalleNoExisteException ex)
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
