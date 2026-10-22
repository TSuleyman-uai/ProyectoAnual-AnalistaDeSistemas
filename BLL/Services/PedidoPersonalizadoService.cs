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

    public sealed class PedidoPersonalizadoService : IGenericBusinessLogic<PedidoPersonalizado>
    {
        #region Singleton
        private readonly static PedidoPersonalizadoService _instance = new PedidoPersonalizadoService();

        public static PedidoPersonalizadoService Current
        {
            get
            {
                return _instance;
            }
        }

        private PedidoPersonalizadoService()
        {
            //Implent here the initialization of your singleton
        }
        #endregion

        IPedidoPersonalizadoRepository pedidopersonalizadorepository = FactoryDAL.Current.GetPedidoPersonalizadoRepository();

        public void Add(PedidoPersonalizado obj)
        {
            try
            {
                pedidopersonalizadorepository.Add(obj);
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
                pedidopersonalizadorepository.Disable(id);
            }
            //catch (PedidoPersonalizadoNoExisteException ex)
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

        public void Update(PedidoPersonalizado obj)
        {
            try
            {
                pedidopersonalizadorepository.Update(obj);
            }
            //catch (PedidoPersonalizadoNoExisteException ex)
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

        public List<PedidoPersonalizado> GetAll()
        {
            try
            {
                return pedidopersonalizadorepository.GetAll();
            }
            //catch (PedidosPersonalizadosNoExistenException ex)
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

        public PedidoPersonalizado GetOne(Guid id)
        {
            try
            {
                return pedidopersonalizadorepository.GetById(id);
            }
            //catch (PedidoPersonalizadoNoExisteException ex)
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

        public List<PedidoPersonalizado> GetListByIdCliente(Guid id)
        {
            try
            {
                return pedidopersonalizadorepository.GetListByIdCliente(id);
            }
            //catch (PedidoPersonalizadoNoExisteException ex)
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
