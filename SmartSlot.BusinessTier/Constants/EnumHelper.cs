namespace SmartSlot.BusinessTier.Constants
{
    public static class EnumHelper
    {
        public static TEnum ParseEnum<TEnum>(string value)
            where TEnum : struct, Enum
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException($"{typeof(TEnum).Name} value cannot be empty.");
            }

            if (!Enum.TryParse<TEnum>(value.Trim(), ignoreCase: true, out var result))
            {
                throw new ArgumentException($"Invalid {typeof(TEnum).Name} value: {value}");
            }

            return result;
        }

        public static string ToEnumString<TEnum>(TEnum value)
            where TEnum : struct, Enum
        {
            return value.ToString();
        }

        public static bool IsValidEnum<TEnum>(string value)
            where TEnum : struct, Enum
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return false;
            }

            return Enum.TryParse<TEnum>(value.Trim(), ignoreCase: true, out _);
        }
    }
}
