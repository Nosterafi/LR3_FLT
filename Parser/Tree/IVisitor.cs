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
        /// Обрабатывает внутренний узел, соответствующий нетерминалу SPrime (при первой альтернативе).
        /// </summary>
        /// <param name="node">Узел для обработки.</param>
        void VisitSPrime1Node(SPrime1Node node);

        /// <summary>
        /// Обрабатывает внутренний узел, соответствующий нетерминалу SPrime (при второй альтернативе).
        /// </summary>
        /// <param name="node">Узел для обработки.</param>
        void VisitSPrime2Node(SPrime2Node node);

        /// <summary>
        /// Обрабатывает внутренний узел, соответствующий нетерминалу A (при первой альтернативе).
        /// </summary>
        /// <param name="node">Узел для обработки.</param>
        void VisitA1Node(A1Node node);

        /// <summary>
        /// Обрабатывает внутренний узел, соответствующий нетерминалу A (при второй альтернативе).
        /// </summary>
        /// <param name="node">Узел для обработки.</param>
        void VisitA2Node(A2Node node);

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
        /// Обрабатывает конечный узел, соответствующий буквенному слову.
        /// </summary>
        /// <param name="node">Узел для обработки.</param>
        void VisitIdentifierNode(IdentifierNode node);

        /// <summary>
        /// Обрабатывает конечный узел, соответствующий пустому порождению.
        /// </summary>
        /// <param name="node">Узел для обработки.</param>
        void VisitEmptyNode(EmptyNode node);
    }
}
