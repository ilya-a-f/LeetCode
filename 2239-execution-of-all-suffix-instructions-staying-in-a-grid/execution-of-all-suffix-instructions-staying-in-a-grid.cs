public class Solution
{
    public int[] ExecuteInstructions(int n, int[] startPos, string s)
    {
        var m = s.Length;
        var result = new int[m];

        for (var i = 0; i < m; i++)
        {
            var row = startPos[0];
            var col = startPos[1];

            for (var j = i; j < s.Length; j++)
            {
                (row, col) = s[j] switch
                {
                    'U' => (row - 1, col),
                    'D' => (row + 1, col),
                    'L' => (row, col - 1),
                    'R' => (row, col + 1),
                };

                if (row < 0 || row >= n ||
                    col < 0 || col >= n)
                    break;

                result[i] += 1;
            }
        }

        return result;
    }
}