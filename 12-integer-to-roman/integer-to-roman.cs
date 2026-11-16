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
        var result = new StringBuilder();

        for (var i = list.Length - 1; i >= 0 && num != 0; i--)
        {
            while (num >= list[i].Arabic)
            {
                result.Append(list[i].Roman);
                num -= list[i].Arabic;
            }
        }

        return result.ToString();
    }
}