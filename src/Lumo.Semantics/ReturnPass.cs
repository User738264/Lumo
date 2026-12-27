using Lumo.Ast;

namespace Lumo.Semantics;

/// <summary>
/// Проход по возвратам: проверяет правила Ф7 и Ф8 — форму каждой инструкции return
/// и наличие возврата на каждом пути выполнения функции с результатом.
/// Записывает в инструкции атрибут AlwaysReturns. Циклы возвратом не завершаются:
/// тело цикла может не выполниться ни разу, а из цикла можно выйти через break.
/// </summary>
public sealed class ReturnPass : AbstractPass
{
    private FunctionDeclaration? _function;

    public ReturnPass(SemanticErrors errors)
        : base(errors)
    {
    }

    public override void Visit(FunctionDeclaration node)
    {
        _function = node;
        base.Visit(node);

        if (node.ReturnsValue && node.ReturnType != DataType.Unknown && !node.Body.AlwaysReturns)
        {
            Errors.Report($"в функции '{node.Name}' не на всех путях есть возврат значения", node.NamePosition);
        }
    }

    // Блок завершается возвратом, если им завершается хотя бы одна его инструкция.
    public override void Visit(BlockStatement node)
    {
        base.Visit(node);
        node.AlwaysReturns = node.Statements.Any(statement => statement.AlwaysReturns);
    }

    // Ветвление завершается возвратом, если есть ветка else и обе ветки завершаются возвратом.
    public override void Visit(IfStatement node)
    {
        base.Visit(node);
        node.AlwaysReturns = node.ElseBranch is not null && node.ThenBranch.AlwaysReturns && node.ElseBranch.AlwaysReturns;
    }

    public override void Visit(ReturnStatement node)
    {
        FunctionDeclaration function = _function!;
        if (node.Value is null && function.ReturnsValue)
        {
            Errors.Report("ожидается возвращаемое значение", node.Position);
        }

        if (node.Value is not null && !function.ReturnsValue)
        {
            Errors.Report($"функция {function.Name} не возвращает значение", node.Position);
        }

        node.AlwaysReturns = true;
    }
}