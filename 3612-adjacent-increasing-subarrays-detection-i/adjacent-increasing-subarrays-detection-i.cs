public class Solution
{
    public bool HasIncreasingSubarrays(IList<int> nums, int k)
    {
        var lengths = new Queue<int>(k);
        var length = 0;
        var prev = int.MinValue;

        for (var i = 0; i < nums.Count; i++)
        {
            length = nums[i] > prev ? length + 1 : 1;
            lengths.Enqueue(length);
            //Console.WriteLine($"i={i} length={length} count={lengths.Count}");
            prev = nums[i];

            if (lengths.Count > k && lengths.Dequeue() >= k && length >= k)
                return true;
        }

        return false;
    }
}