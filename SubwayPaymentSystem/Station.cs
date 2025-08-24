namespace SubwayPaymentSystem
{
    public class Station
    {
        public string StationId { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public double DistanceFromOrigin { get; set; }  // e.g., distance in km from start of line
    }
}
