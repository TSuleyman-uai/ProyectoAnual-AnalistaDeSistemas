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

    public sealed class FacturaService : IGenericBusinessLogic<Factura>
    {
        #region Singleton
        private readonly static FacturaService _instance = new FacturaService();

        public static FacturaService Current
        {
            get
            {
                return _instance;
            }
        }

        private FacturaService()
        {
            //Implent here the initialization of your singleton
        }
        #endregion

        IFacturaRepository facturarepository = FactoryDAL.Current.GetFacturaRepository();

        public void Add(Factura obj)
        {
            try
            {
                facturarepository.Add(obj);
                // Recordar que después de esto hay que hacer todos los FacturaDetalle y asignárselo a esta nueva factura.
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
                FacturaDetalleService.Current.DisableByIdFactura(id);
                facturarepository.Disable(id);
            }
            //catch (FacturaNoExisteException ex)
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

        public void Update(Factura obj)
        {
            try
            {
                facturarepository.Update(obj);

                //foreach (var detalle in obj.DetalleProductos)
                //{
                //    FacturaDetalleService.Current.Update(detalle);
                //}
            }
            //catch (FacturaNoExisteException ex)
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

        public List<Factura> GetAll()
        {
            try
            {
                return facturarepository.GetAll();
            }
            //catch (FacturasNoExistenException ex)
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

        public Factura GetOne(Guid id)
        {
            try
            {
                return facturarepository.GetById(id);
            }
            //catch (FacturaNoExisteException ex)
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

        public List<Factura> GetListByIdCliente(Guid id)
        {
            try
            {
                return facturarepository.GetListByIdCliente(id);
            }
            //catch (FacturaNoExisteException ex)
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

        public string GetDescripcion(Guid idfactura)
        {
            try
            {
                return facturarepository.GetDescripcion(idfactura);
            }
            catch (Exception ex)
            {

                throw;
            }
        }
    }


}
