using BLL.Interfaces;
using DAL.Factory;
using DAL.Interfaces.RepositoryInterfaces.Enums;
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

    public sealed class ProductoFinalSubtipoService : IGenericBusinessLogic<ProductoFinalSubtipo>
    {
        #region Singleton
        private readonly static ProductoFinalSubtipoService _instance = new ProductoFinalSubtipoService();

        public static ProductoFinalSubtipoService Current
        {
            get
            {
                return _instance;
            }
        }

        private ProductoFinalSubtipoService()
        {
            //Implent here the initialization of your singleton
        }
        #endregion

        IProductoFinalSubtipoRepository ProductoFinalSubtiporepository = FactoryDAL.Current.GetProductoFinalSubtipoRepository();

        public void Add(ProductoFinalSubtipo obj)
        {
            try
            {
                ProductoFinalSubtiporepository.Add(obj);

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
                ProductoFinalSubtiporepository.Disable(id);
            }
            //catch (ProductoFinalSubtipoNoExisteException ex)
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

        public void Update(ProductoFinalSubtipo obj)
        {
            try
            {
                ProductoFinalSubtiporepository.Update(obj);
            }
            //catch (ProductoFinalSubtipoNoExisteException ex)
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

        public List<ProductoFinalSubtipo> GetAll()
        {
            try
            {
                return ProductoFinalSubtiporepository.GetAll();
            }
            //catch (ProductoFinalSubtipoesNoExistenException ex)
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

        public ProductoFinalSubtipo GetOne(Guid id)
        {
            try
            {
                return ProductoFinalSubtiporepository.GetById(id);
            }
            //catch (ProductoFinalSubtipoNoExisteException ex)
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

        
        public List<ProductoFinalSubtipo> GetListByIdProductoFinalTipo(Guid id)
        {
            try
            {
                return ProductoFinalSubtiporepository.GetListByIdProductoFinalTipo(id);
            }
            //catch (ProductoFinalSubtipoNoExisteException ex)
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
