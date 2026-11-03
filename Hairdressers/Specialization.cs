using System;
using System.ComponentModel;
using System.Linq;
using System.Reflection;

namespace Hairdressers
{
    public enum Specialization
    {
        [Description("Жіночий майстер")] Women,
        [Description("Чоловічий майстер")] Men,
        [Description("Універсальний майстер")] Universal,
        [Description("Колорист")] Colorist
    }

    public static class SpecializationExtensions
    {
        // enum -> текст (для БД і відображення)
        public static string ToText(this Specialization s)
        {
            DescriptionAttribute a = typeof(Specialization).GetField(s.ToString())
                .GetCustomAttribute<DescriptionAttribute>();
            return a != null ? a.Description : s.ToString();
        }

        // всі значення для ComboBox
        public static string[] AllTexts()
        {
            return Enum.GetValues(typeof(Specialization)).Cast<Specialization>()
                       .Select(x => x.ToText()).ToArray();
        }
    }
}