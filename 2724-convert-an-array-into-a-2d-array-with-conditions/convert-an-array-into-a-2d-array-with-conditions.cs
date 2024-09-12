public class Solution
{
    public IList<IList<int>> FindMatrix(int[] nums)
    {
        var rows = new List<HashSet<int>>();
        
        foreach (var num in nums)
        {
            var added = false;

            foreach (var row in rows)
                if (added = row.Add(num))
                    break;
            
            if (!added)
                rows.Add(new([num]));
        }

        return rows.Select(s => s.ToList()).ToList<IList<int>>();
    }
}