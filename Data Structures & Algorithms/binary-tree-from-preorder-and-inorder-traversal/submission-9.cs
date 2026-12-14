/**
 * Definition for a binary tree node.
 * public class TreeNode {
 *     public int val;
 *     public TreeNode left;
 *     public TreeNode right;
 *     public TreeNode(int val=0, TreeNode left=null, TreeNode right=null) {
 *         this.val = val;
 *         this.left = left;
 *         this.right = right;
 *     }
 * }
 */

public class Solution {
    public TreeNode BuildTree(int[] preorder, int[] inorder) {
        int preCount = 0, start = 0, end = inorder.Length - 1;
        TreeNode result = null;
        result = Traverse(ref preCount, preorder, inorder, result, start, end);
        return result;
    }

    public TreeNode Traverse(ref int preCount, int[] preorder, int[] inorder, TreeNode result, 
                                int start, int end){
        if(start > end) return null;

        result = new TreeNode(preorder[preCount]);
        preCount++;

        for(int i = start; i <= end; i++){
            if(result.val == inorder[i]){
                result.left = Traverse(ref preCount, preorder, inorder, result, start, i - 1);
            }
        }

        for(int i = start; i <= end; i++){
            if(result.val == inorder[i]){
                result.right = Traverse(ref preCount, preorder, inorder, result, i + 1, end);
            }
        }

        return result;
    }
}
