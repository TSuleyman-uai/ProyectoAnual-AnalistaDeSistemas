using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.DAL.Interfaces
{
    /// <summary>
    /// Interfaz que adapta un objeto en otro objeto de tipo <see cref='T'/>.
    /// </summary>
    /// <typeparam name="T">Tipo genérico que será implementado por las Implementaciones. Definirá qué entidad es partícipe en aquella implementación.</typeparam>
    internal interface IGenericAdapter<T>
    {
        /// <summary>
        /// Método genérico que adapta un objeto en otro objeto de tipo <see cref='T'/>.
        /// </summary>
        /// <param name="obj">Objeto el cual se recibe para ser adaptado.</param>
        /// <returns>Retorna el objeto adaptado en tipo <see cref='T'/>.</returns>
        T Adapt(object[] obj);
    }
}
