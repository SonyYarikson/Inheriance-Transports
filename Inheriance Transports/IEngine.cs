using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Inheriance_Transports
{
    public interface IEngine
    {
        bool engine { get; set; }
        public void StartEngine();
        public void StopEngine();
        
    }
}
