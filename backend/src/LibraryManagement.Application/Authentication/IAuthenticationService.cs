namespace LibraryManagement.Application.Authentication;

public interface IAuthenticationService
{
    Task<AuthenticationResponse> LoginAsync(
        LoginRequest request,
        CancellationToken cancellationToken = default);
}