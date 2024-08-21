public class Solution
{
    public IList<IList<int>> PermuteUnique(int[] nums)
    {
        Array.Sort(nums);
        var result = new List<IList<int>>();
        var current = new List<int>();
        Generate(selected: 0);
        return result;

        void Generate(int selected)
        {
            if (current.Count == nums.Length)
            {
                result.Add([..current]);
                return;
            }

            var prev = int.MinValue;

            for (var i = 0; i < nums.Length; i++)
            {
                if ((selected & 1 << i) == 0 && nums[i] != prev)
                {
                    prev = nums[i];
                    current.Add(nums[i]);
                    Generate(selected | 1 << i);
                    current.RemoveAt(current.Count - 1);
                }
            }
        }
    }
}