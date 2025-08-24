using System;

namespace SubwayPaymentSystem
{
    class Program
    {
        static void Main(string[] args)
        {
            PaymentSystem ps = new PaymentSystem();

            // Define stations
            Station stationA = new Station { StationId = "ST-A", Name = "Alpha", DistanceFromOrigin = 0 };
            Station stationB = new Station { StationId = "ST-B", Name = "Bravo", DistanceFromOrigin = 12 };
            Station missingStation = null; // simulate a non-existent station

            // ✅ Normal check-in
            ps.CheckIn("CARD-123", stationA, DateTime.Now);

            // ❌ Check-out with missing station
            ps.CheckOut("CARD-123", missingStation, DateTime.Now);

            // ✅ Valid distance
            double avgDist = ps.GetAverageDistance(stationA, stationB);
            Console.WriteLine($"📏 Distance from {stationA.Name} to {stationB.Name}: {avgDist} km");

            // ❌ Invalid distance (missing station)
            double badDist = ps.GetAverageDistance(stationA, missingStation);
            Console.WriteLine($"📏 Invalid route distance: {badDist}");
        }
    }
}
