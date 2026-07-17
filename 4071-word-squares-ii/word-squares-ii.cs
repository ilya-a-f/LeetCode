public class Solution
{
    const int Top = 0;
    const int Left = 1;
    const int Right = 2;
    const int Bottom = 3;

    public IList<IList<string>> WordSquares(string[] words)
    {
        Array.Sort(words, StringComparer.Ordinal);

        var n = words.Length;
        var used = new bool[n];
        var candidate = new string[4];
        var result = new List<IList<string>>();
        Generate(position: Top);
        return result;

        void Generate(int position)
        {
            if (position == candidate.Length)
            {
                result.Add(candidate.ToArray());
                return;
            }

            for (var i = 0; i < n; i++)
            {
                var valid = position switch
                {
                    Top => true,
                    Left => words[i][0] == candidate[Top][0],
                    Right => words[i][0] == candidate[Top][^1],
                    Bottom =>
                        words[i][0] == candidate[Left][^1] &&
                        words[i][^1] == candidate[Right][^1],
                };

                if (valid && !used[i])
                {
                    used[i] = true;
                    candidate[position] = words[i];
                    Generate(position + 1);
                    used[i] = false;
                }
            }
        }
    }
}