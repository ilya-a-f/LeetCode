public class Solution
{
    public int CountCharacters(string[] words, string chars)
    {
        var count = CountCharacters(chars);
        return words
            .Where(word => CountCharacters(word).Zip(count).All(p => p.First <= p.Second))
            .Sum(word => word.Length);
    } 

    public int[] CountCharacters(string s)
    {
        var counter = new int['z' - 'a' + 1];

        foreach (var c in s)
            counter[c - 'a'] += 1;

        return counter;
    }
}