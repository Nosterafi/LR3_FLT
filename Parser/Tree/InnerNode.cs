namespace Parsing.Tree
{
    /// <summary>
    /// Представляет внутренний узел синтаксического дерева, содержащий дочерние узлы.
    /// </summary>
    public class InnerNode(string name) : BaseNode
    {
        private readonly string name = name;

        /// <summary>
        /// Коллекция дочерних узлов текущего узла.
        /// </summary>
        public readonly HashSet<BaseNode> Childrens = [];

        /// <summary>
        /// Получает имя внутреннего узла.
        /// </summary>
        public override string Name => name;

        /// <summary>
        /// Принимает посетителя для обработки внутреннего узла.
        /// </summary>
        /// <param name="visitor">Посетитель для обработки узла.</param>
        public override void Accept(IVisitor visitor) =>
            visitor.VisitInnerNode(this);
    }
}
