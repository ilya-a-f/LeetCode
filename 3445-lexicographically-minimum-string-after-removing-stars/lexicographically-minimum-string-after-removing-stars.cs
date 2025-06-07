public class Solution
{
    public string ClearStars(string s)
    {
        var buffer = s.ToCharArray();
        var queue = new PriorityQueue<int, (char, int)>();

        for (var i = 0; i < s.Length; i++)
        {
            if (s[i] == '*')
                buffer[queue.Dequeue()] = '*';
            else
                queue.Enqueue(i, (s[i], -i));
        }

        var result = new string(buffer);
        return result.Replace("*", "");
    }
}