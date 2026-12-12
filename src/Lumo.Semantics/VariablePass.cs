using Lumo.Ast;
using Lumo.Lexing;

namespace Lumo.Semantics;

/// <summary>
/// Проход по переменным: ведёт стек областей видимости, проверяет правила П1 и П2
/// и записывает в узлы чтения и присваивания атрибут Target — объявление, к которому привязано имя.
/// </summary>
public sealed class VariablePass : AbstractPass
{
    private readonly Stack<Dictionary<string, IVariableDeclaration>> _scopes = new();

    public VariablePass(SemanticErrors errors)
        : base(errors)
    {
    }

    public override void Visit(FunctionDeclaration node)
    {
        // Параметры и верхний уровень тела функции образуют одну область, поэтому тело обходится без собственной области.
        _scopes.Push(new Dictionary<string, IVariableDeclaration>(StringComparer.Ordinal));
        foreach (Parameter parameter in node.Parameters)
        {
            parameter.Accept(this);
        }

        foreach (Statement statement in node.Body.Statements)
        {
            statement.Accept(this);
        }

        _ = _scopes.Pop();
    }

    public override void Visit(Parameter node)
    {
        Declare(node, node.Position);
    }

    public override void Visit(BlockStatement node)
    {
        _scopes.Push(new Dictionary<string, IVariableDeclaration>(StringComparer.Ordinal));
        base.Visit(node);
        _ = _scopes.Pop();
    }

    public override void Visit(ForStatement node)
    {
        // Переменная из инициализации принадлежит области самого цикла, а тело — вложенный блок со своей областью.
        _scopes.Push(new Dictionary<string, IVariableDeclaration>(StringComparer.Ordinal));
        base.Visit(node);
        _ = _scopes.Pop();
    }

    public override void Visit(VariableDeclarationStatement node)
    {
        // Инициализатор разбирается до объявления, поэтому не видит объявляемое имя.
        base.Visit(node);
        Declare(node, node.Position);
    }

    public override void Visit(AssignmentStatement node)
    {
        node.Target = Resolve(node.Name, node.Position);
        base.Visit(node);
    }

    public override void Visit(VariableExpression node)
    {
        node.Target = Resolve(node.Name, node.Position);
    }

    private void Declare(IVariableDeclaration declaration, SourcePosition position)
    {
        if (!_scopes.Peek().TryAdd(declaration.Name, declaration))
        {
            Errors.Report($"повторное объявление '{declaration.Name}' в этой области", position);
        }
    }

    // Ищет ближайшее видимое объявление: стек перебирается от внутренней области к внешней.
    // Для неизвестного имени записывает нарушение и возвращает null, поэтому следующие проходы должны терпеть пустой Target.
    private IVariableDeclaration? Resolve(string name, SourcePosition position)
    {
        foreach (Dictionary<string, IVariableDeclaration> scope in _scopes)
        {
            if (scope.TryGetValue(name, out IVariableDeclaration? declaration))
            {
                return declaration;
            }
        }

        Errors.Report($"неизвестная переменная '{name}'", position);
        return null;
    }
}