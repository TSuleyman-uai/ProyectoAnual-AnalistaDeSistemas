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

    public sealed class MateriaPrimaSubtipoService : IGenericBusinessLogic<MateriaPrimaSubtipo>
    {
        #region Singleton
        private readonly static MateriaPrimaSubtipoService _instance = new MateriaPrimaSubtipoService();

        public static MateriaPrimaSubtipoService Current
        {
            get
            {
                return _instance;
            }
        }

        private MateriaPrimaSubtipoService()
        {
            //Implent here the initialization of your singleton
        }
        #endregion

        IMateriaPrimaSubtipoRepository MateriaPrimaSubtiporepository = FactoryDAL.Current.GetMateriaPrimaSubtipoRepository();

        public void Add(MateriaPrimaSubtipo obj)
        {
            try
            {
                MateriaPrimaSubtiporepository.Add(obj);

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
                MateriaPrimaSubtiporepository.Disable(id);
            }
            //catch (MateriaPrimaSubtipoNoExisteException ex)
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

        public void Update(MateriaPrimaSubtipo obj)
        {
            try
            {
                MateriaPrimaSubtiporepository.Update(obj);
            }
            //catch (MateriaPrimaSubtipoNoExisteException ex)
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

        public List<MateriaPrimaSubtipo> GetAll()
        {
            try
            {
                return MateriaPrimaSubtiporepository.GetAll();
            }
            //catch (MateriaPrimaSubtipoesNoExistenException ex)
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

        public MateriaPrimaSubtipo GetOne(Guid id)
        {
            try
            {
                return MateriaPrimaSubtiporepository.GetById(id);
            }
            //catch (MateriaPrimaSubtipoNoExisteException ex)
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


        public List<MateriaPrimaSubtipo> GetListByIdMateriaPrimaTipo(Guid id)
        {
            try
            {
                return MateriaPrimaSubtiporepository.GetListByIdMateriaPrimaTipo(id);
            }
            //catch (MateriaPrimaSubtipoNoExisteException ex)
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
