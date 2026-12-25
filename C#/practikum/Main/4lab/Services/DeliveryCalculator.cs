using System;
using DeliveryApp.Data;
using DeliveryApp.Models;

namespace DeliveryApp.Services
{
    public sealed class DeliveryCalculator
    {
        private readonly TariffConfig settings;
        private readonly ZoneResolver zoneResolver;

        public DeliveryCalculator(TariffConfig settings)
        {
            this.settings = settings ?? throw new ArgumentNullException(nameof(settings));
            zoneResolver = new ZoneResolver(this.settings);
        }

        public DeliveryCost Calculate(Shipment shipment)
        {
            if (shipment == null)
            {
                throw new ArgumentNullException(nameof(shipment));
            }

            Cargo cargo = shipment.Cargo;
            Route route = shipment.Route;

            double volumeWeight = cargo.VolumetricWeight(settings.VolumetricCoefficient);
            double calculatedWeight = Math.Max(volumeWeight, cargo.Weight);
            Zone zone = zoneResolver.Resolve(route.Distance);

            double baseTransport = calculatedWeight * route.Distance * zone.Rate;
            double transport = shipment.Tariff.Apply(baseTransport);

            double surchargeTotal = 0;
            double insurance = 0;

            foreach (ISurcharge surcharge in shipment.Surcharges)
            {
                double amount = surcharge.Calculate(transport, cargo);
                if (surcharge is InsuranceSurcharge)
                {
                    insurance += amount;
                }
                else
                {
                    surchargeTotal += amount;
                }
            }

            double total = settings.BaseFee + transport + surchargeTotal + insurance;

            return new DeliveryCost(
                shipment,
                volumeWeight,
                calculatedWeight,
                zone,
                baseTransport,
                transport,
                surchargeTotal,
                insurance,
                total,
                DateTime.Now);
        }
    }
}
