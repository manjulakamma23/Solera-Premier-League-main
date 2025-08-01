namespace Solera_Premier_League.Models
{
    public class RoleTypeHelper
    {
        public static bool IsValid(string role)
        {
            return Enum.TryParse<RoleType>(role, true, out _);
        }

        public static RoleType Parse(string role)
        {
            Enum.TryParse<RoleType>(role, true, out var result);
            return result;
        }

        public static string GetValidRoles()
        {
            return string.Join(", ", Enum.GetNames(typeof(RoleType)));
        }
    }
}