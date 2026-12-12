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
    public TreeNode LowestCommonAncestor(TreeNode root, TreeNode p, TreeNode q) {
        var min = Math.Min(p.val, q.val);
        var max = Math.Max(p.val, q.val);

        if(min <= root.val && max >= root.val) return root;

        while(root != null){
            if(root.val > max){
                //go left
                root = root.left;
            }else if(root.val < min){
                //go right
                root = root.right;
            }else{
                break;
            }
        }

        return root;
    }
}
