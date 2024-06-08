public class Solution {
    public int[] CountRectangles(int[][] rectangles, int[][] points) {
        //create dictionary based on each y >>>list of x with same y
        //as y constraint is 0 to 100
        var ans= new int[points.Length];
        Dictionary<int,List<int>> d=new();

        //loop through arr in rectangles, add arr[1] and int list to d
        //add index at arr[1] with arr[0]
        foreach(int[] arr in rectangles){
            d.TryAdd(arr[1],new List<int>());
            d[arr[1]].Add(arr[0]);
        }

        //sorting lis of x for each y
        foreach(var v in d)
                d[v.Key].Sort();

        int j = 0;
        foreach(int[] point  in points){
               int count=0;

               //foreach y >=the point y,find the x and filter out x if its small
               for(int i=point[1];i<=100;i++){
                //if dictionary contains current key, binary search index, and increase count.
                if(d.ContainsKey(i)){
                int index=BS(point[0],d[i]);
                count+= d[i].Count-index;
                }
               }
               ans[j]=count;
               j++;
        }
        return ans;
    }

    public int BS(int x, List<int> xList){
        //set boundaries
        int left=0;int right=xList.Count-1;

        while(left<=right){
            //find mid index
            int mid=left+(right-left)/2;
            //if x is less than or equal to list at mid index, shift right to left by 1 index
            //else shift left to right by 1 index.
            if(x<=xList[mid])
               right=mid-1;
            else
                left=mid+1;
        }
        return left;
    }
}