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
        int preCount = 0;
        var di = new Dictionary<int, int>();

        for(int i = 0; i < inorder.Length; i++){
            di[inorder[i]] = i;
        }

        return Traverse(ref preCount, preorder, 0, inorder.Length - 1, di);
    }

    public TreeNode Traverse(ref int preCount, int[] preorder, int start, 
                                    int end, Dictionary<int, int> di){
        if(start > end) return null;

        var result = new TreeNode(preorder[preCount]);
        preCount++;

        result.left = Traverse(ref preCount, preorder, start, di[result.val] - 1, di);
        
        result.right = Traverse(ref preCount, preorder, di[result.val] + 1, end, di);

        return result;
    }
}
