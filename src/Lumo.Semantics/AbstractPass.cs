using Lumo.Ast;

namespace Lumo.Semantics;

/// <summary>
/// Базовый класс прохода семантического анализа. Содержит обход дерева по умолчанию:
/// каждый узел сначала передаёт посетителя своим потомкам в порядке записи в программе.
/// Конкретные проходы переопределяют только методы Visit тех узлов, которые им важны,
/// и вызывают базовую реализацию, если нужно продолжить обход вглубь.
/// </summary>
public abstract class AbstractPass : IAstVisitor
{
    protected AbstractPass(SemanticErrors errors)
    {
        Errors = errors;
    }

    /// <summary>Накопитель, в который проход записывает найденные нарушения правил.</summary>
    protected SemanticErrors Errors { get; }

    /// <summary>Выполняет проход по всему дереву программы.</summary>
    public void Run(ProgramNode program)
    {
        program.Accept(this);
    }

    public virtual void Visit(ProgramNode node)
    {
        foreach (ArrayTypeDeclaration type in node.ArrayTypes)
        {
            type.Accept(this);
        }

        foreach (FunctionDeclaration function in node.Functions)
        {
            function.Accept(this);
        }
    }

    public virtual void Visit(ArrayTypeDeclaration node)
    {
    }

    public virtual void Visit(StringLiteralExpression node)
    {
    }

    public virtual void Visit(ArrayCreationExpression node)
    {
        node.Length?.Accept(this);
        foreach (Expression element in node.Elements)
        {
            element.Accept(this);
        }
    }

    public virtual void Visit(IndexExpression node)
    {
        node.Array.Accept(this);
        node.Index.Accept(this);
    }

    public virtual void Visit(IndexAssignmentStatement node)
    {
        node.Target.Accept(this);
        node.Value.Accept(this);
    }

    public virtual void Visit(FunctionDeclaration node)
    {
        foreach (Parameter parameter in node.Parameters)
        {
            parameter.Accept(this);
        }

        node.Body.Accept(this);
    }

    public virtual void Visit(Parameter node)
    {
    }

    public virtual void Visit(BlockStatement node)
    {
        foreach (Statement statement in node.Statements)
        {
            statement.Accept(this);
        }
    }

    public virtual void Visit(ExpressionStatement node)
    {
        node.Expression.Accept(this);
    }

    public virtual void Visit(VariableDeclarationStatement node)
    {
        node.Initializer.Accept(this);
    }

    public virtual void Visit(AssignmentStatement node)
    {
        node.Value.Accept(this);
    }

    public virtual void Visit(ReturnStatement node)
    {
        node.Value?.Accept(this);
    }

    public virtual void Visit(IfStatement node)
    {
        node.Condition.Accept(this);
        node.ThenBranch.Accept(this);
        node.ElseBranch?.Accept(this);
    }

    public virtual void Visit(WhileStatement node)
    {
        node.Condition.Accept(this);
        node.Body.Accept(this);
    }

    // Части заголовка обходятся в порядке записи: инициализация, условие, шаг, затем тело.
    public virtual void Visit(ForStatement node)
    {
        node.Initializer?.Accept(this);
        node.Condition?.Accept(this);
        node.Step?.Accept(this);
        node.Body.Accept(this);
    }

    public virtual void Visit(BreakStatement node)
    {
    }

    public virtual void Visit(ContinueStatement node)
    {
    }

    public virtual void Visit(VariableExpression node)
    {
    }

    public virtual void Visit(IntLiteralExpression node)
    {
    }

    public virtual void Visit(FloatLiteralExpression node)
    {
    }

    public virtual void Visit(BoolLiteralExpression node)
    {
    }

    public virtual void Visit(UnaryExpression node)
    {
        node.Operand.Accept(this);
    }

    public virtual void Visit(BinaryExpression node)
    {
        node.Left.Accept(this);
        node.Right.Accept(this);
    }

    public virtual void Visit(CallExpression node)
    {
        foreach (Expression argument in node.Arguments)
        {
            argument.Accept(this);
        }
    }
}