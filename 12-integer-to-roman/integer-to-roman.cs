public class Solution
{
    static (int Arabic, string Roman)[] list = new[]
    {
        (1, "I"),
        (4, "IV"),
        (5, "V"),
        (9, "IX"),
        (10, "X"),
        (40, "XL"),
        (50, "L"),
        (90, "XC"),
        (100, "C"),
        (400, "CD"),
        (500, "D"),
        (900, "CM"),
        (1000, "M"),
    };

    public string IntToRoman(int num)
    {
        var writer = 0;
        var reader = list.Length;
        Span<char> buffer = stackalloc char[15];

        while (reader --> 0 && num > 0)
        {
            var (arabic, roman) = list[reader];

            while (num >= arabic)
            {
                roman.CopyTo(buffer[writer..]);
                writer += roman.Length;
                num -= arabic;
            }
        }

        return new string(buffer[..writer]);
    }
}