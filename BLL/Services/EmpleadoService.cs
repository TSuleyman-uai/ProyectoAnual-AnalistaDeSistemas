using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BLL.BusinessExceptions;
using BLL.Interfaces;
using DAL.Factory;
using DAL.Interfaces;
using DAL.Interfaces.RepositoryInterfaces;
using Domain;
using Services.BaseService;
using Services.Domain.ServicesExceptions; //Esto ocurre porque toma el BLLException de Service, pero debería tomar de BLL.

namespace BLL.Services
{

    public sealed class EmpleadoService : IGenericBusinessLogic<Empleado>
    {
        #region Singleton
        private readonly static EmpleadoService _instance = new EmpleadoService();

        public static EmpleadoService Current
        {
            get
            {
                return _instance;
            }
        }

        private EmpleadoService()
        {
            //Implent here the initialization of your singleton
        }
        #endregion

        IEmpleadoRepository empleadorepository = FactoryDAL.Current.GetEmpleadoRepository();

        public void Add(Empleado obj)
        {
            try
            {
                PersonaService.Current.Add(obj);
                empleadorepository.Add(obj);
            }
            catch (Exception ex)
            {

                ExceptionService.Current.HandleException(new BLLException(ex));
                throw;
            }
        }

        //public void AsignarSucursal(Guid idempleado, Guid idsucursal)
        //{
        //    try
        //    {
        //        empleadorepository.AsignarSucursal(idempleado, idsucursal);
        //    }
        //    catch (Exception ex)
        //    {

        //        ExceptionService.Current.HandleException(new BLLException(ex));
        //        throw;
        //    }
        //}

        public void Disable(Guid id)
        {
            try
            {
                Empleado empleado = GetOne(id);
                empleadorepository.Disable(id);
                PersonaService.Current.Disable(empleado.IdPersona);
            }
            //catch (EmpleadoNoExisteException ex)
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

        public void Update(Empleado obj)
        {
            try
            {
                empleadorepository.Update(obj);
                PersonaService.Current.Update(obj);
            }
            //catch (EmpleadoNoExisteException ex)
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

        public List<Empleado> GetAll()
        {
            try
            {
                return empleadorepository.GetAll();
            }
            //catch (EmpleadosNoExistenException ex)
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

        public Empleado GetOne(Guid id)
        {
            try
            {
                return empleadorepository.GetById(id);
            }
            //catch (EmpleadoNoExisteException ex)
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

        public List<Empleado> GetListByIdSucursal(Guid id)
        {
            try
            {
                return empleadorepository.GetListByIdSucursal(id);
            }
            //catch (EmpleadoNoExisteException ex)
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

        public List<Empleado> GetListByIdLocalidad(Guid id)
        {
            try
            {
                List<Empleado> empleados = new List<Empleado>();

                foreach (var persona in PersonaService.Current.GetListByIdLocalidad(id))
                {
                    Empleado empleado = GetOneByIdPersona(persona.IdPersona);
                    empleados.Add(empleado);
                }

                return empleados;
            }
            //catch (EmpleadoNoExisteException ex)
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

        private Empleado GetOneByIdPersona(Guid id)
        {
            try
            {
                return empleadorepository.GetByIdPersona(id);
            }
            //catch (EmpleadoNoExisteException ex)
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
