using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.Interfaces
{
    internal interface IGenericAdapter<T>
    {
        T AdaptOne(T item);

        List<T> AdaptList(List<T> item);
    }
}
