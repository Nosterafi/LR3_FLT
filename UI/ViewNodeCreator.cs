using Parsing.Tree;

namespace UI
{
    public class ViewNodeCreator : IVisitor
    {
        private Dictionary<BaseNode, TreeNode> parentsToTreeNodeMap = [];
        private Stack<InnerNode> parentsStack = [];

        private TreeNode? topTreeNode { get; set; }

        private InnerNode? curNode { get; set; }
        
        public TreeNode CreatViewNode(SyntaxTree tree)
        {
            ArgumentNullException.ThrowIfNull(tree);

            parentsToTreeNodeMap.Clear();
            parentsStack.Clear();
            topTreeNode = null;
            curNode = null;

            tree.Accept(this);
            return topTreeNode ?? throw new NullReferenceException("Сгенерированный узел");
        }

        public void VisitEndNode(EndNode node)
        {
            if (curNode == null)
            {
                topTreeNode = new TreeNode($"\"{node.Name}\"");
                return;
            }

            MoveToParent(node);
            parentsToTreeNodeMap[curNode].Nodes.Add(new TreeNode($"\"{node.Name}\""));
        }

        public void VisitInnerNode(InnerNode node)
        {
            if (curNode == null)
            {
                topTreeNode = new TreeNode(node.Name);
                curNode = node;
                parentsToTreeNodeMap[node] = topTreeNode;
                return;
            }

            if (parentsStack.Count > 0) MoveToParent(node);

            var newTreeNode = new TreeNode(node.Name);
            parentsToTreeNodeMap[curNode].Nodes.Add(newTreeNode);
            parentsToTreeNodeMap[node] = newTreeNode;

            parentsStack.Push(curNode);
            curNode = node;
        }

        private void MoveToParent(BaseNode children)
        {
            while (!curNode.Childrens.Contains(children))
                curNode = parentsStack.Pop();
        }
    }
}
