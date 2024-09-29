public class Solution
{
    public char KthCharacter(int k)
    {
        return Chars().ElementAt(k - 1);

        IEnumerable<char> Chars()
        {
            var word = new List<char>("a");
            yield return word[0];

            while (true)
            {
                var count = word.Count;
                for (var i = 0; i < count; i++)
                {
                    var next = word[i] == 'z' ? 'a' : (char)(word[i] + 1);
                    word.Add(next);
                    yield return next;
                }
            }
        }
    }
}