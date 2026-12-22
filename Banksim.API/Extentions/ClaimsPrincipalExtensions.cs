using System.Security.Claims;

namespace BankSim.API.Extensions
{
    public static class ClaimsPrincipalExtensions
    {
        // Token'daki müşteri numarasını, girilen numarayla karşılaştırır.
        public static bool IsCustomer(this ClaimsPrincipal user, int customerId)
        {
            return int.TryParse(user.FindFirstValue(ClaimTypes.NameIdentifier), out var currentId)
                && currentId == customerId;
        }
    }
}
