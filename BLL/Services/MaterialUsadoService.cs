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

    public sealed class MaterialUsadoService : IGenericBusinessLogic<MaterialUsado>
    {
        #region Singleton
        private readonly static MaterialUsadoService _instance = new MaterialUsadoService();

        public static MaterialUsadoService Current
        {
            get
            {
                return _instance;
            }
        }

        private MaterialUsadoService()
        {
            //Implent here the initialization of your singleton
        }
        #endregion

        IMaterialUsadoRepository materialusadorepository = FactoryDAL.Current.GetMaterialUsadoRepository();

        public void Add(MaterialUsado obj)
        {
            try
            {
                materialusadorepository.Add(obj);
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
                materialusadorepository.Disable(id);
            }
            //catch (MaterialUsadoNoExisteException ex)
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

        public void Update(MaterialUsado obj)
        {
            try
            {
                materialusadorepository.Update(obj);
            }
            //catch (MaterialUsadoNoExisteException ex)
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

        public List<MaterialUsado> GetAll()
        {
            try
            {
                return materialusadorepository.GetAll();
            }
            //catch (MaterialesUsadosNoExistenException ex)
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

        public MaterialUsado GetOne(Guid id)
        {
            try
            {
                return materialusadorepository.GetById(id);
            }
            //catch (MaterialUsadoNoExisteException ex)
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

        public List<MaterialUsado> GetListByIdMateriaPrima(Guid id)
        {
            try
            {
                return materialusadorepository.GetListByIdMateriaPrima(id);
            }
            //catch (MaterialUsadoNoExisteException ex)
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

        public List<MaterialUsado> GetListByIdProductoFinal(Guid id)
        {
            try
            {
                return materialusadorepository.GetListByIdProductoFinal(id);
            }
            //catch (MaterialUsadoNoExisteException ex)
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

        //public void AsignarProductoFinal(Guid idmaterialusado, Guid idproductofinal)
        //{
        //    try
        //    {
        //        materialusadorepository.AsignarProductoFinal(idmaterialusado, idproductofinal);
        //    }
        //    //catch (MaterialUsadoNoExisteException ex)
        //    //{
        //    //    ExceptionService.Current.HandleException(ex);
        //    //    throw;
        //    //}
        //    catch (Exception ex)
        //    {

        //        ExceptionService.Current.HandleException(new BLLException(ex));
        //        throw;
        //    }
        //}
    }


}
