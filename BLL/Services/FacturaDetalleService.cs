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

    public sealed class FacturaDetalleService : IGenericBusinessLogic<FacturaDetalle>
    {
        #region Singleton
        private readonly static FacturaDetalleService _instance = new FacturaDetalleService();

        public static FacturaDetalleService Current
        {
            get
            {
                return _instance;
            }
        }

        private FacturaDetalleService()
        {
            //Implent here the initialization of your singleton
        }
        #endregion

        IFacturaDetalleRepository facturadetallerepository = FactoryDAL.Current.GetFacturaDetalleRepository();

        public void Add(FacturaDetalle obj)
        {
            try
            {
                facturadetallerepository.Add(obj);
            }
            catch (Exception ex)
            {

                ExceptionService.Current.HandleException(new BLLException(ex));
                throw;
            }
        }

        //public void AsignarFactura(Guid idfacturadetalle, Guid idfactura)
        //{
        //    try
        //    {
        //        facturadetallerepository.AsignarFactura(idfacturadetalle, idfactura);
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
                facturadetallerepository.Disable(id);
            }
            //catch (FacturaDetalleNoExisteException ex)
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

        public void DisableByIdFactura(Guid id)
        {
            try
            {
                facturadetallerepository.DisableByIdFactura(id);
            }
            //catch (FacturaDetalleNoExisteException ex)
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

        public void Update(FacturaDetalle obj)
        {
            try
            {
                facturadetallerepository.Update(obj);
            }
            //catch (FacturaDetalleNoExisteException ex)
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

        public List<FacturaDetalle> GetAll()
        {
            try
            {
                return facturadetallerepository.GetAll();
            }
            //catch (FacturasDetalleNoExistenException ex)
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

        public FacturaDetalle GetOne(Guid id)
        {
            try
            {
                return facturadetallerepository.GetById(id);
            }
            //catch (FacturaDetalleNoExisteException ex)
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

        public List<FacturaDetalle> GetListByIdFactura(Guid id)
        {
            try
            {
                return facturadetallerepository.GetListByIdFactura(id);
            }
            //catch (FacturaDetalleNoExisteException ex)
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

        public List<FacturaDetalle> GetListByIdProductoFinal(Guid id)
        {
            try
            {
                return facturadetallerepository.GetListByIdProductoFinal(id);
            }
            //catch (FacturaDetalleNoExisteException ex)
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

        public decimal CalcularBonificacion(decimal precio, decimal porcentaje)
        {
            try
            {
                decimal bonificacion;
                bonificacion = precio * porcentaje / 100;
                return bonificacion;
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        public decimal CalcularSubtotal(decimal precio, decimal bonificacion, decimal cantidad)
        {
            try
            {
                decimal subtotal;
                subtotal = (precio - bonificacion) * cantidad;
                return subtotal;
            }
            catch (Exception ex)
            {

                throw;
            }
        }
    }


}
