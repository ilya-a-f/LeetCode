public class TwoSum
{
    Dictionary<int, bool> nums = new();

    public void Add(int number) =>
        nums[number] = nums.ContainsKey(number);

    public bool Find(int value) =>
        int.IsEvenInteger(value) && nums.GetValueOrDefault(value / 2) ||
        nums.Keys.Any(num => nums.ContainsKey(value - num) && num != value / 2);
}
