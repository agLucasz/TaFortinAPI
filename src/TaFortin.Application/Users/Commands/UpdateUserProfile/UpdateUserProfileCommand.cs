using MediatR;
using TaFortin.Application.Users.DTOs;
using TaFortin.Domain.Entities;

namespace TaFortin.Application.Users.Commands.UpdateUserProfile
{
    public class UpdateUserProfileCommand : IRequest<UserProfileDto>, IUserProfileCommand
    {
        public int UserProfileId { get; set; }
        public int UserId { get; set; }
        public string Document { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public DateTime BirthDate { get; set; }
        public int Height { get; set; } 
        public int CurrentWeight { get; set; }
        public string Address { get; set; } = string.Empty;
        public string Neighborhood { get; set; } = string.Empty;
        public string ZipCode { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;
        public string State { get; set; } = string.Empty;
        public Gender Gender { get; set; }
        public ActivityLevel ActivityLevel { get; set; }
        public Goal Goal { get; set; }
    }
}
