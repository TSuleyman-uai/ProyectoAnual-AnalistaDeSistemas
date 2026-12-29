using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Tablas_intermedias;
using BLL.Interfaces;
using DAL.Interfaces.RepositoryInterfaces;
using DAL.Factory;
using Services.BaseService;
using Services.Domain.ServicesExceptions;

namespace BLL.Services
{

    public sealed class ProductoFinalMedidasService : IGenericBusinessLogic<ProductoFinalMedidas>
    {
        #region Singleton
        private readonly static ProductoFinalMedidasService _instance = new ProductoFinalMedidasService();

        public static ProductoFinalMedidasService Current
        {
            get
            {
                return _instance;
            }
        }

        private ProductoFinalMedidasService()
        {
            //Implent here the initialization of your singleton
        }
        #endregion

        IProductoFinalMedidasRepository pfmedidasrepository = FactoryDAL.Current.GetProductoFinalMedidasRepository();

        public void Add(ProductoFinalMedidas obj)
        {
            try
            {
                pfmedidasrepository.Add(obj);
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
                pfmedidasrepository.Disable(id);
            }
            //catch (MedidaExisteException ex)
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

        public void Update(ProductoFinalMedidas obj)
        {
            try
            {
                pfmedidasrepository.Update(obj);
            }
            //catch (MedidaExisteException ex)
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

        public List<ProductoFinalMedidas> GetAll()
        {
            try
            {
                return pfmedidasrepository.GetAll();
            }
            //catch (MedidasExistenException ex)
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

        public ProductoFinalMedidas GetOne(Guid id)
        {
            try
            {
                return pfmedidasrepository.GetById(id);
            }
            //catch (MedidasExistenException ex)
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

        public List<ProductoFinalMedidas> GetListByIdProductoFinal(Guid id)
        {
            try
            {
                return pfmedidasrepository.GetListByIdProductoFinal(id);
            }
            //catch (MedidasExistenException ex)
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

        public List<ProductoFinalMedidas> GetListByIdMedida(Guid id)
        {
            try
            {
                return pfmedidasrepository.GetListByIdMedida(id);
            }
            //catch (MedidasExistenException ex)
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

        public List<ProductoFinalMedidas> CrearListadoMedidas(ProductoFinal obj)
        {
            List<ProductoFinalMedidas> listado = new List<ProductoFinalMedidas>();

            if (obj.Medidas?.Any() == true)
            {
                foreach (var medida in obj.Medidas)
                {
                    ProductoFinalMedidas prodmedida = new ProductoFinalMedidas
                    {
                        IdProductoFinalMedidas = Guid.NewGuid(),
                        Producto = obj,
                        Medida = medida
                    };
                    listado.Add(prodmedida);
                }
                
                foreach (var prodmedida in listado)
                {
                    Add(prodmedida);
                }
            }

            return listado;
        }
    }


}
