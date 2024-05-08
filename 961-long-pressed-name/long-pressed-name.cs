public class Solution
{
    public bool IsLongPressedName(ReadOnlySpan<char> name, ReadOnlySpan<char> typed)
    {
        while (!name.IsEmpty && !typed.IsEmpty)
        {
            // Console.WriteLine($"{name} {typed}");
            var i = 0;
            while (i < typed.Length && typed[i] == typed[0])
                i += 1;

            var j = 0;
            while (j < name.Length && name[j] == typed[0])
                j += 1;

            if (j > i || j == 0) return false;

            name = name[j..];
            typed = typed[i..];
        }

        return name.IsEmpty && typed.IsEmpty;
    }
}