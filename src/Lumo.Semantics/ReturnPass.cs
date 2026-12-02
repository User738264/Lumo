using Lumo.Ast;

namespace Lumo.Semantics;

/// <summary>
/// Проход по возвратам: проверяет правила Ф7 и Ф8 — форму каждой инструкции return
/// и наличие return в теле функции с результатом.
/// </summary>
public sealed class ReturnPass : AbstractPass
{
    private FunctionDeclaration? _function;
    private bool _hasReturn;

    public override void Visit(FunctionDeclaration node)
    {
        _function = node;
        _hasReturn = false;
        base.Visit(node);

        // В языке нет ветвлений, поэтому return в любом месте тела (в том числе во вложенном блоке) выполняется всегда.
        if (node.ReturnsValue && !_hasReturn)
        {
            throw new SemanticException($"в функции '{node.Name}' нет возврата значения", node.NamePosition);
        }
    }

    public override void Visit(ReturnStatement node)
    {
        FunctionDeclaration function = _function!;
        if (node.Value is null && function.ReturnsValue)
        {
            throw new SemanticException("ожидается возвращаемое значение", node.Position);
        }

        if (node.Value is not null && !function.ReturnsValue)
        {
            throw new SemanticException($"функция {function.Name} не возвращает значение", node.Position);
        }

        _hasReturn = true;
    }
}