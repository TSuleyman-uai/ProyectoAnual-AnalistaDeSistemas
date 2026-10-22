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

    public sealed class ProductoFinalService : IGenericBusinessLogic<ProductoFinal>
    {
        #region Singleton
        private readonly static ProductoFinalService _instance = new ProductoFinalService();

        public static ProductoFinalService Current
        {
            get
            {
                return _instance;
            }
        }

        private ProductoFinalService()
        {
            //Implent here the initialization of your singleton
        }
        #endregion

        IProductoFinalRepository productofinalrepository = FactoryDAL.Current.GetProductoFinalRepository();

        public void Add(ProductoFinal obj)
        {
            try
            {
                productofinalrepository.Add(obj);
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
                productofinalrepository.Disable(id);
            }
            //catch (ProductoFinalNoExisteException ex)
            //{
            //    ExceptionService.Current.HandleException(ex);
            //    throw;
            //}
            catch (Exception ex)
            {

                throw;
            }
        }

        public void Update(ProductoFinal obj)
        {
            try
            {
                productofinalrepository.Update(obj);
            }
            //catch (ProductoFinalNoExisteException ex)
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

        public List<ProductoFinal> GetAll()
        {
            try
            {
                return productofinalrepository.GetAll();
            }
            //catch (ProductosFinalesNoExistenException ex)
            //{
            //    ExceptionService.Current.HandleException(ex);
            //    throw;
            //}
            catch (Exception ex)
            {

                throw;
            }
        }

        public ProductoFinal GetOne(Guid id)
        {
            try
            {
                return productofinalrepository.GetById(id);
            }
            //catch (ProductoFinalNoExisteException ex)
            //{
            //    ExceptionService.Current.HandleException(ex);
            //    throw;
            //}
            catch (Exception ex)
            {

                throw;
            }
        }

        public List<ProductoFinal> GetListByIdMedida(Guid id)
        {
            try
            {
                return productofinalrepository.GetListByIdMedida(id);
            }
            //catch (ProductosFinalesNoExistenException ex)
            //{
            //    ExceptionService.Current.HandleException(ex);
            //    throw;
            //}
            catch (Exception ex)
            {

                throw;
            }
        }

        public List<ProductoFinal> GetListByIdProductoFinalTipo(Guid id)
        {
            try
            {
                return productofinalrepository.GetListByIdProductoFinalTipo(id);
            }
            //catch (ProductosFinalesNoExistenException ex)
            //{
            //    ExceptionService.Current.HandleException(ex);
            //    throw;
            //}
            catch (Exception ex)
            {

                throw;
            }
        }

        public List<ProductoFinal> GetListByIdProductoFinalSubtipo(Guid id)
        {
            try
            {
                return productofinalrepository.GetListByIdProductoFinalSubtipo(id);
            }
            //catch (ProductosFinalesNoExistenException ex)
            //{
            //    ExceptionService.Current.HandleException(ex);
            //    throw;
            //}
            catch (Exception ex)
            {

                throw;
            }
        }

        public List<ProductoFinal> GetListBySelectByNombreYColor(string nombreYColor)
        {
            try
            {
                return productofinalrepository.GetListBySelectByNombreYColor(nombreYColor);
            }
            //catch (ProductosFinalesNoExistenException ex)
            //{
            //    ExceptionService.Current.HandleException(ex);
            //    throw;
            //}
            catch (Exception ex)
            {

                throw;
            }
        }

    }


}
