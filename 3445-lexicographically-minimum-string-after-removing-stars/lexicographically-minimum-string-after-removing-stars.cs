public class Solution
{
    public string ClearStars(string s)
    {
        var buffer = s.ToCharArray();
        var stacks = new Stack<int>['z' + 1];
        var queue = new PriorityQueue<char, char>();

        for (var i = 0; i < s.Length; i++)
        {
            var c = buffer[i];

            if (c == '*')
            {
                var chr = queue.Peek();
                var stack = stacks[chr];
                var index = stack.Pop();
                buffer[index] = '-';

                if (stack.Count == 0)
                    queue.Dequeue();
            }
            else
            {
                if (stacks[c] == null || stacks[c].Count == 0)
                {
                    stacks[c] = new();
                    queue.Enqueue(c, c);
                }

                stacks[c].Push(i);
            }
        }

        buffer = Array.FindAll(buffer, char.IsLetter);
        return new string(buffer);
    }
}