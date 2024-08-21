public class Solution
{
    public IList<IList<int>> Permute(int[] nums)
    {
        var result = new List<IList<int>>();
        var current = new List<int>();
        var selected = new bool[nums.Length];
        Generate();
        return result;

        void Generate()
        {
            if (current.Count == nums.Length)
            {
                result.Add([..current]);
                return;
            }

            for (var i = 0; i < nums.Length; i++)
            {
                if (!selected[i])
                {
                    current.Add(nums[i]);
                    selected[i] = true;
                    Generate();
                    current.RemoveAt(current.Count - 1);
                    selected[i] = false;
                }
            }
        }
    }
}