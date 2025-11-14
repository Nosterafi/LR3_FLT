using LexicalAnalysis;
using LexicalMachine;

namespace Parsing.Tree
{
    /// <summary>
    /// Представляет конечный узел синтаксического дерева, содержащий токен.
    /// </summary>
    public class EndNode(Token? value = null) : BaseNode
    {
        private readonly Token? value = value;

        /// <summary>
        /// Получает имя узла, основанное на значении токена или строке "\empty" при отсутствии токена.
        /// </summary>
        public override string Name => value?.Value ?? "\\empty";

        /// <summary>
        /// Получает тип токена, связанного с узлом.
        /// </summary>
        /// <exception cref="InvalidOperationException">Выбрасывается, если узел не содержит токен.</exception>
        public TokenKind ValueType => value?.Type ??
            throw new InvalidOperationException("У данного узла отсутствует токен-значение");

        /// <summary>
        /// Принимает посетителя для обработки конечного узла.
        /// </summary>
        /// <param name="visitor">Посетитель для обработки узла.</param>
        public override void Accept(IVisitor visitor) =>
            visitor.VisitEndNode(this);
    }
}
