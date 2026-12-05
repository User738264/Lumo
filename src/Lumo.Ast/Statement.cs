using Lumo.Lexing;

namespace Lumo.Ast;

/// <summary>Базовый класс узлов-инструкций.</summary>
public abstract class Statement : AstNode
{
    protected Statement(SourcePosition position)
        : base(position)
    {
    }

    /// <summary>
    /// Выполнение инструкции на любом пути заканчивается возвратом из функции.
    /// Вычисляется семантическим анализом, до него равно false.
    /// </summary>
    public bool AlwaysReturns { get; set; }
}