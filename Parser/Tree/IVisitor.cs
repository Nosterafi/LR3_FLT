namespace Parsing.Tree
{
    public interface IVisitor
    {
        void VisitInnerNode(InnerNode node);

        void VisitEndNode(EndNode node);
    }
}
