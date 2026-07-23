public class Solution
{
    public int MaxLength(IList<string> arr)
    {
        var result = 0;
        var n = arr.Count;
        var chars = new int[n];
        var invalid = new bool[n];

        for (var i = 0; i < n; i++)
        {
            foreach (var c in arr[i])
            {
                invalid[i] |= (chars[i] & 1 << c) != 0;
                chars[i] |= 1 << c;
            }
        }

        Generate(index: 0, current: 0, length: 0);
        return result;

        void Generate(int index, int current, int length)
        {
            result = Math.Max(result, length);

            for (var i = index; i < arr.Count; i++)
            {
                if ((current & chars[i]) != 0 || invalid[i])
                    continue;
                
                Generate(i + 1, current | chars[i], length + arr[i].Length);
            }
        }
    }
}