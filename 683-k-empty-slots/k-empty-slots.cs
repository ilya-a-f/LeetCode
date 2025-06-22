public class Solution
{
    public int KEmptySlots(int[] bulbs, int k)
    {
        var sorted = new SortedSet<int>();
        sorted.Add(int.MinValue);
        sorted.Add(int.MaxValue);

        for (var i = 0; i < bulbs.Length; i++)
        {
            var curr = bulbs[i];
            var prev = sorted.GetViewBetween(int.MinValue, curr).Max;
            var next = sorted.GetViewBetween(curr, int.MaxValue).Min;

            if (prev + k + 1 == curr ||
                curr + k + 1 == next)
                return i + 1;

            sorted.Add(curr);
        }

        return -1;
    }
}