using static System.Runtime.InteropServices.MemoryMarshal;

public class Solution
{
    static readonly IEqualityComparer<int[]> comparer =
        EqualityComparer<int[]>.Create(
            (a, b) => a.AsSpan().SequenceEqual(b),
            a =>
            {
                var hashCode = new HashCode();
                hashCode.AddBytes(Cast<int, byte>(a));
                return hashCode.ToHashCode();
            });

    public int SortArray(int[] nums, int[] pre)
    {
        var visited = new HashSet<int[]>(comparer);
        var queue = new Queue<int[]>();
        queue.Enqueue(nums);
        visited.Add(nums);

        for (var number = 0; queue.Count > 0; number++)
        for (var count = queue.Count; count > 0; count--)
        {
            var curr = queue.Dequeue();

            if (IsSorted(curr))
                return number;

            foreach (var len in pre)
            {
                var next = Reverse(curr, len);
                if (visited.Add(next))
                    queue.Enqueue(next);
            }
        }

        return -1;

        bool IsSorted(int[] nums)
        {
            for (var i = 1; i < nums.Length; i++)
            {
                if (nums[i - 1] >= nums[i])
                    return false;
            }

            return true;
        }

        int[] Reverse(int[] nums, int len)
        {
            int[] res = nums.ToArray();
            Array.Reverse(res, 0, len);
            return res;
        }
    }
}