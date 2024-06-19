public class Solution
{
    public IList<int> BeautifulIndices(string s, string a, string b, int k)
    {
        var list_i = FindIndexes(a);
        var list_j = FindIndexes(b);

        //Console.WriteLine(string.Join(",", list_i));
        //Console.WriteLine(string.Join(",", list_j));

        var result = new List<int>();

        foreach (var i in list_i)
        {
            var start = list_j.BinarySearch(i - k);
            var end = list_j.BinarySearch(i + k);
            start = start < 0 ? ~start : start;
            end = Math.Abs(end + 1);

            if (end > start)
                result.Add(i);
        }

        return result;

        List<int> FindIndexes(string str)
        {
            var start = -1;
            var list = new List<int>();

            while ((start = s.IndexOf(str, start + 1)) >= 0)
                list.Add(start);

            return list;
        }
    }
}