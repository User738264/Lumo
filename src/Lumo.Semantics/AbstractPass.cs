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
    /// <summary>Выполняет проход по всему дереву программы.</summary>
    public void Run(ProgramNode program)
    {
        program.Accept(this);
    }

    public virtual void Visit(ProgramNode node)
    {
        foreach (FunctionDeclaration function in node.Functions)
        {
            function.Accept(this);
        }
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

    public virtual void Visit(VariableExpression node)
    {
    }

    public virtual void Visit(IntLiteralExpression node)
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