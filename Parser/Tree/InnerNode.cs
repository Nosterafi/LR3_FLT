namespace Parsing.Tree
{
    /// <summary>
    /// Представляет внутренний узел синтаксического дерева, содержащий дочерние узлы.
    /// </summary>
    public abstract class InnerNode(string name) : BaseNode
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
    }
}
