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

    public sealed class MedidaSubtipoService : IGenericBusinessLogic<MedidaSubtipo>
    {
        #region Singleton
        private readonly static MedidaSubtipoService _instance = new MedidaSubtipoService();

        public static MedidaSubtipoService Current
        {
            get
            {
                return _instance;
            }
        }

        private MedidaSubtipoService()
        {
            //Implent here the initialization of your singleton
        }
        #endregion

        IMedidaSubtipoRepository MedidaSubtiporepository = FactoryDAL.Current.GetMedidaSubtipoRepository();

        public void Add(MedidaSubtipo obj)
        {
            try
            {
                MedidaSubtiporepository.Add(obj);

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
                MedidaSubtiporepository.Disable(id);
            }
            //catch (MedidaSubtipoNoExisteException ex)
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

        public void Update(MedidaSubtipo obj)
        {
            try
            {
                MedidaSubtiporepository.Update(obj);
            }
            //catch (MedidaSubtipoNoExisteException ex)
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

        public List<MedidaSubtipo> GetAll()
        {
            try
            {
                return MedidaSubtiporepository.GetAll();
            }
            //catch (MedidaSubtipoesNoExistenException ex)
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

        public MedidaSubtipo GetOne(Guid id)
        {
            try
            {
                return MedidaSubtiporepository.GetById(id);
            }
            //catch (MedidaSubtipoNoExisteException ex)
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

        
        public List<MedidaSubtipo> GetListByIdMedidaTipo(Guid id)
        {
            try
            {
                return MedidaSubtiporepository.GetListByIdMedidaTipo(id);
            }
            //catch (MedidaSubtipoNoExisteException ex)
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

        public List<MedidaSubtipo> GetListByIdProductoFinalSubtipo(Guid id)
        {
            try
            {
                return MedidaSubtiporepository.GetListByIdProductoFinalSubtipo(id);
            }
            //catch (MedidaSubtipoNoExisteException ex)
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
