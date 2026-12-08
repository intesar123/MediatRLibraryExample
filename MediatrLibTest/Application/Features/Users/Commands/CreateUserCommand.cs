using System.ComponentModel.DataAnnotations;
using MediatR;
using MediatrLibTest.Domain.Entities;
using MediatrLibTest.Domain.Interfaces;

namespace MediatrLibTest.Features.Users.Command
{
    public record CreateUserCommand(
        [property: Required]
        [property: RegularExpression(@".*\S.*", ErrorMessage = "Name cannot be blank.")]
        string Name,
        [property: Required]
        [property: EmailAddress]
        string Email) : IRequest<int>;
    public class CreateUserHandler : IRequestHandler<CreateUserCommand, int>
    {
        private readonly IUserRepository _userRepository;

        public CreateUserHandler(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }
        public async Task<int> Handle(CreateUserCommand request, CancellationToken cancellationToken)
        {
            var user = new User
            {
                Name = request.Name,
                Email = request.Email
            };
            return await _userRepository.AddAsync(user, cancellationToken);
        }
    }
}