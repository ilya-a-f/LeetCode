public class Solution
{
    public int CountGroups(int[] position, int[] speed, int distance)
    {
        var n = position.Length;
        var stack1 = new Stack<(int Pos, int Speed)>();
        var stack2 = new Stack<(int Pos, int Speed)>();

        for (var i = 0; i < n; i++)
        {
            var curPos = position[i];
            var curSpeed = speed[i];

            if (stack1.TryPeek(out var prev) &&
                curPos - prev.Pos <= distance)
                stack1.Pop();
            
            stack1.Push((curPos, curSpeed));
        }

        while (stack1.TryPop(out var pop))
        {
            if (stack2.Count == 0 ||
                pop.Speed <= stack2.Peek().Speed)
                stack2.Push(pop);
        }

        return stack2.Count;
    }
}