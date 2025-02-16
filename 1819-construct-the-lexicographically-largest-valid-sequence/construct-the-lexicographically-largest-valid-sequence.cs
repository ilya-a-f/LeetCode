public class Solution
{
    public int[] ConstructDistancedSequence(int n)
    {
        var len = 2 * n - 1;
        var result = new int[len];
        var visited = new HashSet<int>();
        Search(index: 0);
        return result;

        bool Search(int index)
        {
            if (index == len)
            {
                return true;
            }
           
            if (result[index] != 0)
            {
                return Search(index + 1);
            }

            for (var i = n; i >= 1; i--)
            {
                if (!visited.Contains(i))
                {                
                    var delta = i == 1 ? 0 : i;
                    if (index + delta >= len ||
                        result[index + delta] != 0)
                        continue;

                    visited.Add(i);
                    result[index] = i;
                    result[index + delta] = i;

                    if (Search(index + 1))
                        return true;

                    visited.Remove(i);
                    result[index] = 0;
                    result[index + delta] = 0;                    
                }
            }

            return false;
        }
    }
}