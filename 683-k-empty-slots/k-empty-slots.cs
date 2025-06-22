public class Solution
{
    public int KEmptySlots(int[] bulbs, int k)
    {
        var set = new SortedSet<int>();
        set.Add(int.MinValue);
        set.Add(int.MaxValue);

        for (var i = 0; i < bulbs.Length; i++)
        {
            var bulb = bulbs[i];
            var prev = set.GetViewBetween(int.MinValue, bulb).Max;
            var next = set.GetViewBetween(bulb, int.MaxValue).Min;

            if (prev + k + 1 == bulb ||
                bulb + k + 1 == next)
                return i + 1;

            set.Add(bulb);
        }

        return -1;
    }
}