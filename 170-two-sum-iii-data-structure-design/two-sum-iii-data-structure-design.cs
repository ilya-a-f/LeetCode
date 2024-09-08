public class TwoSum
{
    Dictionary<int, bool> nums = new();

    public void Add(int number) =>
        nums[number] = nums.ContainsKey(number);

    public bool Find(int value) => nums.Any(kv =>
        kv.Key + kv.Key == value && kv.Value ||
        kv.Key + kv.Key != value && nums.ContainsKey(value - kv.Key));
}
