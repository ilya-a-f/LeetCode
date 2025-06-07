public class Solution
{
    public string ClearStars(string s)
    {
        var buffer = s.ToCharArray();
        var queue = new PriorityQueue<int, int>();

        for (var i = 0; i < s.Length; i++)
        {
            var c = buffer[i];

            if (c == '*')
                buffer[queue.Dequeue()] = '-';
            else
                queue.Enqueue(i, c * 1000_000 - i);
        }

        buffer = Array.FindAll(buffer, char.IsLetter);
        return new string(buffer);
    }
}