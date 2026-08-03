namespace TaFortin.Domain.Entities
{
    public class UserProfile
    {
        public int UserProfileId { get; set; }
        public int UserId { get; set; }
        public User User { get; set; } = null!;
        public string Document { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public DateTime BirthDate { get; set; }
        public int Height { get; set; } // in centimeters
        public int CurrentWeight { get; set; } // in kilograms
        public string Address { get; set; } = string.Empty;
        public string Neighborhood { get; set; } = string.Empty;
        public string ZipCode { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;
        public string State { get; set; } = string.Empty;
        public Gender Gender { get; set; }
        public ActivityLevel ActivityLevel { get; set; } 
        public Goal Goal { get; set; }

        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
    }

    public enum Gender
    {
        Male = 1,
        Female = 2,
        Other = 3   
    }

    public enum ActivityLevel
    {
        Sedentary = 1,
        LightlyActive = 2,
        ModeratelyActive = 3,
        VeryActive = 4,
        ExtraActive = 5
    }

    public enum Goal
    {
        LoseWeight = 1,
        GainMuscle = 2,
        Maintain = 3,
        ImproveFitness = 4
    }
}
