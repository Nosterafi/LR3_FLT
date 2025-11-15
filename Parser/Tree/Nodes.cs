using LexicalAnalysis;
using LexicalMachine;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Parsing.Tree
{
    public class SNode() : InnerNode("S")
    {
        public override void Accept(IVisitor visitor) =>
            visitor.VisitSNode(this);
    }

    public class SPrimeNode() : InnerNode("SPrime")
    {
        public override void Accept(IVisitor visitor) =>
            visitor.VisitSPrimeNode(this);
    }

    public class ANode() : InnerNode("A")
    {
        public override void Accept(IVisitor visitor) =>
            visitor.VisitANode(this);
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
