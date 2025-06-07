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

        buffer = Array.FindAll(buffer, char.IsLetter);
        return new string(buffer);
    }
}