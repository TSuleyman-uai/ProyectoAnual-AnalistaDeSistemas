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

    public sealed class MateriaPrimaService : IGenericBusinessLogic<MateriaPrima>
    {
        #region Singleton
        private readonly static MateriaPrimaService _instance = new MateriaPrimaService();

        public static MateriaPrimaService Current
        {
            get
            {
                return _instance;
            }
        }

        private MateriaPrimaService()
        {
            //Implent here the initialization of your singleton
        }
        #endregion

        private IMateriaPrimaRepository materiaprimarepository = FactoryDAL.Current.GetMateriaPrimaRepository();
        private IStockMPRepository stockmprepository = FactoryDAL.Current.GetStockMPRepository();

        public void Add(MateriaPrima obj)
        {
            try
            {
                materiaprimarepository.Add(obj);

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
                stockmprepository.DisableByIdMateriaPrima(id);
                materiaprimarepository.Disable(id);
            }
            //catch (MateriaPrimaNoExisteException ex)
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

        public void Update(MateriaPrima obj)
        {
            try
            {
                materiaprimarepository.Update(obj);
            }
            //catch (MateriaPrimaNoExisteException ex)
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

        public List<MateriaPrima> GetAll()
        {
            try
            {
                return materiaprimarepository.GetAll();
            }
            //catch (MateriasPrimasNoExistenException ex)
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

        public MateriaPrima GetOne(Guid id)
        {
            try
            {
                return materiaprimarepository.GetById(id);
            }
            //catch (MateriaPrimaNoExisteException ex)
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


        public List<MateriaPrima> GetListByIdProveedor(Guid id)
        {
            try
            {
                return materiaprimarepository.GetListByIdProveedor(id);
            }
            //catch (MateriaPrimaNoExisteException ex)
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

        public List<MateriaPrima> GetListByIdMateriaPrimaTipo(Guid id)
        {
            try
            {
                return materiaprimarepository.GetListByIdMateriaPrimaTipo(id);
            }
            //catch (MateriaPrimaNoExisteException ex)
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

        public List<MateriaPrima> GetListByIdMateriaPrimaSubtipo(Guid id)
        {
            try
            {
                return materiaprimarepository.GetListByIdMateriaPrimaSubtipo(id);
            }
            //catch (MateriaPrimaNoExisteException ex)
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
