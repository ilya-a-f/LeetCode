public class Solution
{
    public IList<int> BeautifulIndices(string s, string a, string b, int k)
    {
        var indices_i = FindIndices(s, a);
        var indices_j = FindIndices(s, b);

        indices_i.RemoveAll(i =>
        {
            var index = indices_j.BinarySearch(i - k);
            index = index < 0 ? ~index : index;
            return index == indices_j.Count || Math.Abs(indices_j[index] - i) > k;
        });

        return indices_i;
    }

    public List<int> FindIndices(string s, string v)
    {
        var index = -1;
        var indices = new List<int>();

        while ((index = s.IndexOf(v, index + 1)) >= 0)
            indices.Add(index);

        return indices;
    }
}