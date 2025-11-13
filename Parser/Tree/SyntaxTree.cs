namespace Parsing.Tree
{
    public class SyntaxTree(BaseNode topNode)
    {
        public BaseNode TopNode { get; set; } = topNode;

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
