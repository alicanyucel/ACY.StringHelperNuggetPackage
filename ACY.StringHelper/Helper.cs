namespace ACY.Strings;

/// <summary>
/// AcYStringHelper sınıfı, string üzerinde sık kullanılan işlemleri kolayca yapabilmek için
/// yardımcı metotlar içerir. Reverse, Sort, Split, Join gibi fonksiyonlar barındırır.
/// </summary>
public static class StringHelper
{
    /// <summary>
    /// Verilen string'i ters çevirir.
    /// </summary>
    public static string Reverse(string input)
    {
        if (string.IsNullOrEmpty(input)) return input;
        var chars = input.ToCharArray();
        Array.Reverse(chars);
        return new string(chars);
    }

    /// <summary>
    /// String içindeki her kelimenin ilk harfini büyük yapar.
    /// </summary>
    public static string CapitalizeWords(string input)
    {
        if (string.IsNullOrWhiteSpace(input)) return input;
        return string.Join(" ",
            input.Split(' ')
                 .Where(w => w.Length > 0)
                 .Select(w => char.ToUpper(w[0]) + w.Substring(1).ToLower()));
    }

    /// <summary>
    /// String'i verilen ayraç ile parçalar.
    /// </summary>
    public static string[] Split(string input, char separator = ' ')
    {
        return input?.Split(separator, StringSplitOptions.RemoveEmptyEntries) ?? Array.Empty<string>();
    }

    /// <summary>
    /// String koleksiyonunu verilen ayraç ile birleştirir.
    /// </summary>
    public static string Join(IEnumerable<string> parts, string separator = " ")
    {
        return string.Join(separator, parts);
    }

    /// <summary>
    /// String içindeki karakterleri alfabetik olarak sıralar.
    /// </summary>
    public static string Sort(string input)
    {
        if (string.IsNullOrEmpty(input)) return input;
        return new string(input.OrderBy(c => c).ToArray());
    }

    /// <summary>
    /// String içindeki kelime sayısını döner.
    /// </summary>
    public static int CountWords(string input)
    {
        return string.IsNullOrWhiteSpace(input) ? 0 : input.Split(' ', StringSplitOptions.RemoveEmptyEntries).Length;
    }

    /// <summary>
    /// String içindeki tüm boşluk karakterlerini kaldırır.
    /// </summary>
    public static string RemoveWhitespace(string input)
    {
        return string.IsNullOrEmpty(input) ? input : new string(input.Where(c => !char.IsWhiteSpace(c)).ToArray());
    }

    /// <summary>
    /// Güvenli substring: sınırları aşarsa hata vermez, uygun şekilde keser.
    /// </summary>
    public static string SubstringSafe(string input, int start, int length)
    {
        if (string.IsNullOrEmpty(input)) return input;
        if (start < 0) start = 0;
        if (start >= input.Length) return string.Empty;
        if (start + length > input.Length) length = input.Length - start;
        return input.Substring(start, length);
    }

    /// <summary>
    /// String içinde aranan değeri büyük/küçük harf farkı gözetmeden kontrol eder.
    /// </summary>
    public static bool ContainsIgnoreCase(string input, string value)
    {
        return input?.IndexOf(value, StringComparison.OrdinalIgnoreCase) >= 0;
    }
}
