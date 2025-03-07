public class Solution
{
    public bool CanChange(string start, string target)
    {
        var idxS = 0;
        var idxT = 0;
        var n = start.Length;

        while (idxS < n || idxT < n)
        {
            while (idxS < n && start[idxS] == '_')
                idxS += 1;
            
            while (idxT < n && target[idxT] == '_')
                idxT += 1;
            
            if (idxS == n || idxT == n)
                break;
            
            if (start[idxS] != target[idxT])
                return false;
            
            if (start[idxS] == 'L' && idxS < idxT)
                return false;
            
            if (start[idxS] == 'R' && idxS > idxT)
                return false;
            
            idxS += 1;
            idxT += 1;
        }

        return idxS == n && idxT == n;
    }
}