namespace Parsing.Tree
{
    /// <summary>
    /// Представляет синтаксическое дерево и обеспечивает его обход в глубину.
    /// </summary>
    public class SyntaxTree(BaseNode topNode)
    {
        /// <summary>
        /// Получает или задает корневой узел синтаксического дерева.
        /// </summary>
        public BaseNode TopNode { get; set; } = topNode;

        /// <summary>
        /// Выполняет обход синтаксического дерева в глубину с использованием посетителя.
        /// </summary>
        /// <param name="visitor">Посетитель для обработки узлов дерева.</param>
        public void Accept(IVisitor visitor)
        {
            ArgumentNullException.ThrowIfNull(TopNode);
            var stack = new Stack<BaseNode>();
            stack.Push(TopNode);

            while (stack.Count > 0)
            {
                var curNode = stack.Pop();
                curNode.Accept(visitor);

                if (curNode is not InnerNode innerNode)
                    continue;

                foreach (var subNode in innerNode.Childrens.Reverse())
                    stack.Push(subNode);
            }
        }
    }
}