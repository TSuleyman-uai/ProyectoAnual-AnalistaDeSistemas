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

    public sealed class SucursalService : IGenericBusinessLogic<Sucursal>
    {
        #region Singleton
        private readonly static SucursalService _instance = new SucursalService();

        public static SucursalService Current
        {
            get
            {
                return _instance;
            }
        }

        private SucursalService()
        {
            //Implent here the initialization of your singleton
        }
        #endregion

        ISucursalRepository sucursalrepository = FactoryDAL.Current.GetSucursalRepository();

        public void Add(Sucursal obj)
        {
            try
            {
                sucursalrepository.Add(obj);
                if (obj.EmpleadosAsignados?.Any() == true)
                {
                    foreach (var empleado in obj.EmpleadosAsignados)
                    {
                        EmpleadoService.Current.AsignarSucursal(empleado.IdEmpleado, obj.IdSucursal);
                    }
                }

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
                sucursalrepository.Disable(id);
            }
            //catch (SucursalNoExisteException ex)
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

        public void Update(Sucursal obj)
        {
            try
            {
                sucursalrepository.Update(obj);
                if (obj.EmpleadosAsignados?.Any() == true)
                {
                    foreach (var empleado in obj.EmpleadosAsignados)
                    {
                        EmpleadoService.Current.AsignarSucursal(empleado.IdEmpleado, obj.IdSucursal);
                    }
                }
            }
            //catch (SucursalNoExisteException ex)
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

        public List<Sucursal> GetAll()
        {
            try
            {
                return sucursalrepository.GetAll();
            }
            //catch (SucursalNoExisteException ex)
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

        public Sucursal GetOne(Guid id)
        {
            try
            {
                return sucursalrepository.GetById(id);
            }
            //catch (SucursalNoExisteException ex)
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

        // IdLocalidad
        public List<Sucursal> GetListByIdLocalidad(Guid id)
        {
            try
            {
                return sucursalrepository.GetListByIdLocalidad(id);
            }
            //catch (SucursalNoExisteException ex)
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

        public string GetDescripcion(Guid idsucursal)
        {
            try
            {
                return sucursalrepository.GetDescripcion(idsucursal);
            }
            catch (Exception ex)
            {

                throw;
            }
        }
    }


}
