public class Solution
{
    public record struct Event(int Start, int End, int Value) : IComparable<Event>
    {
        public static Event FromArray(int[] arr) => new(arr[0], arr[1], arr[2]);

        public override string ToString() => $"[{Start}-{End} : {Value}]";

        public int CompareTo(Event that) =>
            this.Start != that.Start ?
            this.Start - that.Start :
            this.End - that.End;
    }

    public int MaxTwoEvents(int[][] events)
    {
        var result = 0;
        var maxPrev = 0;
        var queue = new PriorityQueue<Event, int>();
        var ordered = events.Select(Event.FromArray).Order();

        foreach (var curr in ordered)
        {
            while (queue.TryPeek(out var peek, out _) && peek.End < curr.Start)
            {
                maxPrev = Math.Max(maxPrev, peek.Value);
                queue.Dequeue();
            }

            result = Math.Max(result, curr.Value + maxPrev);
            queue.Enqueue(curr, curr.End);
        }

        return result;
    }
}