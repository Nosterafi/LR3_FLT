using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Parsing.Tree
{
    public class InnerNode(string name) : BaseNode
    {
        private readonly string name = name;
        public readonly HashSet<BaseNode> Childrens = [];

        public override string Name => name;

        public override void Accept(IVisitor visitor) =>
            visitor.VisitInnerNode(this);
    }
}
