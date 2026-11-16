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
        var index = list.Length;
        var result = new StringBuilder(15);

        while (num != 0 && index >= 0)
        {
            index -= 1;

            while (num >= list[index].Arabic)
            {
                result.Append(list[index].Roman);
                num -= list[index].Arabic;
            }
        }

        return result.ToString();
    }
}