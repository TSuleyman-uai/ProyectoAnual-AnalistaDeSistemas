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

    public sealed class MateriaPrimaCalidadService : IGenericBusinessLogic<MateriaPrimaCalidad>
    {
        #region Singleton
        private readonly static MateriaPrimaCalidadService _instance = new MateriaPrimaCalidadService();

        public static MateriaPrimaCalidadService Current
        {
            get
            {
                return _instance;
            }
        }

        private MateriaPrimaCalidadService()
        {
            //Implent here the initialization of your singleton
        }
        #endregion

        IGenericRepository<MateriaPrimaCalidad> MateriaPrimaTiporepository = FactoryDAL.Current.GetMateriaPrimaCalidadRepository();

        public void Add(MateriaPrimaCalidad obj)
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

        public void Update(MateriaPrimaCalidad obj)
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

        public List<MateriaPrimaCalidad> GetAll()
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

        public MateriaPrimaCalidad GetOne(Guid id)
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
