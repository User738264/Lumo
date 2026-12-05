namespace Lumo.Ast;

/// <summary>Свойства бинарных операторов, общие для всех проходов по дереву.</summary>
public static class BinaryOperatorExtensions
{
    /// <summary>Возвращает true для операторов сравнения: их результат имеет тип bool, а не int.</summary>
    public static bool IsComparison(this BinaryOperator operation)
    {
        return operation is BinaryOperator.Equal
            or BinaryOperator.NotEqual
            or BinaryOperator.Less
            or BinaryOperator.LessEqual
            or BinaryOperator.Greater
            or BinaryOperator.GreaterEqual;
    }
}