using Parsing.Tree;

namespace UI
{
    /// <summary>
    /// Посетитель для преобразования синтаксического дерева в иерархию TreeNode для отображения в TreeView.
    /// </summary>
    public class ViewNodeCreator : IVisitor
    {
        private Dictionary<BaseNode, TreeNode> parentsToTreeNodeMap = [];
        private Stack<InnerNode> parentsStack = [];

        private TreeNode? TopTreeNode { get; set; }

        private InnerNode? CurNode { get; set; }

        /// <summary>
        /// Создает TreeNode из синтаксического дерева для отображения в пользовательском интерфейсе.
        /// </summary>
        /// <param name="tree">Синтаксическое дерево для преобразования.</param>
        /// <returns>Корневой узел TreeView, представляющий синтаксическое дерево.</returns>
        public TreeNode CreatViewNode(SyntaxTree tree)
        {
            ArgumentNullException.ThrowIfNull(tree);

            parentsToTreeNodeMap.Clear();
            parentsStack.Clear();
            TopTreeNode = null;
            CurNode = null;

            tree.Accept(this);
            return TopTreeNode ?? throw new NullReferenceException("Сгенерированный узел");
        }

        public void VisitSNode(SNode node) => VisitInnerNode(node);

        public void VisitSPrime1Node(SPrime1Node node) => VisitInnerNode(node);

        public void VisitSPrime2Node(SPrime2Node node) => VisitInnerNode(node);

        public void VisitA1Node(A1Node node) => VisitInnerNode(node);

        public void VisitA2Node(A2Node node) => VisitInnerNode(node);

        public void VisitBNode(BNode node) => VisitInnerNode(node);

        public void VisitNumberNode(NumberNode node) => VisitEndNode(node);

        public void VisitIdentifierNode(IdentifierNode node) => VisitEndNode(node);

        public void VisitEmptyNode(EmptyNode node) => VisitEndNode(node);

        /// <summary>
        /// Обрабатывает конечный узел синтаксического дерева, создавая соответствующий TreeNode.
        /// </summary>
        /// <param name="node">Конечный узел для обработки.</param>
        private void VisitEndNode(EndNode node)
        {
            if (CurNode == null)
            {
                TopTreeNode = new TreeNode($"\"{node.Name}\"");
                return;
            }

            MoveToParent(node);
            parentsToTreeNodeMap[CurNode].Nodes.Add(new TreeNode($"\"{node.Name}\""));
        }

        /// <summary>
        /// Обрабатывает внутренний узел синтаксического дерева, создавая соответствующий TreeNode и управляя иерархией.
        /// </summary>
        /// <param name="node">Внутренний узел для обработки.</param>
        private void VisitInnerNode(InnerNode node)
        {
            if (CurNode == null)
            {
                TopTreeNode = new TreeNode(node.Name);
                CurNode = node;
                parentsToTreeNodeMap[node] = TopTreeNode;
                return;
            }

            if (parentsStack.Count > 0) MoveToParent(node);

            var newTreeNode = new TreeNode(node.Name);
            parentsToTreeNodeMap[CurNode].Nodes.Add(newTreeNode);
            parentsToTreeNodeMap[node] = newTreeNode;

            parentsStack.Push(CurNode);
            CurNode = node;
        }

        /// <summary>
        /// Находит корректного родительского узла в стеке для указанного дочернего узла.
        /// </summary>
        /// <param name="children">Дочерний узел, для которого ищется родитель.</param>
        private void MoveToParent(BaseNode children)
        {
            ArgumentNullException.ThrowIfNull(CurNode);

            while (!CurNode.Childrens.Contains(children))
                CurNode = parentsStack.Pop();
        }
    }
}