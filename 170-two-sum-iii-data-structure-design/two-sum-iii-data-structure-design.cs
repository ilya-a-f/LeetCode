public class TwoSum
{
    Dictionary<int, int> nums = new();

    public void Add(int number) =>
        nums[number] = nums.GetValueOrDefault(number) + 1;

    public bool Find(int value) => nums.Keys.Any(n =>
        n * 2 == value && nums.GetValueOrDefault(n) >= 2 ||
        n * 2 != value && nums.ContainsKey(value - n));
}
