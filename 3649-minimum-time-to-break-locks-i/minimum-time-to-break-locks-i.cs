public class Solution
{
    public int FindMinimumTime(IList<int> strength, int k)
    {
        var n = strength.Count;
        var broken = new bool[n];
        var result = int.MaxValue;
        Search(time: 0, left: n, x: 1);
        return result;

        void Search(int time, int left, int x)
        {
            if (left == 0)
            {
                result = Math.Min(result, time);
                return;
            }

            for (var i = 0; i < n; i++)
            {
                if (broken[i])
                    continue;

                var wait = (strength[i] + x - 1) / x;
                broken[i] = true;
                Search(time + wait, left - 1, x + k);
                broken[i] = false;
            }
        }
    }
}