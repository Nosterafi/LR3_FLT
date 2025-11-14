namespace Parsing.Tree
{
    /// <summary>
    /// Абстрактный базовый класс для всех узлов синтаксического дерева.
    /// </summary>
    public abstract class BaseNode
    {
        private static int idCounter = 0;

        private readonly int id;

        /// <summary>
        /// Получает имя узла для отображения и идентификации.
        /// </summary>
        public abstract string Name { get; }

        /// <summary>
        /// Инициализирует новый экземпляр класса BaseNode с уникальным идентификатором.
        /// </summary>
        public BaseNode()
        {
            unchecked { id = idCounter++; }
        }

        /// <summary>
        /// Принимает посетителя для обработки узла в соответствии с паттерном Visitor.
        /// </summary>
        /// <param name="visitor">Посетитель для обработки узла.</param>
        public abstract void Accept(IVisitor visitor);

        /// <summary>
        /// Возвращает хэш-код узла, основанный на уникальном идентификаторе.
        /// </summary>
        /// <returns>Хэш-код узла.</returns>
        public override int GetHashCode() => id;
    }
}

