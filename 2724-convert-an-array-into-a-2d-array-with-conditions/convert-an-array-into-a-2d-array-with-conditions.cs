public class Solution
{
    public IList<IList<int>> FindMatrix(int[] nums)
    {
        var result = new List<IList<int>>();
        
        foreach (var num in nums)
        {
            var added = false;

            foreach (var row in result)
            {
                if (!row.Contains(num))
                {
                    row.Add(num);
                    added = true;
                    break;
                }
            }
            
            if (!added)
                result.Add(new List<int>([num]));
        }

        return result;
    }
}