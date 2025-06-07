public class Solution
{
    public string ClearStars(string s)
    {
        var buffer = s.ToCharArray();
        var queue = new PriorityQueue<int, (char, int)>();

        for (var i = 0; i < s.Length; i++)
        {
            var c = buffer[i];

            if (c == '*')
                buffer[queue.Dequeue()] = '-';
            else
                queue.Enqueue(i, (c, -i));
        }

        buffer = Array.FindAll(buffer, char.IsLetter);
        return new string(buffer);
    }
}