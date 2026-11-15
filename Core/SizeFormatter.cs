namespace SaFeTP.Core
{
    public static class SizeFormatter
    {
        private static readonly string[] Units = { "B", "KB", "MB", "GB", "TB" };

        /// <summary>1536 -> "1.5 KB".</summary>
        public static string Format(long bytes)
        {
            if (bytes < 0) return "";
            double value = bytes;
            var unit = 0;
            while (value >= 1024 && unit < Units.Length - 1)
            {
                value /= 1024;
                unit++;
            }
            return unit == 0 ? bytes + " B" : value.ToString("0.#") + " " + Units[unit];
        }
    }
}
