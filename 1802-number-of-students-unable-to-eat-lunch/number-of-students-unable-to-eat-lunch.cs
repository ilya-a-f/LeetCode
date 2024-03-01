public class Solution
{
    public int CountStudents(int[] students, int[] sandwiches)
    {
        var queue = new int[2];

        foreach (var student in students)
        {
            queue[student] += 1;
        }

        foreach (var sandwich in sandwiches)
        {
            if (queue[sandwich] == 0)
            {
                return queue.Sum();
            }
            else
            {
                queue[sandwich] -= 1;
            }
        }

        return 0;
    }
}