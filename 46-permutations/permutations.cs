public class Solution
{
    public IList<IList<int>> Permute(int[] nums)
    {
        var selected = new bool[nums.Length];
        var result = new List<IList<int>>();
        var current = new List<int>();
        Generate();
        return result;

        void Generate()
        {
            if (current.Count == nums.Length)
            {
                result.Add([..current]);
                return;
            }
            
            for (var j = 0; j < nums.Length; j++)
            {
                if (!selected[j])
                {
                    selected[j] = true;
                    current.Add(nums[j]);

                    Generate();

                    selected[j] = false;
                    current.RemoveAt(current.Count - 1);
                }
            }
        }
    }
}