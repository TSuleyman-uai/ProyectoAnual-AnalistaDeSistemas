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

    public sealed class ClienteService : IGenericBusinessLogic<Cliente>
    {
        #region Singleton
        private readonly static ClienteService _instance = new ClienteService();

        public static ClienteService Current
        {
            get
            {
                return _instance;
            }
        }

        private ClienteService()
        {
            //Implent here the initialization of your singleton
        }
        #endregion

        IClienteRepository clienterepository = FactoryDAL.Current.GetClienteRepository();

        public void Add(Cliente obj)
        {
            try
            {
                PersonaService.Current.Add(obj);
                clienterepository.Add(obj);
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
                Cliente cliente = GetOne(id);
                clienterepository.Disable(id);
                PersonaService.Current.Disable(cliente.IdPersona);
            }
            //catch (ClienteNoExisteException ex)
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

        public void Update(Cliente obj)
        {
            try
            {
                clienterepository.Update(obj);
                PersonaService.Current.Update(obj);
            }
            //catch (ClienteNoExisteException ex)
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

        public List<Cliente> GetAll()
        {
            try
            {
                return clienterepository.GetAll();
            }
            //catch (ClientesNoExistenException ex)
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

        public Cliente GetOne(Guid id)
        {
            try
            {
                return clienterepository.GetById(id);
            }
            //catch (ClienteNoExisteException ex)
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

        private Cliente GetOneByIdPersona(Guid id)
        {
            try
            {
                return clienterepository.GetByIdPersona(id);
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

        public List<Cliente> GetListByIdLocalidad(Guid id)
        {
            try
            {
                List<Cliente> clientes = new List<Cliente>();

                foreach (var persona in PersonaService.Current.GetListByIdLocalidad(id))
                {
                    Cliente cliente = GetOneByIdPersona(persona.IdPersona);
                    clientes.Add(cliente);
                }

                return clientes;
            }
            //catch (ClientesNoExistenException ex)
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
