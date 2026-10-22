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

    public sealed class MateriaPrimaTipoService : IGenericBusinessLogic<MateriaPrimaTipo>
    {
        #region Singleton
        private readonly static MateriaPrimaTipoService _instance = new MateriaPrimaTipoService();

        public static MateriaPrimaTipoService Current
        {
            get
            {
                return _instance;
            }
        }

        private MateriaPrimaTipoService()
        {
            //Implent here the initialization of your singleton
        }
        #endregion

        IGenericRepository<MateriaPrimaTipo> MateriaPrimaTiporepository = FactoryDAL.Current.GetMateriaPrimaTipoRepository();

        public void Add(MateriaPrimaTipo obj)
        {
            try
            {
                MateriaPrimaTiporepository.Add(obj);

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
                MateriaPrimaTiporepository.Disable(id);
            }
            //catch (MateriaPrimaTipoNoExisteException ex)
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

        public void Update(MateriaPrimaTipo obj)
        {
            try
            {
                MateriaPrimaTiporepository.Update(obj);
            }
            //catch (MateriaPrimaTipoNoExisteException ex)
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

        public List<MateriaPrimaTipo> GetAll()
        {
            try
            {
                return MateriaPrimaTiporepository.GetAll();
            }
            //catch (MateriaPrimaTipoesNoExistenException ex)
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

        public MateriaPrimaTipo GetOne(Guid id)
        {
            try
            {
                return MateriaPrimaTiporepository.GetById(id);
            }
            //catch (MateriaPrimaTipoNoExisteException ex)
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
