public class Solution
{
    public string ClearStars(string s)
    {
        var buffer = s.ToCharArray();
        var stacks = new Stack<int>['z' + 1];
        var queue = new PriorityQueue<char, char>('z');

        for (var i = 0; i < s.Length; i++)
        {
            if (s[i] == '*')
            {
                var c = queue.Peek();
                var index = stacks[c].Pop();
                buffer[index] = '-';

                if (stacks[c].Count == 0)
                    queue.Dequeue();
            }
            else
            {
                var c = s[i];
                stacks[c] ??= new();
                stacks[c].Push(i);

                if (stacks[c].Count == 1)
                    queue.Enqueue(c, c);
            }
        }

        var result = Array.FindAll(buffer, char.IsLetter);
        return new string(result);
    }
}