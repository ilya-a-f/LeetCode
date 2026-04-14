public class Solution
{
    public int[] NumsSameConsecDiff(int n, int k)
    {
        var result = new List<int>();

        for (var i = 1; i <= 9; i++)
            Search(value: i, index: 1);

        return result.ToArray();

        void Search(int value, int index)
        {
            if (index == n)
            {
                result.Add(value);
                return;
            }

            var next = value % 10 + k;
            var prev = value % 10 - k;

            if (0 <= next && next <= 9)
                Search(value * 10 + next, index + 1);

            if (k != 0 && 0 <= prev && prev <= 9)
                Search(value * 10 + prev, index + 1);
        }
    }
}