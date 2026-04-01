public class Solution
{
    public IList<int> KillProcess(IList<int> pid, IList<int> ppid, int kill)
    {
        var processes = GetProcesses(pid, ppid);
        var result = new List<int>();
        var stack = new Stack<int>();
        stack.Push(kill);

        while (stack.Any())
        {
            var currentPid = stack.Pop();
            result.Add(currentPid);
            foreach (var childPid in processes[currentPid])
            {
                stack.Push(childPid);
            }
        }

        return result;
    }

    public Dictionary<int, List<int>> GetProcesses(IList<int> pid, IList<int> ppid)
    {
        var processes = new Dictionary<int, List<int>>();
        for (var i = 0; i < ppid.Count; i++)
        {
            var parentPid = ppid[i];
            var childPid = pid[i];

            if (!processes.ContainsKey(parentPid))
            {
                processes[parentPid] = new();
            }

            if (!processes.ContainsKey(childPid))
            {                
                processes[childPid] = new();
            }

            processes[parentPid].Add(childPid);
        }

        return processes;
    }
}