using static System.Runtime.InteropServices.MemoryMarshal;

public class Solution
{
    public int SortArray(int[] nums, int[] pre)
    {
        var start = new State(nums);
        var target = new State([..nums.Order()]);
        if (start.Equals(target))
            return 0;

        var queue = new Queue<State>([start]);
        var visited = new HashSet<State>([start]);

        for (var result = 1; queue.Count > 0; result++)
        for (var count = queue.Count; count > 0; count--)
        {
            var curr = queue.Dequeue();

            foreach (var len in pre)
            {
                var next = curr.Reverse(len);

                if (!visited.Add(next))
                    continue;

                if (next.IsSorted())
                    return result;

                queue.Enqueue(next);
            }
        }

        return -1;
    }
}

public readonly struct State : IEquatable<State>
{
    private readonly int[] nums;

    public State(int[] nums) => this.nums = nums;

    public bool IsSorted()
    {
        for (var i = 1; i < nums.Length; i++)
        {
            if (nums[i] < nums[i - 1])
                return false;
        }

        return true;
    }

    public State Reverse(int len)
    {
        int[] reversed = [..nums];
        Array.Reverse(reversed, 0, len);
        return new State(reversed);
    }

    public override int GetHashCode()
    {
        var hashCode = new HashCode();
        var bytes = Cast<int, byte>(nums);
        hashCode.AddBytes(bytes);
        return hashCode.ToHashCode();
    }

    public bool Equals(State other) =>
        this.nums.AsSpan().SequenceEqual(other.nums);

    public override bool Equals(object obj) =>
        throw new NotImplementedException();
}