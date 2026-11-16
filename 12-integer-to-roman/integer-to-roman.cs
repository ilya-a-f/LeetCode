public class Solution
{
    public string IntToRoman(int num)
    {
        var result = new StringBuilder();
        AppendDigits('M', '?', '?', num / 1000 % 10);
        AppendDigits('C', 'D', 'M', num / 100 % 10);
        AppendDigits('X', 'L', 'C', num / 10 % 10);
        AppendDigits('I', 'V', 'X', num / 1 % 10);
        return result.ToString();

        void AppendDigits(char c1, char c5, char c10, int num)
        {
            result.AppendFormat(num switch
            {
                0 => $"",
                1 => $"{c1}",
                2 => $"{c1}{c1}",
                3 => $"{c1}{c1}{c1}",
                4 => $"{c1}{c5}",
                5 => $"{c5}",
                6 => $"{c5}{c1}",
                7 => $"{c5}{c1}{c1}",
                8 => $"{c5}{c1}{c1}{c1}",
                9 => $"{c1}{c10}",
            });
        }
    }
}