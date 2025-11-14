namespace Parsing.Tree
{
    /// <summary>
    /// Определяет интерфейс посетителя для обхода узлов синтаксического дерева.
    /// </summary>
    public interface IVisitor
    {
        /// <summary>
        /// Обрабатывает внутренний узел синтаксического дерева.
        /// </summary>
        /// <param name="node">Внутренний узел для обработки.</param>
        void VisitInnerNode(InnerNode node);

        /// <summary>
        /// Обрабатывает конечный узел синтаксического дерева.
        /// </summary>
        /// <param name="node">Конечный узел для обработки.</param>
        void VisitEndNode(EndNode node);
    }
}
