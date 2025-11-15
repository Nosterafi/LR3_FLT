using LexicalAnalysis;

///<summary>
/// Классы узлов дерева.
/// Нумерованные названия обозначают классы, соответствующие разным альтернативам нетерминала.
///</summary>
namespace Parsing.Tree
{
    public abstract class SPrimeNode() : InnerNode("SPrime");

    public abstract class ANode() : InnerNode("A");

    public class SNode() : InnerNode("S")
    {
        public override void Accept(IVisitor visitor) =>
            visitor.VisitSNode(this);
    }

    public class SPrime1Node : SPrime2Node
    {
        public override void Accept(IVisitor visitor) =>
            visitor.VisitSPrime1Node(this);
    }

    public class SPrime2Node : SPrimeNode
    {
        public override void Accept(IVisitor visitor) =>
            visitor.VisitSPrime2Node(this);
    }

    public class A1Node : ANode
    {
        public override void Accept(IVisitor visitor) =>
            visitor.VisitA1Node(this);
    }

    public class A2Node : ANode
    {
        public override void Accept(IVisitor visitor) =>
            visitor.VisitA2Node(this);
    }

    public class BNode() : InnerNode("B")
    {
        public override void Accept(IVisitor visitor) =>
            visitor.VisitBNode(this);
    }

    public class NumberNode(Token value) : EndNode(value)
    {
        public override void Accept(IVisitor visitor) =>
            visitor.VisitNumberNode(this);
    }

    public class IdentifierNode(Token value) : EndNode(value)
    {
        public override void Accept(IVisitor visitor) =>
            visitor.VisitIdentifierNode(this);
    }

    public class EmptyNode : EndNode
    {
        public override void Accept(IVisitor visitor) =>
            visitor.VisitEmptyNode(this);
    }
}
