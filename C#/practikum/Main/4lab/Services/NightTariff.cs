namespace DeliveryApp.Services
{
    public sealed class NightTariff : Tariff
    {
        public override string Name { get { return "ночной"; } }
        public override double Multiplier { get { return 0.9; } }

        public override double Apply(double transportCost)
        {
            return transportCost * Multiplier;
        }
    }
}
