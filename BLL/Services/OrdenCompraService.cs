using System;
using System.Collections.Generic;
using System.Configuration;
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

    public sealed class OrdenCompraService : IGenericBusinessLogic<OrdenCompra>
    {
        #region Singleton
        private readonly static OrdenCompraService _instance = new OrdenCompraService();

        public static OrdenCompraService Current
        {
            get
            {
                return _instance;
            }
        }

        private OrdenCompraService()
        {
            //Implent here the initialization of your singleton
        }
        #endregion

        IOrdenCompraRepository ordencomprarepository = FactoryDAL.Current.GetOrdenCompraRepository();

        public void Add(OrdenCompra obj)
        {
            try
            {
                ordencomprarepository.Add(obj);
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
                OrdenCompraDetalleService.Current.DisableByIdOrdenCompra(id);
                ordencomprarepository.Disable(id);
            }
            //catch (OrdenCompraNoExisteException ex)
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

        public void Update(OrdenCompra obj)
        {
            try
            {
                ordencomprarepository.Update(obj);
            }
            //catch (OrdenCompraNoExisteException ex)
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

        public List<OrdenCompra> GetAll()
        {
            try
            {
                return ordencomprarepository.GetAll();
            }
            //catch (OrdenesCompraNoExistenException ex)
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

        public OrdenCompra GetOne(Guid id)
        {
            try
            {
                return ordencomprarepository.GetById(id);
            }
            //catch (OrdenCompraNoExisteException ex)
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

        // IdEmpleado o IdProveedor
        public List<OrdenCompra> GetListByIdProveedor(Guid id)
        {
            try
            {
                return ordencomprarepository.GetListByIdProveedor(id);
            }
            //catch (OrdenCompraNoExisteException ex)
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

        public List<OrdenCompra> GetListByIdEmpleado(Guid id)
        {
            try
            {
                return ordencomprarepository.GetListByIdEmpleado(id);
            }
            //catch (OrdenCompraNoExisteException ex)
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

        public decimal CalcularSubtotal(List<OrdenCompraDetalle> detalle)
        {
            decimal resultado = 0;

            foreach(var det in detalle)
            {
                resultado += det.SubtotalDetalle;
            }

            return resultado;
        }

        public decimal CalcularSubtotalIVA(decimal subtotal, decimal iva)
        {
            return subtotal + (subtotal * iva / 100);
        }

        public string GetDescripcion(Guid idoc)
        {
            try
            {
                return ordencomprarepository.GetDescripcion(idoc);
            }
            catch (Exception ex)
            {

                throw;
            }
        }
    }


}
