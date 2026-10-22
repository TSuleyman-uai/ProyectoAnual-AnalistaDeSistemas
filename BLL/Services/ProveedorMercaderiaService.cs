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

    public sealed class ProveedorMercaderiaService : IGenericBusinessLogic<ProveedorMercaderia>
    {
        #region Singleton
        private readonly static ProveedorMercaderiaService _instance = new ProveedorMercaderiaService();

        public static ProveedorMercaderiaService Current
        {
            get
            {
                return _instance;
            }
        }

        private ProveedorMercaderiaService()
        {
            //Implent here the initialization of your singleton
        }
        #endregion

        IProveedorMercaderiaRepository proveedormercaderiarepository = FactoryDAL.Current.GetProveedorMercaderiaRepository();

        public void Add(ProveedorMercaderia obj)
        {
            try
            {
                proveedormercaderiarepository.Add(obj);
            }
            catch (Exception ex)
            {

                ExceptionService.Current.HandleException(new BLLException(ex));
                throw;
            }
        }

        //public void AsignarProveedor(Guid idproveedormercaderia, Guid idproveedor)
        //{
        //    try
        //    {
        //        proveedormercaderiarepository.AsignarProveedor(idproveedormercaderia, idproveedor);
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
                proveedormercaderiarepository.Disable(id);
            }
            //catch (ProveedorMercaderiaNoExisteException ex)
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

        public void Update(ProveedorMercaderia obj)
        {
            try
            {
                proveedormercaderiarepository.Update(obj);
            }
            //catch (ProveedorMercaderiaNoExisteException ex)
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

        public List<ProveedorMercaderia> GetAll()
        {
            try
            {
               return proveedormercaderiarepository.GetAll();
            }
            //catch (ProveedorMercaderiasNoExistenException ex)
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

        public ProveedorMercaderia GetOne(Guid id)
        {
            try
            {
                return proveedormercaderiarepository.GetById(id);
            }
            //catch (ProveedorMercaderiaNoExisteException ex)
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

        public List<ProveedorMercaderia> GetListByIdProveedor(Guid id)
        {
            try
            {
                return proveedormercaderiarepository.GetListByIdProveedor(id);
            }
            //catch (ProveedorMercaderiaNoExisteException ex)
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
