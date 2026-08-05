namespace TaFortin.Application.Users.Commands
{
    public interface IUserCommand
    {
        string Name { get; }
        string Email { get; }
    }
}
