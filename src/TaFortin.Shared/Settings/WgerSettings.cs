namespace TaFortin.Shared.Settings
{
    public class WgerSettings
    {
        public const string SectionName = "Wger";
        public string BaseUrl { get; set; } = "https://wger.de/api/v2/";
        public int TimeoutInSeconds { get; set; } = 10;
    }
}
