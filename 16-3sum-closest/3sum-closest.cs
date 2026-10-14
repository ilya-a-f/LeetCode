public class Solution {
    public int ThreeSumClosest(int[] nums, int target) {
        Array.Sort(nums);
        int close=nums[0]+nums[1]+nums[2];
        for(int i=0;i<nums.Length-2;i++){
            if(i>0 && nums[i-1]==nums[i]) continue;
            int left=i+1;
            int right=nums.Length-1;
            while(left<right){
                int sm=nums[i]+nums[left]+nums[right];
                if(sm==target){
                    return target;

                }
                if(Math.Abs(sm-target)<Math.Abs(close-target)){
                    close=sm;
                }
                else if(sm<target){
                    left++;
                }
                else{
                    right--;
                }
            }
        }
        return close;
        
    }
}