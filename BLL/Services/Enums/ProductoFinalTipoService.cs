using BLL.Interfaces;
using DAL.Factory;
using DAL.Interfaces;
using Domain.Enums;
using Services.BaseService;
using Services.Domain.ServicesExceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.Services.Enums
{

    public sealed class ProductoFinalTipoService : IGenericBusinessLogic<ProductoFinalTipo>
    {
        #region Singleton
        private readonly static ProductoFinalTipoService _instance = new ProductoFinalTipoService();

        public static ProductoFinalTipoService Current
        {
            get
            {
                return _instance;
            }
        }

        private ProductoFinalTipoService()
        {
            //Implent here the initialization of your singleton
        }
        #endregion

        IGenericRepository<ProductoFinalTipo> ProductoFinalTiporepository = FactoryDAL.Current.GetProductoFinalTipoRepository();

        public void Add(ProductoFinalTipo obj)
        {
            try
            {
                ProductoFinalTiporepository.Add(obj);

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
                ProductoFinalTiporepository.Disable(id);
            }
            //catch (ProductoFinalTipoNoExisteException ex)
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

        public void Update(ProductoFinalTipo obj)
        {
            try
            {
                ProductoFinalTiporepository.Update(obj);
            }
            //catch (ProductoFinalTipoNoExisteException ex)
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

        public List<ProductoFinalTipo> GetAll()
        {
            try
            {
                return ProductoFinalTiporepository.GetAll();
            }
            //catch (ProductoFinalTipoesNoExistenException ex)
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

        public ProductoFinalTipo GetOne(Guid id)
        {
            try
            {
                return ProductoFinalTiporepository.GetById(id);
            }
            //catch (ProductoFinalTipoNoExisteException ex)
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
