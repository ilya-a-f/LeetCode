public class TwoSum
{
    Dictionary<int, bool> nums = new();

    public void Add(int number) =>
        nums[number] = nums.ContainsKey(number);

    public bool Find(int value) =>
        nums.Keys.Any(n => n + n == value ?
            nums[n] : nums.ContainsKey(value - n));
}
