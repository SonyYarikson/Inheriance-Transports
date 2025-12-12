using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Inheriance_Transports
{
    public class Bicycle : Transport
    {
        public Bicycle(int speed, int wheels)
        {
            _speed = speed;
            _count_of_wheels = wheels;
        }
    }
}
