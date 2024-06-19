public class Solution
{
    public IList<int> BeautifulIndices(string s, string a, string b, int k)
    {
        var indexes_i = FindIndexes(a);
        var indexes_j = FindIndexes(b);

        indexes_i.RemoveAll(i =>
        {
            var start = indexes_j.BinarySearch(i - k);
            var end = indexes_j.BinarySearch(i + k);

            start = start < 0 ? ~start : start;
            end = Math.Abs(end + 1);

            return start == end;
        });

        return indexes_i;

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