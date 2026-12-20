using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Reflection;

namespace API.Extensions
{
    public static class EnumExtensions
    {
        public static string GetDisplayName(this Enum enumValue)
        {
            var memberInfo = enumValue.GetType().GetMember(enumValue.ToString()).FirstOrDefault();

            // Try getting DisplayAttribute
            var displayAttribute = memberInfo?.GetCustomAttribute<DisplayAttribute>();
            if (displayAttribute != null) return displayAttribute.Name!;

            // Fallback to DescriptionAttribute
            var descriptionAttribute = memberInfo?.GetCustomAttribute<DescriptionAttribute>();
            if (descriptionAttribute != null) return descriptionAttribute.Description;

            // Default to standard string if no attribute found
            return enumValue.ToString();
        }
    }
}
