public class Solution
{
    public int BeautySum(string s)
    {
        var result = 0;
        var freq = new int['z' - 'a' + 1];
        var set = new SortedSet<(int F, char C)>();

        for (var i = 0; i < s.Length; i++, Clear())
        for (var j = i; j < s.Length; j++)
        {
            ref var f = ref freq[s[j] - 'a'];
           
            if (f != 0)
                set.Remove((f, s[j]));

            set.Add((++f, s[j]));

            result += set.Max.F - set.Min.F;
        }

        return result;

        void Clear()
        {
            Array.Clear(freq);
            set.Clear();
        }
    }
}