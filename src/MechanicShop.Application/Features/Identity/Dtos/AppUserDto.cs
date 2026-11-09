

using MechanicShop.Domain.Identity;
using System.Security.Claims;

namespace MechanicShop.Application.Features.Identity.Dtos
{
    public record AppUserDto(string UserId , string Email , IList<string>Rols , IList<Claim>claims);
}
