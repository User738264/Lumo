using Lumo.Ast;
using Lumo.Lexing;

namespace Lumo.Execution.UnitTests.Helpers;

/// <summary>
///  Короткие конструкторы узлов AST, чтобы собирать деревья для тестов вычислителя вручную,
///  без участия лексера и парсера. Позиция по умолчанию — строка 1, столбец 1.
/// </summary>
public static class AstFactory
{
    // Позиция узла, если тест не задал её явно.
    private static readonly SourcePosition DefaultPosition = new(1, 1);

    public static IntLiteralExpression Literal(long value)
    {
        return new IntLiteralExpression(value, DefaultPosition) { ResultType = DataType.Int };
    }

    public static BoolLiteralExpression Bool(bool value)
    {
        return new BoolLiteralExpression(value, DefaultPosition) { ResultType = DataType.Bool };
    }

    public static VariableExpression Variable(string name, DataType type = DataType.Int)
    {
        return new VariableExpression(name, DefaultPosition) { ResultType = type };
    }

    public static Parameter Parameter(string name)
    {
        return new Parameter(name, DefaultPosition, DataType.Int);
    }

    public static UnaryExpression Negate(Expression operand, SourcePosition? position = null)
    {
        return new UnaryExpression(UnaryOperator.Negate, operand, position ?? DefaultPosition) { ResultType = operand.ResultType };
    }

    public static VariableDeclarationStatement Declare(string name, Expression initializer)
    {
        return new VariableDeclarationStatement(name, initializer, DefaultPosition, DataType.Int);
    }

    public static AssignmentStatement Assign(string name, Expression value)
    {
        return new AssignmentStatement(name, value, DefaultPosition);
    }

    public static ReturnStatement Return(Expression? value = null)
    {
        return new ReturnStatement(value, DefaultPosition);
    }

    public static IfStatement If(Expression condition, BlockStatement thenBranch, Statement? elseBranch = null)
    {
        return new IfStatement(condition, thenBranch, elseBranch, DefaultPosition);
    }

    public static WhileStatement While(Expression condition, BlockStatement body)
    {
        return new WhileStatement(condition, body, DefaultPosition);
    }

    public static ForStatement For(Statement? initializer, Expression? condition, Statement? step, BlockStatement body)
    {
        return new ForStatement(initializer, condition, step, body, DefaultPosition);
    }

    public static BreakStatement Break()
    {
        return new BreakStatement(DefaultPosition);
    }

    public static ContinueStatement Continue()
    {
        return new ContinueStatement(DefaultPosition);
    }

    public static BlockStatement Block(params Statement[] statements)
    {
        return new BlockStatement(statements, DefaultPosition);
    }

    public static FunctionDeclaration Function(
        string name,
        bool returnsValue,
        IReadOnlyList<Parameter> parameters,
        params Statement[] statements)
    {
        DataType returnType = returnsValue ? DataType.Int : DataType.Void;
        return new FunctionDeclaration(name, DefaultPosition, parameters, returnType, Block(statements), DefaultPosition);
    }

    public static ProgramNode Program(params FunctionDeclaration[] functions)
    {
        return new ProgramNode(functions);
    }

    public static BinaryExpression Binary(
        BinaryOperator operation,
        Expression left,
        Expression right,
        SourcePosition? position = null)
    {
        DataType resultType = operation.IsComparison() || operation is BinaryOperator.And or BinaryOperator.Or
            ? DataType.Bool
            : left.ResultType;
        return new BinaryExpression(operation, left, right, position ?? DefaultPosition) { ResultType = resultType };
    }

    public static CallExpression ReadInt(SourcePosition? position = null)
    {
        return new CallExpression(BuiltinFunctions.ReadInt, [], position ?? DefaultPosition) { ResultType = DataType.Int };
    }

    public static CallExpression PrintInt(Expression argument)
    {
        return new CallExpression(BuiltinFunctions.PrintInt, [argument], DefaultPosition);
    }

    public static CallExpression Call(string callee, params Expression[] arguments)
    {
        return new CallExpression(callee, arguments, DefaultPosition) { ResultType = DataType.Int };
    }

    public static ExpressionStatement Exec(Expression expression)
    {
        return new ExpressionStatement(expression, DefaultPosition);
    }

    // Собирает программу из функции main с указанными инструкциями.
    public static ProgramNode ProgramOf(params Statement[] statements)
    {
        return Program(Function(EntryPoint.Name, false, [], statements));
    }
}