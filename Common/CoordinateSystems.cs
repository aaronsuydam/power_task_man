using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace PowerTaskMan.Common
{

    public interface ICoordinatePair
    {
        public float X { get; set; }
        public float Y { get; set; }

        public Vector2 ToVector2();
        
    }

    public class CoordinatePair : ICoordinatePair
    {
        public float X { get; set; }
        public float Y { get; set; }

        public Vector2 ToVector2()
        {
            return new Vector2(X, Y);
        }
    }
}
