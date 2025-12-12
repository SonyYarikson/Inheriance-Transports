using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Inheriance_Transports
{
    public class ElectricScooter : Transport, IEngine
    {
        public bool engine { get; set; }

        public void StartEngine()
        {
            engine = true;
        }

        public void StopEngine()
        {
            engine = false;
        }

        public ElectricScooter(int speed, int wheels)
        {
            _speed = speed;
            _count_of_wheels = wheels;
            engine = false;
        }

    }
}
