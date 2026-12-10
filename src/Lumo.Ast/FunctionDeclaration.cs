using Lumo.Lexing;

namespace Lumo.Ast;

/// <summary>Объявление функции. Позиция узла — позиция слова func.</summary>
public sealed class FunctionDeclaration : Declaration, IFunctionSignature
{
    public FunctionDeclaration(
        string name,
        SourcePosition namePosition,
        IReadOnlyList<Parameter> parameters,
        bool returnsValue,
        BlockStatement body,
        SourcePosition position)
        : this(name, namePosition, parameters, returnsValue ? DataType.Int : DataType.Void, body, position)
    {
    }

    public FunctionDeclaration(
        string name,
        SourcePosition namePosition,
        IReadOnlyList<Parameter> parameters,
        DataType returnType,
        BlockStatement body,
        SourcePosition position)
        : base(position)
    {
        Name = name;
        NamePosition = namePosition;
        Parameters = parameters;
        ReturnType = returnType;
        Body = body;
    }

    /// <summary>Имя функции.</summary>
    public string Name { get; }

    public SourcePosition NamePosition { get; }

    public IReadOnlyList<Parameter> Parameters { get; }

    public DataType ReturnType { get; }

    public bool ReturnsValue => ReturnType != DataType.Void;

    /// <summary>Тело функции.</summary>
    public BlockStatement Body { get; }

    public DataType GetParameterType(int index) => Parameters[index].DeclaredType;

    public override void Accept(IAstVisitor visitor)
    {
        visitor.Visit(this);
    }
}