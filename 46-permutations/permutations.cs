public class Solution
{
    public IList<IList<int>> Permute(int[] nums)
    {
        var result = new List<IList<int>>();
        var current = new List<int>();
        Generate(selected: 0);
        return result;

        void Generate(int selected)
        {
            if (current.Count == nums.Length)
            {
                var copy = current.ToList();
                result.Add(copy);
                return;
            }

            for (var i = 0; i < nums.Length; i++)
            {
                if ((selected & 1 << i) == 0)
                {
                    current.Add(nums[i]);
                    Generate(selected | 1 << i);
                    current.RemoveAt(current.Count - 1);
                }
            }
        }
    }
}