using MediatR;
using MediatrLibTest.Domain.Entities;
using MediatrLibTest.Domain.Interfaces;

namespace MediatrLibTest.Features.Users.Query
{
    public record GetUserByIdQuery(int Id) : IRequest<User?>;
    public class GetUserByIdHandler : IRequestHandler<GetUserByIdQuery, User?>
    {
        private readonly IUserRepository _userRepository;

        public GetUserByIdHandler(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public async Task<User?> Handle(GetUserByIdQuery request, CancellationToken cancellationToken)
        {
            return await _userRepository.GetByIdAsync(request.Id, cancellationToken);
        }
    }
}