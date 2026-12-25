using System.Collections.Generic;
using DeliveryApp.Models;
using DeliveryApp.Services;

namespace DeliveryApp.Data
{
    public interface IShipmentRepository
    {
        TariffLoadResult LoadTariffs();
        ShipmentLoadResult LoadShipments(
            IReadOnlyDictionary<int, Tariff> tariffs,
            IReadOnlyList<ISurchargeOption> surchargeOptions);
        string SaveInvoice(IReadOnlyList<DeliveryCost> results, double total);
        string SaveReport(string text);
        string SaveHistory(IReadOnlyList<DeliveryCost> history);
        void AppendJournal(string operation, int records, double total);
    }
}
