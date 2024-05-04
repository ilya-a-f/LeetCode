public class Solution
{
    public int NumRescueBoats(int[] people, int limit)
    {
        Array.Sort(people);

        var left = 0;
        var right = people.Length - 1;
        var result = 0;

        while (left <= right)
        {
            left += (people[left] + people[right] <= limit) ? 1 : 0;
            right -= 1;
            result += 1;
        }

        return result;
    }
}