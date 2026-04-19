using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AutonomousTaxiService
{
    class Taxi
    {
        public string name;
        public Order? order;
        public (double x,double y) currentPos;
        public bool idle = true;
        public bool hasPassenger = false;

        public string State => idle ? "Standing" : "Driving";

        public void GetInfo()
        {
            Console.WriteLine($"{name}: {currentPos.x:F1}km, {currentPos.y:F1}km ({State})");
        }
        public void Ride()
        {
            if (!idle && order != null)
            {
                const double distancePerTick = 0.4;

                var target = hasPassenger ? order.endPos : order.startPos;

                double dx = target.x - currentPos.x;
                double dy = target.y - currentPos.y;

                if (Math.Abs(dx) > 0.001)
                {
                    double moveX = Math.Sign(dx) * Math.Min(Math.Abs(dx), distancePerTick);
                    currentPos.x += moveX;
                }
                else if (Math.Abs(dy) > 0.001)
                {
                    double moveY = Math.Sign(dy) * Math.Min(Math.Abs(dy), distancePerTick);
                    currentPos.y += moveY;
                }
                else
                {
                    if (!hasPassenger)
                    {
                        hasPassenger = true;
                    }
                    else
                    {
                        idle = true;
                        hasPassenger = false;
                        order = null;
                    }
                }
            }
        }
    }
}
