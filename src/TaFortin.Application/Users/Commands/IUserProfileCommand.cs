using TaFortin.Domain.Enums;

namespace TaFortin.Application.Users.Commands
{
    public interface IUserProfileCommand
    {
        int UserId { get; }
        string Document { get; }
        string PhoneNumber { get; }
        DateTime BirthDate { get; }
        int Height { get; }
        int CurrentWeight { get; }
        string Address { get; }
        string Neighborhood { get; }
        string ZipCode { get; }
        string City { get; }
        string State { get; }
        Gender Gender { get; }
        ActivityLevel ActivityLevel { get; }
        Goal Goal { get; }
    }
}
