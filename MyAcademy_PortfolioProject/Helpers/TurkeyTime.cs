namespace MyAcademy_PortfolioProject.Helpers
{
    // Sunucu hangi ülkede olursa olsun Türkiye saatini verir
    public static class TurkeyTime
    {
        private static readonly TimeZoneInfo? Zone = Find();

        public static DateTime Now =>
            Zone == null ? DateTime.Now : TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, Zone);

        private static TimeZoneInfo? Find()
        {
            foreach (var id in new[] { "Europe/Istanbul", "Turkey Standard Time" })
            {
                try { return TimeZoneInfo.FindSystemTimeZoneById(id); }
                catch (TimeZoneNotFoundException) { }
                catch (InvalidTimeZoneException) { }
            }
            return null;
        }
    }
}
