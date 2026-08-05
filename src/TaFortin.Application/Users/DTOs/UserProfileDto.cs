using TaFortin.Domain.Entities;

namespace TaFortin.Application.Users.DTOs
{
    public class UserProfileDto
    {
        public int UserProfileId { get; set; }
        public int UserId { get; set; }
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
}
