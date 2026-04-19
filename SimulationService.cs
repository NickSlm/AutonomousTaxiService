using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AutonomousTaxiService
{
    class SimulationService
    {
        public Queue<Order> requestOrders = new Queue<Order>();

        private List<Taxi> Taxis = new List<Taxi>();
        private Random random = new Random();


        public SimulationService()
        {
            GenerateTaxis();
        }

        public void Start()
        {
            var request = GenerateRideRequest();
            requestOrders.Enqueue(request);

            AssignOrderToTaxi();

            GetCurrentStatus();

            foreach (var taxi in Taxis)
            {
                taxi.Ride();
                taxi.GetInfo();
            }
        }

        private void GenerateTaxis()
        {
            for (int i=1; i< 11; i++)
            {
                var taxi = new Taxi {name = $"Taxi_{i}", currentPos = (random.NextDouble() * 20.0, random.NextDouble() * 20.0) };
                Taxis.Add(taxi);
            }
        }
        private Order GenerateRideRequest()
        {
            double x = random.NextDouble() * 20.0;
            double y = random.NextDouble() * 20.0;

            double r = 2.0;

            double dx = (random.NextDouble() * 2 - 1) * r;
            double maxDy = (r - Math.Abs(dx));
            double dy = (random.NextDouble() * 2 - 1) * maxDy;

            double x2 = Math.Clamp(x + dx, 0, 20);
            double y2 = Math.Clamp(y + dy, 0, 20);


            return new Order { startPos = (x, y), endPos = (x2, y2) };
        }
        private void AssignOrderToTaxi()
        {
            Taxi closestTaxi = null;
            var bestDistance = double.MaxValue;

            var orderPeek = requestOrders.Peek();

            foreach (var taxi in Taxis)
            {
                if (!taxi.idle)
                {
                    continue;
                }

                var distance = Math.Abs(taxi.currentPos.x - orderPeek.startPos.x) + Math.Abs(taxi.currentPos.y - orderPeek.startPos.y);
                if (distance < bestDistance)
                {
                    bestDistance = distance;
                    closestTaxi = taxi;
                }
            }

            if (closestTaxi != null)
            {
                var order = requestOrders.Dequeue();
                closestTaxi.order = order;
                closestTaxi.idle = false;
            }
        }
        private void GetCurrentStatus()
        {
            Console.WriteLine("===============");
            Console.WriteLine($"Order Queue: {requestOrders.Count}");
            Console.WriteLine("===============");
        }
    }
}
