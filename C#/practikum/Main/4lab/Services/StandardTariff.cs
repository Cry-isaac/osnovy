namespace DeliveryApp.Services
{
    public sealed class StandardTariff : Tariff
    {
        public override string Name { get { return "стандарт"; } }

        public override double Apply(double transportCost)
        {
            return transportCost;
        }
    }
}
