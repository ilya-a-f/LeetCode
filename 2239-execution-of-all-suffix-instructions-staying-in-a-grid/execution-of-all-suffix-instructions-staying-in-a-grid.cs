public class Solution
{
    public int[] ExecuteInstructions(int n, int[] startPos, string s)
    {
        var m = s.Length;
        var result = new int[m];

        for (var i = 0; i < m; i++)
            result[i] = CountMoves(i);

        return result;

        int CountMoves(int start)
        {
            var x = startPos[0];
            var y = startPos[1];

            for (var i = start; i < s.Length; i++)
            {
                x += s[i] switch
                {
                    'U' => -1,
                    'D' => +1,
                      _ => 0,
                };

                y += s[i] switch
                {
                    'L' => -1,
                    'R' => +1,
                      _ => 0,
                };

                if (x < 0 || x >= n ||
                    y < 0 || y >= n)
                    return i - start;
            }

            return s.Length - start;
        }
    }
}