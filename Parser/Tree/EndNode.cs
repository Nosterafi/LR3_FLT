using LexicalAnalysis;
using LexicalMachine;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Parsing.Tree
{
    public class EndNode(Token? value = null) : BaseNode
    {
        private readonly Token? value = value;

        public override string Name => value?.Value ?? "\\empty";

        public TokenKind ValueType => value?.Type ??
            throw new InvalidOperationException("У данного узла отсутсвует токен-значение");

        public override void Accept(IVisitor visitor) =>
            visitor.VisitEndNode(this);
    }
}
