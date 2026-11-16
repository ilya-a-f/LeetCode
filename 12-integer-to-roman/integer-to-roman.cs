public class Solution
{
    public string IntToRoman(int num)
    {
        var list = new (int Arabic, string Roman)[]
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

        var result = "";

        while (num > 0)
        {
            var i = Array.BinarySearch(list, (num, "ZZZ"));
            if (i < 0)
                i = ~i - 1;

            result += list[i].Roman;
            num -= list[i].Arabic;
        }

        return result.ToString();
    }
}