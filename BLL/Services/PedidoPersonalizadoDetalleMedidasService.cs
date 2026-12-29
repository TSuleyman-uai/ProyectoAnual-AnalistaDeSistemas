using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Tablas_intermedias;
using BLL.Interfaces;
using DAL.Interfaces.RepositoryInterfaces;
using DAL.Factory;
using Services.BaseService;
using Services.Domain.ServicesExceptions;

namespace BLL.Services
{

    public sealed class PedidoPersonalizadoDetalleMedidasService : IGenericBusinessLogic<PedidoPersonalizadoDetalleMedidas>
    {
        #region Singleton
        private readonly static PedidoPersonalizadoDetalleMedidasService _instance = new PedidoPersonalizadoDetalleMedidasService();

        public static PedidoPersonalizadoDetalleMedidasService Current
        {
            get
            {
                return _instance;
            }
        }

        private PedidoPersonalizadoDetalleMedidasService()
        {
            //Implent here the initialization of your singleton
        }
        #endregion

        IPedidoPersonalizadoDetalleMedidasRepository ppdetallemedidasrepository = FactoryDAL.Current.GetPedidoPersonalizadoDetalleMedidasRepository();

        public void Add(PedidoPersonalizadoDetalleMedidas obj)
        {
            try
            {
                ppdetallemedidasrepository.Add(obj);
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
                ppdetallemedidasrepository.Disable(id);
            }
            catch (Exception ex)
            {

                ExceptionService.Current.HandleException(new BLLException(ex));
                throw;
            }
        }

        public void Update(PedidoPersonalizadoDetalleMedidas obj)
        {
            try
            {
                ppdetallemedidasrepository.Update(obj);
            }
            catch (Exception ex)
            {

                ExceptionService.Current.HandleException(new BLLException(ex));
                throw;
            }
        }

        public List<PedidoPersonalizadoDetalleMedidas> GetAll()
        {
            try
            {
                return ppdetallemedidasrepository.GetAll();
            }
            //catch (MedidasExistenException ex)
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

        public PedidoPersonalizadoDetalleMedidas GetOne(Guid id)
        {
            try
            {
                return ppdetallemedidasrepository.GetById(id);
            }
            //catch (MedidasExistenException ex)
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

        public List<PedidoPersonalizadoDetalleMedidas> GetListByIdPedidoPersonalizadoDetalle(Guid id)
        {
            try
            {
                return ppdetallemedidasrepository.GetListByIdPedidoPersonalizadoDetalle(id);
            }
            //catch (MedidasExistenException ex)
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

        public List<PedidoPersonalizadoDetalleMedidas> GetListByIdMedida(Guid id)
        {
            try
            {
                return ppdetallemedidasrepository.GetListByIdMedida(id);
            }
            //catch (MedidasExistenException ex)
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

        public List<PedidoPersonalizadoDetalleMedidas> CrearListadoMedidas(PedidoPersonalizadoDetalle obj)
        {
            List<PedidoPersonalizadoDetalleMedidas> listado = new List<PedidoPersonalizadoDetalleMedidas>();

            if (obj.Medidas?.Any() == true)
            {
                foreach (var medida in obj.Medidas)
                {
                    listado.Add(new PedidoPersonalizadoDetalleMedidas { IdPedidoPersonalizadoDetalleMedidas = Guid.NewGuid(), Producto = obj, Medida = medida });
                }

                foreach (var prodmedida in listado)
                {
                    Add(prodmedida);
                }
            }

            return listado;
        }
    }


}
