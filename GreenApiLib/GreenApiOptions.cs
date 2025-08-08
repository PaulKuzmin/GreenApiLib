using NLog;

namespace GreenApiLib
{
    public class GreenApiOptions
    {
        public string IdInstance { get; set; }
        public string ApiTokenInstance { get; set; }
        public Logger Log { get; set; } = null;
        public string Host { get; set; } = @"https://api.green-api.com";
        public string Media { get; set; } = @"https://media.green-api.com";
        public int Timeout { get; set; } = 30;
    }
}