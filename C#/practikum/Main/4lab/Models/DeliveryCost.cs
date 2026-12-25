using System;
using System.Globalization;

namespace DeliveryApp.Models
{
    public sealed class DeliveryCost
    {
        public DeliveryCost(
            Shipment shipment,
            double volumeWeight,
            double calculatedWeight,
            Zone zone,
            double baseTransport,
            double transport,
            double surchargeTotal,
            double insurance,
            double total,
            DateTime createdAt)
        {
            Shipment = shipment ?? throw new ArgumentNullException(nameof(shipment));
            VolumeWeight = volumeWeight;
            CalculatedWeight = calculatedWeight;
            Zone = zone ?? throw new ArgumentNullException(nameof(zone));
            BaseTransport = baseTransport;
            Transport = transport;
            SurchargeTotal = surchargeTotal;
            Insurance = insurance;
            Total = total;
            CreatedAt = createdAt;
        }

        public Shipment Shipment { get; }
        public double VolumeWeight { get; }
        public double CalculatedWeight { get; }
        public Zone Zone { get; }
        public double BaseTransport { get; }
        public double Transport { get; }
        public double SurchargeTotal { get; }
        public double Insurance { get; }
        public double Total { get; }
        public DateTime CreatedAt { get; }

        public override string ToString()
        {
            return string.Format(
                CultureInfo.InvariantCulture,
                "{0:0.##} кг / {1:0.##} м3, {2:0.##} км, {3}",
                Shipment.Cargo.Weight,
                Shipment.Cargo.Volume,
                Shipment.Route.Distance,
                Shipment.Tariff.Name);
        }
    }
}
