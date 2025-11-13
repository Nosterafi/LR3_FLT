using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Parsing.Tree
{
    public abstract class BaseNode
    {
        private readonly int id = DateTime.Now.GetHashCode();

        public abstract string Name { get; }

        public abstract void Accept(IVisitor visitor);

        public override int GetHashCode() => id;
    }
}
