using System.Collections.Generic;
using System.Globalization;
using DeliveryApp.Models;

namespace DeliveryApp.Data
{
    public sealed class ShipmentLoadResult
    {
        public ShipmentLoadResult()
        {
            Items = new List<Shipment>();
            Messages = new List<string>();
        }

        public List<Shipment> Items { get; }
        public List<string> Messages { get; }
        public int Read { get; set; }
        public int Skipped { get; set; }
        public int Warnings { get; set; }
        public bool HasFileError { get; set; }

        public string Summary
        {
            get
            {
                string result = string.Format(
                    CultureInfo.InvariantCulture,
                    "Прочитано строк: {0}, обработано: {1}, пропущено: {2}",
                    Read,
                    Items.Count,
                    Skipped);

                if (Skipped > 0 || Warnings > 0)
                {
                    result += " (см. reports\\errors.log).";
                }
                else
                {
                    result += ".";
                }

                return result;
            }
        }
    }
}
