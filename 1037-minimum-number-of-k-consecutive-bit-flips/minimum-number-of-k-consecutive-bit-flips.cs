public class Solution
{
    public int MinKBitFlips(int[] nums, int k)
    {
        var result = 0;
        var indices = new Queue<int>();

        for (var i = 0; i < nums.Length; i++)
        {
            if (int.IsEvenInteger(nums[i] + indices.Count))
            {
                indices.Enqueue(i + k - 1);
                result += 1;
            }

            if (indices.TryPeek(out var peek) && peek == i)
                indices.Dequeue();
        }

        return indices.Any() ? -1 : result;
    }
}