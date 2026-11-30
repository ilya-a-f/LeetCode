public class Solution
{
    public IList<string> PrintVertically(string s)
    {
        var words = s.Split();
        var result = new List<string>();
        var maxRow = words.Max(word => word.Length);
        Span<char> buffer = stackalloc char[words.Length];

        for (var row = 0; row < maxRow; row++)
        {
            var maxCol = 0;

            for (var col = 0; col < words.Length; col++)
            {
                buffer[col] = ' ';

                if (row < words[col].Length)
                {
                    buffer[col] = words[col][row];
                    maxCol = Math.Max(col, maxCol);
                }
            }

            var slice = buffer.Slice(0, maxCol + 1);
            result.Add(new string(slice));
        }

        return result;
    }
}