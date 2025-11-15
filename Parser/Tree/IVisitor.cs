namespace Parsing.Tree
{
    /// <summary>
    /// Определяет интерфейс посетителя для обхода узлов синтаксического дерева.
    /// </summary>
    public interface IVisitor
    {
        /// <summary>
        /// Обрабатывает внутренний узел, соответствующий нетерминалу S.
        /// </summary>
        /// <param name="node">Узел для обработки.</param>
        void VisitSNode(SNode node);

        /// <summary>
        /// Обрабатывает внутренний узел, соответствующий нетерминалу SPrime.
        /// </summary>
        /// <param name="node">Узел для обработки.</param>
        void VisitSPrimeNode(SPrimeNode node);

        /// <summary>
        /// Обрабатывает внутренний узел, соответствующий нетерминалу A.
        /// </summary>
        /// <param name="node">Узел для обработки.</param>
        void VisitANode(ANode node);

        /// <summary>
        /// Обрабатывает внутренний узел, соответствующий нетерминалу B.
        /// </summary>
        /// <param name="node">Узел для обработки.</param>
        void VisitBNode(BNode node);

        /// <summary>
        /// Обрабатывает конечный узел, соответствующий числу.
        /// </summary>
        /// <param name="node">Узел для обработки.</param>
        void VisitNumberNode(NumberNode node);

        /// <summary>
        /// Обрабатывает конечный узел, соответствующий буквенного слова.
        /// </summary>
        /// <param name="node">Узел для обработки.</param>
        void VisitIdentifierNode(IdentifierNode node);

        /// <summary>
        /// Обрабатывает конечный узел, соответствующий буквенного сл.
        /// </summary>
        /// <param name="node">Узел для обработки.</param>
        void VisitEmptyNode(EmptyNode node);
    }
}
