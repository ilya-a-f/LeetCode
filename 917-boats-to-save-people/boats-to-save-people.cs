public class Solution
{
    public int NumRescueBoats(int[] people, int limit)
    {
        Array.Sort(people);
        var boats = 0;
        var left = 0;
        var right = people.Length - 1;

        while (left <= right)
        {
            left += (people[left] + people[right] <= limit) ? 1 : 0;
            right -= 1;
            boats += 1;
        }

        return boats;
    }
}