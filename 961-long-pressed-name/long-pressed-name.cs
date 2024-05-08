public class Solution
{
    public bool IsLongPressedName(ReadOnlySpan<char> name, ReadOnlySpan<char> typed)
    {
        //Console.WriteLine($"{name} {typed}");
        if (name.IsEmpty || typed.IsEmpty)
            return name.IsEmpty && typed.IsEmpty;

        var i = 0;
        while (i < typed.Length && typed[i] == typed[0])
            i += 1;

        var j = 0;
        while (j < name.Length && name[j] == typed[0])
            j += 1;

        //Console.WriteLine($"i={i} j={j}");
        return i >= j && j != 0 && IsLongPressedName(name[j..], typed[i..]);
    }
}