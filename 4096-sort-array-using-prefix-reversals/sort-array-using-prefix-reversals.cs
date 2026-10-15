public class Solution
{
    static readonly IEqualityComparer<byte[]> comparer =
	    EqualityComparer<byte[]>.Create(
		    (a, b) => a.AsSpan().SequenceEqual(b),
		    a =>
            {
                var hashCode = new HashCode();
                hashCode.AddBytes(a);
                return hashCode.ToHashCode();
            });

    public int SortArray(int[] nums, int[] pre)
    {
        var n = nums.Length;
        var queue = new Queue<byte[]>();
        var visited = new HashSet<byte[]>(comparer);
        var initState = Array.ConvertAll(nums, num => (byte)num);
        queue.Enqueue(initState);
        visited.Add(initState);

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

        bool IsSorted(byte[] nums)
        {
            for (var i = 1; i < n; i++)
            {
                if (nums[i - 1] >= nums[i])
                    return false;
            }

            return true;
        }

        byte[] Reverse(byte[] nums, int len)
        {
            var res = nums.ToArray();
            Array.Reverse(res, 0, len);
            return res;
        }
    }
}