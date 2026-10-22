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

    public sealed class MedidaTipoService : IGenericBusinessLogic<MedidaTipo>
    {
        #region Singleton
        private readonly static MedidaTipoService _instance = new MedidaTipoService();

        public static MedidaTipoService Current
        {
            get
            {
                return _instance;
            }
        }

        private MedidaTipoService()
        {
            //Implent here the initialization of your singleton
        }
        #endregion

        IGenericRepository<MedidaTipo> MedidaTiporepository = FactoryDAL.Current.GetMedidaTipoRepository();

        public void Add(MedidaTipo obj)
        {
            try
            {
                MedidaTiporepository.Add(obj);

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
                MedidaTiporepository.Disable(id);
            }
            //catch (MedidaTipoNoExisteException ex)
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

        public void Update(MedidaTipo obj)
        {
            try
            {
                MedidaTiporepository.Update(obj);
            }
            //catch (MedidaTipoNoExisteException ex)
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

        public List<MedidaTipo> GetAll()
        {
            try
            {
                return MedidaTiporepository.GetAll();
            }
            //catch (MedidaTipoesNoExistenException ex)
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

        public MedidaTipo GetOne(Guid id)
        {
            try
            {
                return MedidaTiporepository.GetById(id);
            }
            //catch (MedidaTipoNoExisteException ex)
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
