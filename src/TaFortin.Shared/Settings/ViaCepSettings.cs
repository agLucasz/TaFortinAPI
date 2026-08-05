namespace TaFortin.Shared.Settings
{
    public class ViaCepSettings
    {
        public const string SectionName = "ViaCep";

        public string BaseUrl { get; set; } = "https://viacep.com.br/";
        public int TimeoutInSeconds { get; set; } = 10;
    }
}
