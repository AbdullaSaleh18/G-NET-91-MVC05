using System.ComponentModel.DataAnnotations;
using System.Reflection;

namespace GymDemo.Helpers;

public static class EnumExtensions
{
    // Specialty.StrengthTraining -> "Strength Training" (uses [Display(Name=...)])
    public static string DisplayName(this Enum value)
    {
        var member = value.GetType().GetMember(value.ToString()).FirstOrDefault();
        return member?.GetCustomAttribute<DisplayAttribute>()?.GetName() ?? value.ToString();
    }
}
