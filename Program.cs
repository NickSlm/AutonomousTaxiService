namespace AutonomousTaxiService
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            var simulation = new SimulationService();

            var timer = new PeriodicTimer(TimeSpan.FromSeconds(20));

            while (await timer.WaitForNextTickAsync())
            {
                simulation.Start();
            }
        }
    }
}
