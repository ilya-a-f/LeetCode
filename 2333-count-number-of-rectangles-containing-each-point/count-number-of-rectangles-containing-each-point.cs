public class Solution {
    public int[] CountRectangles(int[][] rectangles, int[][] points) {
        int[] ans= new int[points.Length];
        Dictionary<int,List<int>> d=new();
        //create dictionary based on each y >>>list of x with same y
        //as y constraint is 0 to 100
        foreach(int[] arr in rectangles){
            d.TryAdd(arr[1],new List<int>());
            d[arr[1]].Add(arr[0]);
        }
        //sorting lis of x for each y
        foreach(var v in d){
                d[v.Key].Sort();
        }
             int j=0;
        foreach(int[] point  in points){
           
               int  count=0;
               //foreach y >=the point y,find the x and filter out x if its small
               for(int i=point[1];i<=100;i++){
                   if(d.ContainsKey(i)){
                    int index=BS(point[0],d[i]);
                    count+= d[i].Count-index;
                    
                   // Console.WriteLine(point[0]+","+index+","+count);
                   }
               }
               ans[j]=count;
                    
                    

               j++;
        }
       
        return ans;
    }
    public int BS(int x, List<int> xList){
        int left=0;int right=xList.Count-1;
        while(left<=right){
                int mid=left+(right-left)/2;
                if(x<=xList[mid])
                   right=mid-1;
                else
                     left=mid+1;
        }
        return left;
    }
}