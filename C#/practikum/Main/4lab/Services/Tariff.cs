namespace DeliveryApp.Services
{
    public abstract class Tariff
    {
        public abstract string Name { get; }

        public virtual double Multiplier
        {
            get { return 1.0; }
        }

        public virtual double Apply(double transportCost)
        {
            return transportCost * Multiplier;
        }
    }
}
