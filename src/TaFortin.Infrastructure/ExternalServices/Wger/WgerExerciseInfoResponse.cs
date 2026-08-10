namespace TaFortin.Infrastructure.ExternalServices.Wger
{
    public class WgerPagedResponse<T>
    {
        public int Count { get; set; }
        public string? Next { get; set; }
        public List<T> Results { get; set; } = new();
    }

    public class WgerExerciseInfoResponse
    {
        public int Id { get; set; }
        public WgerCategory Category { get; set; } = new();
        public List<WgerTranslation> Translations { get; set; } = new();
        public List<WgerImage> Images { get; set; } = new();
    }

    public class WgerCategory
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
    }

    public class WgerTranslation
    {
        public int Language { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
    }

    public class WgerImage
    {
        public string Image { get; set; } = string.Empty;
        public bool IsMain { get; set; }
    }
}
