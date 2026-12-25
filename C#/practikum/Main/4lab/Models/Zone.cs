namespace DeliveryApp.Models
{
    public sealed class Zone
    {
        public Zone(string name, double rate, string range)
        {
            Name = name;
            Rate = rate;
            Range = range;
        }

        public string Name { get; }
        public double Rate { get; }
        public string Range { get; }
    }
}
