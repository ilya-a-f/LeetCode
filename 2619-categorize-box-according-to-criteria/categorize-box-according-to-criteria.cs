public class Solution
{
    public string CategorizeBox(int length, int width, int height, int mass)
    {
        var bulky = length >= 1e4 || width >= 1e4 || height >= 1e4 ||
            1L * length * width * height >= 1e9;

        var heavy = mass >= 100;

        return (bulky, heavy) switch
        {
            (true, true) => "Both",
            (false, false) => "Neither",
            (true, false) => "Bulky",
            (false, true) => "Heavy",
        };
    }
}