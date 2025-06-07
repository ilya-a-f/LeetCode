public class Solution
{
    public string ClearStars(string s)
    {
        var buffer = s.ToCharArray();
        var stacks = new Stack<int>['z' + 1];
        var chrset = new SortedSet<char>();

        for (var i = 0; i < buffer.Length; i++)
        {
            if (buffer[i] == '*')
            {
                var c = chrset.Min;
                var index = stacks[c].Pop();
                buffer[index] = '-';

                if (stacks[c].Count == 0)
                    chrset.Remove(c);
            }
            else
            {
                var c = buffer[i];
                stacks[c] ??= new();
                stacks[c].Push(i);

                if (stacks[c].Count == 1)
                    chrset.Add(c);
            }
        }

        return string.Concat(buffer.Where(char.IsLetter));
    }
}