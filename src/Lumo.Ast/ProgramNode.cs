using Lumo.Lexing;

namespace Lumo.Ast;

/// <summary>Корень дерева: программа целиком (правило program).</summary>
public sealed class ProgramNode : AstNode
{
    public ProgramNode(IReadOnlyList<FunctionDeclaration> functions, IReadOnlyList<ArrayTypeDeclaration>? arrayTypes = null)
        : base(arrayTypes is { Count: > 0 } ? arrayTypes[0].Position : functions.FirstOrDefault()?.Position ?? new SourcePosition(1, 1))
    {
        Functions = functions;
        ArrayTypes = arrayTypes ?? [];
    }

    public IReadOnlyList<FunctionDeclaration> Functions { get; }

    public IReadOnlyList<ArrayTypeDeclaration> ArrayTypes { get; }

    public override void Accept(IAstVisitor visitor)
    {
        visitor.Visit(this);
    }
}