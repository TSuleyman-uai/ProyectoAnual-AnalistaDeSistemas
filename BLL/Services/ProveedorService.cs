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

    public sealed class ProveedorService : IGenericBusinessLogic<Proveedor>
    {
        #region Singleton
        private readonly static ProveedorService _instance = new ProveedorService();

        public static ProveedorService Current
        {
            get
            {
                return _instance;
            }
        }

        private ProveedorService()
        {
            //Implent here the initialization of your singleton
        }
        #endregion

        IProveedorRepository proveedorrepository = FactoryDAL.Current.GetProveedorRepository();

        public void Add(Proveedor obj)
        {
            try
            {
                PersonaService.Current.Add(obj);
                proveedorrepository.Add(obj);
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
                Proveedor persona = GetOne(id);
                proveedorrepository.Disable(id);
                PersonaService.Current.Disable(persona.IdPersona);
            }
            //catch (ProveedorNoExisteException ex)
            //{
            //    ExceptionService.Current.HandleException(ex);
            //    throw;
            //}
            catch (Exception ex)
            {

                throw;
            }
        }

        public void Update(Proveedor obj)
        {
            try
            {
                proveedorrepository.Update(obj);
                PersonaService.Current.Update(obj);
            }
            //catch (ProveedorNoExisteException ex)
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

        public List<Proveedor> GetAll()
        {
            try
            {
                return proveedorrepository.GetAll();
            }
            //catch (ProveedoresNoExistenException ex)
            //{
            //    ExceptionService.Current.HandleException(ex);
            //    throw;
            //}
            catch (Exception ex)
            {

                throw;
            }
        }

        public Proveedor GetOne(Guid id)
        {
            try
            {
                return proveedorrepository.GetById(id);
            }
            //catch (ProveedorNoExisteException ex)
            //{
            //    ExceptionService.Current.HandleException(ex);
            //    throw;
            //}
            catch (Exception ex)
            {

                throw;
            }
        }

        private Proveedor GetOneByIdPersona(Guid id)
        {
            try
            {
                return proveedorrepository.GetByIdPersona(id);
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

        public List<Proveedor> GetListByIdLocalidad(Guid id)
        {
            try
            {
                List<Proveedor> proveedores = new List<Proveedor>();

                foreach (var persona in PersonaService.Current.GetListByIdLocalidad(id))
                {
                    Proveedor proveedor = GetOneByIdPersona(persona.IdPersona);
                    proveedores.Add(proveedor);
                }

                return proveedores;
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

        public string GetDescripcion(Guid idprov)
        {
            try
            {
                return proveedorrepository.GetDescripcion(idprov);
            }
            catch (Exception ex)
            {

                throw;
            }
        }
    }


}
