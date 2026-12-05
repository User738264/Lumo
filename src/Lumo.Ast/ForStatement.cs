using Lumo.Lexing;

namespace Lumo.Ast;

/// <summary>
/// Цикл со счётчиком (правило for_statement). Инициализация, условие и шаг необязательны.
/// Переменная, объявленная в инициализации, видна только внутри цикла. Позиция узла — позиция слова for.
/// </summary>
public sealed class ForStatement : Statement
{
    public ForStatement(
        Statement? initializer,
        Expression? condition,
        Statement? step,
        BlockStatement body,
        SourcePosition position)
        : base(position)
    {
        Initializer = initializer;
        Condition = condition;
        Step = step;
        Body = body;
    }

    /// <summary>Инструкция, которая выполняется один раз перед циклом: объявление, присваивание или выражение. Может быть null.</summary>
    public Statement? Initializer { get; }

    /// <summary>Условие, проверяемое перед каждой итерацией. Если оно отсутствует, цикл продолжается, пока его не прервут.</summary>
    public Expression? Condition { get; }

    /// <summary>Инструкция, которая выполняется после каждой итерации, в том числе после continue: присваивание или выражение. Может быть null.</summary>
    public Statement? Step { get; }

    /// <summary>Тело цикла.</summary>
    public BlockStatement Body { get; }

    public override void Accept(IAstVisitor visitor)
    {
        visitor.Visit(this);
    }
}