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

            var dec = value % 10 - k;
            var inc = value % 10 + k;

            if (0 <= dec && dec <= 9)
                Search(value * 10 + dec, index + 1);

            if (0 <= inc && inc <= 9 && inc != dec)
                Search(value * 10 + inc, index + 1);
        }
    }
}