public class TwoSum
{
    Dictionary<int, bool> nums = new();

    public void Add(int number) =>
        nums[number] = nums.ContainsKey(number);

    public bool Find(int value) => nums.Keys.Any(n =>
        n * 2 == value && nums.GetValueOrDefault(n) ||
        n * 2 != value && nums.ContainsKey(value - n));
}
