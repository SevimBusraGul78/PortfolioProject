namespace MyAcademy_PortfolioProject.Helpers
{
    public static class PhoneHelper
    {
        // "0555 123 45 67", "+90 555 123 45 67", "555 123 4567" gibi yazımları
        // WhatsApp'ın istediği "905551234567" biçimine çevirir. Geçersizse null döner.
        public static string? ToWhatsAppNumber(string? phone)
        {
            if (string.IsNullOrWhiteSpace(phone))
                return null;

            var digits = new string(phone.Where(char.IsDigit).ToArray());

            if (digits.StartsWith("00"))
                digits = digits[2..];                       // 0090... -> 90...
            if (digits.Length == 11 && digits.StartsWith("0"))
                digits = "90" + digits[1..];                // 05xx... -> 905xx...
            else if (digits.Length == 10 && digits.StartsWith("5"))
                digits = "90" + digits;                     // 5xx...  -> 905xx...

            return digits.Length is >= 10 and <= 15 ? digits : null;
        }
    }
}
