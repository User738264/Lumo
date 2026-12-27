using Lumo.Lexing;

namespace Lumo.Ast;

/// <summary>Объявление функции. Позиция узла — позиция слова func.</summary>
public sealed class FunctionDeclaration : Declaration, IFunctionSignature
{
    public FunctionDeclaration(
        string name,
        SourcePosition namePosition,
        IReadOnlyList<Parameter> parameters,
        TypeReference returnType,
        BlockStatement body,
        SourcePosition position)
        : base(position)
    {
        Name = name;
        NamePosition = namePosition;
        Parameters = parameters;
        ReturnTypeAnnotation = returnType;
        Body = body;
    }

    /// <summary>Имя функции.</summary>
    public string Name { get; }

    public SourcePosition NamePosition { get; }

    public IReadOnlyList<Parameter> Parameters { get; }

    public TypeReference ReturnTypeAnnotation { get; }

    public DataType ReturnType => ReturnTypeAnnotation.ResolvedType;

    public bool ReturnsValue => ReturnType != DataType.Void;

    /// <summary>Тело функции.</summary>
    public BlockStatement Body { get; }

    public DataType GetParameterType(int index) => Parameters[index].DeclaredType;

    public override void Accept(IAstVisitor visitor)
    {
        visitor.Visit(this);
    }
}