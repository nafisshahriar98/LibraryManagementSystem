using LibraryManagement.Application.Authentication;
using LibraryManagement.Domain.Entities;

namespace LibraryManagement.Application.Common.Interfaces;

public interface IJwtTokenGenerator
{
    JwtTokenResult Generate(User user);
}