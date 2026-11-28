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
    public TreeNode DeleteNode(TreeNode root, int key) {
        if(root == null) {
            return root;
        }

        if(root.val > key) {
            root.left = DeleteNode(root.left, key);
        } else if(root.val < key) {
            root.right = DeleteNode(root.right, key);
        } else {
            root = GetNodeToReplace(root);
        }

        return root;
    }

    private TreeNode GetNodeToReplace(TreeNode root) {
        if(root.left == null) {
            return root.right;
        }

        if(root.right == null) {
            return root.left;
        }

        TreeNode tmp = root.right;
        while(tmp != null && tmp.left != null) {
            tmp = tmp.left;
        }

        root.val = tmp.val;
        root.right = DeleteSuccessor(root.right);

        return root;
    }

    private TreeNode DeleteSuccessor(TreeNode root) {
        if(root.left == null) {
            return root.right;
        }

        root.left = DeleteSuccessor(root.left);

        return root;
    }
}