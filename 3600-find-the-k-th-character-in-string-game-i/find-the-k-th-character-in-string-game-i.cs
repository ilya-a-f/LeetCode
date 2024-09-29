public class Solution
{
    public char KthCharacter(int k)
    {
        var word = new List<char>("a");

        while (true)
        {
            var count = word.Count;
            for (var i = 0; i < count; i++)
            {
                if (word.Count == k)
                    return word[^1];

                var next = word[i] == 'z' ? 'a' : (char)(word[i] + 1);
                word.Add(next);
            }            
        }

        return word[^1];
    }
}