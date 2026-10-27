public class Solution
{
    public int[] ExecuteInstructions(int n, int[] startPos, string s)
    {
        var m = s.Length;
        var result = new int[m];

        for (var i = 0; i < m; i++)
        {
            var x = startPos[0];
            var y = startPos[1];

            for (var j = i; j < s.Length; j++)
            {
                x += s[j] switch
                {
                    'U' => -1,
                    'D' => +1,
                      _ => 0,
                };

                y += s[j] switch
                {
                    'L' => -1,
                    'R' => +1,
                      _ => 0,
                };

                if (x < 0 || x >= n ||
                    y < 0 || y >= n)
                    break;

                result[i] += 1;
            }
        }

        return result;
    }
}