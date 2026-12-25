using System.Collections.Generic;

namespace DeliveryApp.Data
{
    public sealed class TariffLoadResult
    {
        public TariffLoadResult(TariffConfig config, List<string> messages, int count)
        {
            Config = config;
            Messages = messages;
            Count = count;
        }

        public TariffConfig Config { get; }
        public List<string> Messages { get; }
        public int Count { get; }
    }
}
