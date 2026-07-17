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
        Generate(index: 0);
        return result;

        void Generate(int index)
        {
            if (index == 4)
            {
                result.Add(candidate.ToArray());
                return;
            }

            for (var i = 0; i < n; i++)
            {
                if (used[i])
                    continue;

                var valid = index switch
                {
                    Top => true,
                    Left => words[i][0] == candidate[Top][0],
                    Right => words[i][0] == candidate[Top][^1],
                    Bottom => words[i][0] == candidate[Left][^1]
                        && words[i][^1] == candidate[Right][^1],
                };

                if (valid)
                {
                    used[i] = true;
                    candidate[index] = words[i];
                    Generate(index + 1);
                    used[i] = false;
                }
            }
        }
    }
}