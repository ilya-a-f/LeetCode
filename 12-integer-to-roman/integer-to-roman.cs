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

        void AppendDigits(char c1, char c5, char c10, int n)
        {
            _ = n switch
            {
                0 => result.Append($""),
                1 => result.Append($"{c1}"),
                2 => result.Append($"{c1}{c1}"),
                3 => result.Append($"{c1}{c1}{c1}"),
                4 => result.Append($"{c1}{c5}"),
                5 => result.Append($"{c5}"),
                6 => result.Append($"{c5}{c1}"),
                7 => result.Append($"{c5}{c1}{c1}"),
                8 => result.Append($"{c5}{c1}{c1}{c1}"),
                9 => result.Append($"{c1}{c10}"),
            };
        }
    }
}