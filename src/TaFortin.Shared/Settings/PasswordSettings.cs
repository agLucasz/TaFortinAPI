namespace TaFortin.Shared.Settings
{
    public class PasswordSettings
    {
        public const string SectionName = "Password";

        public int WorkFactor { get; set; } = 12;
    }
}
