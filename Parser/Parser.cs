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
        S(out SNode sNodes);
        return new SyntaxTree(sNodes);
    }

    /// <summary>
    /// Метод для нетерминала S.
    /// </summary>
    private void S(out SNode resultNode)
    {
        B(out BNode b1Node);
        B(out BNode b2Node);
        SPrime(out SPrimeNode sPrimeNode);

        resultNode = new SNode();
        resultNode.Childrens.Add(b1Node);
        resultNode.Childrens.Add(b2Node);
        resultNode.Childrens.Add(sPrimeNode);
    }

    /// <summary>
    /// Метод для нетерминала S'.
    /// </summary>
    private void SPrime(out SPrimeNode resultNode)
    {
        resultNode = new SPrime2Node();

        if (curToken.Type == TokenKind.EndOfText)
        {
            resultNode.Childrens.Add(new EmptyNode());
            return;
        }

        A(out ANode aNode);
        SPrime(out SPrimeNode sPrimeNode);

        resultNode = new SPrime1Node();
        resultNode.Childrens.Add(aNode);
        resultNode.Childrens.Add(sPrimeNode);
    }

    /// <summary>
    /// Метод для нетерминала A.
    /// </summary>
    private void A(out ANode resultNode)
    {
        var lastToken = curToken;
        resultNode = new A1Node();

        if (curToken.Type == TokenKind.Identifier)
        {
            ReadNextToken();
            A(out ANode a1Node);
            A(out ANode a2Node);

            resultNode.Childrens.Add(new IdentifierNode(lastToken));
            resultNode.Childrens.Add(a1Node);
            resultNode.Childrens.Add(a2Node);
        }
        else if (curToken.Type == TokenKind.Number)
        {
            ReadNextToken();

            resultNode = new A2Node();
            resultNode.Childrens.Add(new NumberNode(lastToken));
        }
        else ThrowSyntaxError("Ожидалось продолжение текста.");
    }

    /// <summary>
    /// Метод для нетерминала B.
    /// </summary>
    private void B(out BNode resultToken)
    {
        resultToken = new BNode();

        if (curToken.Type == TokenKind.Identifier)
        {
            resultToken.Childrens.Add(new IdentifierNode(curToken));
            ReadNextToken();
        }
        else ThrowSyntaxError("Ожидалось слово из букв");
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
