using System;

namespace SubwayPaymentSystem
{
    public class PaymentSystem
    {
        // ✅ Method for CheckIn
        public void CheckIn(string cardId, Station station, DateTime timestamp)
        {
            if (string.IsNullOrWhiteSpace(cardId))
            {
                Console.WriteLine("⚠ Error: Invalid Card ID.");
                return;
            }

            if (station == null)
            {
                Console.WriteLine("⚠ Error: Station does not exist for Check-In.");
                return;
            }

            Console.WriteLine($"✅ Check-In: Card {cardId} at {station.Name} on {timestamp}");
            // TODO: Save transaction in a database/list
        }

        // ✅ Method for CheckOut
        public void CheckOut(string cardId, Station station, DateTime timestamp)
        {
            if (string.IsNullOrWhiteSpace(cardId))
            {
                Console.WriteLine("⚠ Error: Invalid Card ID.");
                return;
            }

            if (station == null)
            {
                Console.WriteLine("⚠ Error: Station does not exist for Check-Out.");
                return;
            }

            Console.WriteLine($"✅ Check-Out: Card {cardId} at {station.Name} on {timestamp}");
            // TODO: Match with CheckIn and calculate fare
        }

        // ✅ Method to get average distance between two stations
        public double GetAverageDistance(Station start, Station destination)
        {
            if (start == null || destination == null)
            {
                Console.WriteLine("⚠ Error: One or both stations are missing.");
                return -1; // -1 means invalid result
            }

            if (start.StationId == destination.StationId)
            {
                Console.WriteLine("ℹ Info: Start and destination are the same station.");
                return 0;
            }

            double distance = Math.Abs(destination.DistanceFromOrigin - start.DistanceFromOrigin);

            if (distance == 0)
            {
                Console.WriteLine("⚠ Warning: Distance data might be missing or invalid.");
            }

            return distance;
        }
    }
}
