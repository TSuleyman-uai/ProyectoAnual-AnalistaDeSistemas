using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BLL.Interfaces;
using DAL.Factory;
using DAL.Interfaces.RepositoryInterfaces;
using Domain;
using Services.BaseService;
using Services.Domain.ServicesExceptions; //Esto ocurre porque toma el BLLException de Service, pero debería tomar de BLL.


namespace BLL.Services
{

    internal sealed class PersonaService : IGenericBusinessLogic<Persona>
    {
        #region Singleton
        private readonly static PersonaService _instance = new PersonaService();

        public static PersonaService Current
        {
            get
            {
                return _instance;
            }
        }

        private PersonaService()
        {
            //Implent here the initialization of your singleton
        }
        #endregion

        IPersonaRepository personarepository = FactoryDAL.Current.GetPersonaRepository();

        public void Add(Persona obj)
        {
            try
            {
                personarepository.Add(obj);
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
                personarepository.Disable(id);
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

        public void Update(Persona obj)
        {
            try
            {
                personarepository.Update(obj);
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

        public List<Persona> GetAll()
        {
            try
            {
                return personarepository.GetAll();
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

        public Persona GetOne(Guid id)
        {
            try
            {
                return personarepository.GetById(id);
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

        public List<Persona> GetListByIdLocalidad(Guid id)
        {
            try
            {
                return personarepository.GetListByIdLocalidad(id);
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
    }


}
