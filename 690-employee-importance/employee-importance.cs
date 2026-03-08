class Solution
{
    public int GetImportance(IList<Employee> employees, int id)
    {
        var result = 0;
        var stack = new Stack<int>([id]);
        var dict = employees.ToDictionary(e => e.id);

        while (stack.TryPop(out var empId))
        {
            var employee = dict[empId];
            result += employee.importance;

            foreach (var subId in employee.subordinates)
                stack.Push(subId);
        }

        return result;
    }
}