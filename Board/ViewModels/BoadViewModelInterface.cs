using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Board.ViewModels
{
    public interface BoadViewModelInterface
    {
         //class를 viwemodel로 변환
         object ClassToViewModel(object classObject);
        
    }
}
