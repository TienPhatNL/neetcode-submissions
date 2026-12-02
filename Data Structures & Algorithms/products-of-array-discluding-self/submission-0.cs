public class Solution {
    public int[] ProductExceptSelf(int[] nums) {
        int n = nums.Length;
        var result = new int[n];
        int leftProd = 1;

        for(int i = 0; i < n; i++){
            result[i] = leftProd;
            leftProd *=  nums[i];
        }

        int rightProd = 1;
        for(int j = n - 1; j >=0; j--){
            result[j] *= rightProd;
            rightProd *= nums[j];
        }

        return result;
    }
}
