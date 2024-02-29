public class Solution
{
    Dictionary<int, int> last = new();

    public bool ContainsNearbyDuplicate(int[] nums, int k) => nums
        .Where((num, i) =>
        {
            var res = last.ContainsKey(num) && (i - last[num] <= k);
            last[num] = i;
            return res;
        }).Any();
}