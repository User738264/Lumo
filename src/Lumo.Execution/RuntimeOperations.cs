using Lumo.Ast;
using Lumo.Lexing;

namespace Lumo.Execution;

/// <summary>Операции над типизированными значениями после статической проверки операндов.</summary>
internal static class RuntimeOperations
{
    public static RuntimeValue Unary(UnaryExpression node, RuntimeValue operand)
    {
        try
        {
            return node.Operator switch
            {
                UnaryOperator.Not => new RuntimeValue(!operand.AsBool),
                UnaryOperator.Negate when StaticTypeOf(node.Operand) == DataType.Float => new RuntimeValue(-operand.AsFloat),
                UnaryOperator.Negate => new RuntimeValue(checked(-operand.AsInt)),
                _ => throw new InvalidOperationException("Неизвестный унарный оператор"),
            };
        }
        catch (OverflowException)
        {
            throw new RuntimeErrorException("целочисленное переполнение", node.Position);
        }
    }

    public static RuntimeValue Binary(BinaryExpression node, RuntimeValue left, RuntimeValue right)
    {
        if (node.Operator.IsComparison())
        {
            int order = StaticTypeOf(node.Left) switch
            {
                DataType.Int => left.AsInt.CompareTo(right.AsInt),
                DataType.Float => left.AsFloat.CompareTo(right.AsFloat),
                DataType.Bool => left.AsBool.CompareTo(right.AsBool),
                DataType.String => string.CompareOrdinal(left.AsString, right.AsString),
                _ => throw new InvalidOperationException("Неизвестный тип операндов сравнения"),
            };
            bool result = node.Operator switch
            {
                BinaryOperator.Equal => order == 0,
                BinaryOperator.NotEqual => order != 0,
                BinaryOperator.Less => order < 0,
                BinaryOperator.LessEqual => order <= 0,
                BinaryOperator.Greater => order > 0,
                BinaryOperator.GreaterEqual => order >= 0,
                _ => throw new InvalidOperationException("Неизвестный оператор сравнения"),
            };
            return new RuntimeValue(result);
        }

        return StaticTypeOf(node.Left) switch
        {
            DataType.Float => FloatArithmetic(node, left.AsFloat, right.AsFloat),
            DataType.String when node.Operator == BinaryOperator.Add => Concatenate(left.AsString, right.AsString, node.Position),
            DataType.Int => IntArithmetic(node, left.AsInt, right.AsInt),
            _ => throw new InvalidOperationException("Неизвестная операция над значениями"),
        };
    }

    public static RuntimeValue ToInt(double number, SourcePosition position)
    {
        try
        {
            return new RuntimeValue(checked((long)number));
        }
        catch (OverflowException)
        {
            throw new RuntimeErrorException("результат преобразования вне диапазона int", position);
        }
    }

    // Тип операнда берётся из атрибута ResultType, который записал семантический анализ.
    private static DataType StaticTypeOf(Expression expression)
    {
        return expression.ResultType != DataType.Unknown
            ? expression.ResultType
            : throw new InvalidOperationException("Семантический анализ не вычислил тип выражения");
    }

    private static RuntimeValue Concatenate(string left, string right, SourcePosition position)
    {
        try
        {
            return new RuntimeValue(left + right);
        }
        catch (OutOfMemoryException)
        {
            throw new RuntimeErrorException("недостаточно памяти для строки", position);
        }
    }

    private static RuntimeValue IntArithmetic(BinaryExpression node, long left, long right)
    {
        if (node.Operator is (BinaryOperator.Divide or BinaryOperator.Remainder) && right == 0)
        {
            throw new RuntimeErrorException("деление на ноль", node.Position);
        }

        try
        {
            long result = node.Operator switch
            {
                BinaryOperator.Add => checked(left + right),
                BinaryOperator.Subtract => checked(left - right),
                BinaryOperator.Multiply => checked(left * right),
                BinaryOperator.Divide => checked(left / right),

                // Остаток при делителе -1 равен нулю, в том числе для long.MinValue.
                BinaryOperator.Remainder => right == -1 ? 0 : left % right,
                _ => throw new InvalidOperationException("Неизвестный целочисленный оператор"),
            };
            return new RuntimeValue(result);
        }
        catch (OverflowException)
        {
            throw new RuntimeErrorException("целочисленное переполнение", node.Position);
        }
    }

    private static RuntimeValue FloatArithmetic(BinaryExpression node, double left, double right)
    {
        if (node.Operator == BinaryOperator.Divide && right == 0.0)
        {
            throw new RuntimeErrorException("деление на ноль", node.Position);
        }

        double result = node.Operator switch
        {
            BinaryOperator.Add => left + right,
            BinaryOperator.Subtract => left - right,
            BinaryOperator.Multiply => left * right,
            BinaryOperator.Divide => left / right,
            _ => throw new InvalidOperationException("Неизвестный вещественный оператор"),
        };
        if (!double.IsFinite(result))
        {
            throw new RuntimeErrorException("переполнение типа float", node.Position);
        }

        return new RuntimeValue(result);
    }
}