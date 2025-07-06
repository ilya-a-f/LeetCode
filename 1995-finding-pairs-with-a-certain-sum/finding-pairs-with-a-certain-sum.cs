public class FindSumPairs
{
    int[] nums1;
    Dictionary<int, int> nums2Index;
    Dictionary<int, int> nums2Value;

    public FindSumPairs(int[] nums1, int[] nums2)
    {
        this.nums1 = nums1;
        this.nums2Index = nums2.Index().ToDictionary();
        this.nums2Value = nums2.GroupBy(num => num)
            .ToDictionary(g => g.Key, g => g.Count());
    }

    public void Add(int index, int val)
    {
        var prev = nums2Index[index];
        nums2Value[prev] -= 1;
        var next = prev + val;
        nums2Value.TryAdd(next, 0);
        nums2Value[next] += 1;
        nums2Index[index] += val;
        
    }
    
    public int Count(int tot) =>
        nums1.Sum(num1 => nums2Value.GetValueOrDefault(tot - num1));
}