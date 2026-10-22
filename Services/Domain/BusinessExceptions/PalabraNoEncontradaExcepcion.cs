using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Services.Extensions;

namespace Services.Domain.BusinessExceptions
{
    class FraseNoEncontradaExcepcion : Exception
    {
        public FraseNoEncontradaExcepcion() : base("La palabra no ha sido encontrada".Traducir())
        {
            // 1) Anotarme lo que dice "base" + la palabra no encontrada en una bitácora para poder anotarlo como un error a corregir.
            // 2) Agregar la palabra no encontrada a los listados de los idiomas.
            // 3) Devolver la palabra tal cual vino, sin traducir.
        }
    }
}
