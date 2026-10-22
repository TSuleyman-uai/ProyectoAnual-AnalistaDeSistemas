using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.Interfaces
{
    /// <summary>
    /// Las entidades del negocio respetarán esta interfaz genérica.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public interface IGenericBusinessLogic<T>
    {
        void Add(T obj);

        void Disable(Guid id);

        void Update(T obj);

        List<T> GetAll();

        T GetOne(Guid id);
    }
}
