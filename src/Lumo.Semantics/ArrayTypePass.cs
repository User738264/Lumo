using Lumo.Ast;

namespace Lumo.Semantics;

/// <summary>Связывает имена типов в сигнатурах, переменных и конструкторах массивов с объявлениями type.</summary>
public sealed class ArrayTypePass : AbstractPass
{
    private readonly Dictionary<string, DataType> _types = new(StringComparer.Ordinal);

    public ArrayTypePass(SemanticErrors errors)
        : base(errors)
    {
    }

    public override void Visit(ArrayTypeDeclaration node)
    {
        if (!_types.TryAdd(node.Name, node.ElementType.ArrayOf()))
        {
            Errors.Report($"повторное объявление типа '{node.Name}'", node.Position);
            _types[node.Name] = DataType.Unknown;
        }
    }

    public override void Visit(FunctionDeclaration node)
    {
        Resolve(node.ReturnTypeAnnotation);
        base.Visit(node);
    }

    public override void Visit(Parameter node)
    {
        Resolve(node.TypeAnnotation);
    }

    public override void Visit(VariableDeclarationStatement node)
    {
        Resolve(node.TypeAnnotation);
        base.Visit(node);
    }

    public override void Visit(ArrayCreationExpression node)
    {
        Resolve(node.ArrayType);
        base.Visit(node);
    }

    private void Resolve(TypeReference type)
    {
        if (type.Name is null)
        {
            return;
        }

        if (!_types.TryGetValue(type.Name, out DataType declared))
        {
            Errors.Report($"неизвестный тип '{type.Name}'", type.Position);
        }

        type.ResolvedType = declared;
    }
}