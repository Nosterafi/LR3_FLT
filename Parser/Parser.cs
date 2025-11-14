using LexicalAnalysis;
using LexicalMachine;
using Parsing.Tree;

namespace Parsing;

/// <summary>
/// Синтаксический анализатор, реализующий рекурсивный спуск для грамматики языка.
/// </summary>
public class Parser : IParser
{
    private readonly ILexicalAnalizer lexicalAnalizer = AnalyzerCreator.Create(string.Empty);
    private Token curToken = new(string.Empty, TokenKind.Unknown, 0, 0);

    /// <summary>
    /// Устанавливает исходный текст для синтаксического анализа.
    /// </summary>
    public string Text
    {
        set
        {
            lexicalAnalizer.Text = value;
            ReadNextToken();
        }
    }

    /// <summary>
    /// Выполняет синтаксический анализ установленного текста.
    /// </summary>
    public SyntaxTree ParseText()
    {
        S(out BaseNode sNodes);
        return new SyntaxTree(sNodes);
    }

    /// <summary>
    /// Метод для нетерминала S.
    /// </summary>
    private void S(out BaseNode resultNode)
    {
        B(out BaseNode b1Node);
        B(out BaseNode b2Node);
        SPrime(out BaseNode sPrimeNode);

        resultNode = CreateInnerNode(nameof(S), b1Node, b2Node, sPrimeNode);
    }

    /// <summary>
    /// Метод для нетерминала S'.
    /// </summary>
    private void SPrime(out BaseNode resultNode)
    {
        if (curToken.Type == TokenKind.EndOfText)
        {
            resultNode = new EndNode();
            return;
        }

        A(out BaseNode aNode);
        SPrime(out BaseNode sPrimeNode);

        resultNode = CreateInnerNode(nameof(SPrime), aNode, sPrimeNode);
    }

    /// <summary>
    /// Метод для нетерминала A.
    /// </summary>
    private void A(out BaseNode resultNode)
    {
        InnerNode newNode = new(nameof(A));
        var lastToken = curToken;

        if (curToken.Type == TokenKind.Identifier)
        {
            ReadNextToken();
            A(out BaseNode a1Node);
            A(out BaseNode a2Node);

            newNode.Childrens.Add(new EndNode(lastToken));
            newNode.Childrens.Add(a1Node);
            newNode.Childrens.Add(a2Node);
        }
        else if (curToken.Type == TokenKind.Number)
        {
            ReadNextToken();
            newNode.Childrens.Add(new EndNode(lastToken));
        }
        else ThrowSyntaxError("Ожидалось продолжение текста.");

        resultNode = newNode;
    }

    /// <summary>
    /// Метод для нетерминала B.
    /// </summary>
    private void B(out BaseNode resultToken)
    {
        var newNode = new InnerNode(nameof(B));

        if (curToken.Type == TokenKind.Identifier)
        {
            newNode.Childrens.Add(new EndNode(curToken));
            ReadNextToken();
        }
        else ThrowSyntaxError("Ожидалось слово из букв");

        resultToken = newNode;
    }

    /// <summary>
    /// Создаёт внутренний узел с указанными именем и потомками.
    /// </summary>
    private static InnerNode CreateInnerNode(string name, params BaseNode[] childrens)
    {
        var newNode = new InnerNode(name);

        foreach (var children in childrens)
            newNode.Childrens.Add(children);

        return newNode;
    }

    /// <summary>
    /// Читает следующий токен из лексического анализатора.
    /// </summary>
    private void ReadNextToken() =>
        curToken = lexicalAnalizer.GetNextToken();

    /// <summary>
    /// Генерирует исключение синтаксической ошибки с указанием позиции в тексте.
    /// </summary>
    private void ThrowSyntaxError(string message) =>
        throw new SynAnException(
            message,
            curToken.LineIndex,
            curToken.SymStartIndex);
}
