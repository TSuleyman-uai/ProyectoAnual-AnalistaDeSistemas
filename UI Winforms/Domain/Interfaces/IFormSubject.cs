using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace UI_Winforms.Domain.Interfaces
{
    public interface IFormSubject
    {
        void Attach(IFormObserver form);

        void Detach(IFormObserver form);

        void Notify();
    }
}
