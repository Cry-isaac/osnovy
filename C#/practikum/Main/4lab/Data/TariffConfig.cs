using System;

namespace DeliveryApp.Data
{
    public sealed class TariffConfig
    {
        public double BaseFee { get; set; } = 1500;
        public double VolumetricCoefficient { get; set; } = 250;
        public double ZoneCityMaxKm { get; set; } = 100;
        public double ZoneRegionMaxKm { get; set; } = 1000;
        public double RateCity { get; set; } = 0.20;
        public double RateRegion { get; set; } = 0.12;
        public double RateMain { get; set; } = 0.09;
        public double EconomyMultiplier { get; set; } = 0.8;
        public double ExpressMultiplier { get; set; } = 1.5;
        public double FragileRate { get; set; } = 0.20;
        public double InsuranceRate { get; set; } = 0.01;

        public void CopyFrom(TariffConfig other)
        {
            if (other == null)
            {
                throw new ArgumentNullException(nameof(other));
            }

            BaseFee = other.BaseFee;
            VolumetricCoefficient = other.VolumetricCoefficient;
            ZoneCityMaxKm = other.ZoneCityMaxKm;
            ZoneRegionMaxKm = other.ZoneRegionMaxKm;
            RateCity = other.RateCity;
            RateRegion = other.RateRegion;
            RateMain = other.RateMain;
            EconomyMultiplier = other.EconomyMultiplier;
            ExpressMultiplier = other.ExpressMultiplier;
            FragileRate = other.FragileRate;
            InsuranceRate = other.InsuranceRate;
        }
    }
}
