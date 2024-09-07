public class TwoSum
{
    Dictionary<int, int> numbers = new();

    public void Add(int number) =>
        numbers[number] = numbers.GetValueOrDefault(number) + 1;

    public bool Find(int value)
    {
        foreach (var number in numbers.Keys)
        {
            if (number * 2 == value && numbers.GetValueOrDefault(number) >= 2)
                return true;
            else if (number * 2 != value && numbers.ContainsKey(value - number))
                return true;
        }
        
        return false;
    }        
}
