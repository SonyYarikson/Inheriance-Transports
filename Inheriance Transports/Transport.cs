using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Inheriance_Transports
{
    public abstract class Transport
    {
        public int _speed;
        public int _count_of_wheels;
        public int GetSpeed()
        {
            return _speed;
        }
    }
}
