using System.Globalization;
using System.Runtime.CompilerServices;

using Lumo.Ast;
using Lumo.Lexing;

namespace Lumo.Execution;

/// <summary>
/// Выполняет программу, обходя AST. Выражения вычисляются стековым методом: каждый узел
/// выражения кладёт своё значение на стек, а операция снимает со стека операнды и кладёт результат.
/// Каждое выражение, возвращающее значение, оставляет ровно одно значение; семантический анализатор
/// гарантирует этот контракт. Инструкция-выражение отбрасывает это значение, если оно появилось.
/// Процедура не оставляет значения. Visit(FunctionDeclaration) выполняет тело текущего вызова,
/// а Visit(ProgramNode) запускает main, а не обходит все объявления как обычный visitor.
/// Ввод и вывод выполняются через IEnvironment. Вычислитель рассчитан на дерево,
/// прошедшее семантическую проверку.
/// </summary>
public sealed class AstEvaluator : IAstVisitor
{
    private const int MaxCallDepth = 10_000;

    // Стек значений вычисляемого выражения.
    private readonly Stack<RuntimeValue> _stack = new();

    // Окружение, через которое программа вводит и выводит данные.
    private readonly IEnvironment _environment;

    private Dictionary<string, FunctionDeclaration> _functions = new(StringComparer.Ordinal);
    private CallFrame _frame = new();
    private int _callDepth;

    public AstEvaluator(IEnvironment environment)
    {
        _environment = environment;
    }

    /// <summary>Выполняет программу целиком в потоке с большим стеком: глубокая рекурсия программы не должна исчерпать стек.</summary>
    public void Execute(ProgramNode program)
    {
        LargeStackRunner.Run(() => program.Accept(this));
    }

    public void Visit(ProgramNode node)
    {
        _stack.Clear();
        _functions = node.Functions.ToDictionary(function => function.Name, StringComparer.Ordinal);
        FunctionDeclaration main = _functions[EntryPoint.Name];
        CallFunction(main, [], main.NamePosition);
    }

    public void Visit(ArrayTypeDeclaration node)
    {
    }

    public void Visit(FunctionDeclaration node)
    {
        ExecuteStatements(node.Body);
    }

    public void Visit(Parameter node)
    {
    }

    public void Visit(BlockStatement node)
    {
        _frame.EnterBlock();
        try
        {
            ExecuteStatements(node);
        }
        finally
        {
            _frame.LeaveBlock();
        }
    }

    public void Visit(ExpressionStatement node)
    {
        int depth = _stack.Count;
        node.Expression.Accept(this);

        // Семантический анализ гарантирует не более одного результата; выражение-процедура его не оставляет.
        if (_stack.Count > depth)
        {
            _ = _stack.Pop();
        }
    }

    public void Visit(VariableDeclarationStatement node)
    {
        node.Initializer.Accept(this);
        _frame.Declare(node.Name, _stack.Pop());
    }

    public void Visit(AssignmentStatement node)
    {
        node.Value.Accept(this);
        _frame.Assign(node.Name, _stack.Pop());
    }

    public void Visit(ReturnStatement node)
    {
        // Результат остаётся на стеке для выражения в вызывающей функции.
        node.Value?.Accept(this);
        _frame.HasReturned = true;
    }

    public void Visit(IfStatement node)
    {
        if (Evaluate(node.Condition).AsBool)
        {
            node.ThenBranch.Accept(this);
        }
        else
        {
            node.ElseBranch?.Accept(this);
        }
    }

    public void Visit(WhileStatement node)
    {
        while (Evaluate(node.Condition).AsBool)
        {
            node.Body.Accept(this);
            if (!ShouldRepeatLoop())
            {
                break;
            }
        }
    }

    public void Visit(ForStatement node)
    {
        // Переменная из инициализации живёт в собственной области цикла, а тело получает новую область на каждой итерации.
        _frame.EnterBlock();
        try
        {
            node.Initializer?.Accept(this);
            while (node.Condition is null || Evaluate(node.Condition).AsBool)
            {
                node.Body.Accept(this);
                if (!ShouldRepeatLoop())
                {
                    break;
                }

                // Шаг выполняется и после continue, поэтому он стоит после проверки.
                node.Step?.Accept(this);
            }
        }
        finally
        {
            _frame.LeaveBlock();
        }
    }

    public void Visit(BreakStatement node)
    {
        _frame.PendingJump = LoopJump.Break;
    }

    public void Visit(ContinueStatement node)
    {
        _frame.PendingJump = LoopJump.Continue;
    }

    public void Visit(VariableExpression node)
    {
        _stack.Push(_frame.Read(node.Name));
    }

    public void Visit(IntLiteralExpression node) => _stack.Push(new RuntimeValue(node.Value));

    public void Visit(FloatLiteralExpression node) => _stack.Push(new RuntimeValue(node.Value));

    public void Visit(BoolLiteralExpression node) => _stack.Push(new RuntimeValue(node.Value));

    public void Visit(StringLiteralExpression node) => _stack.Push(new RuntimeValue(node.Value));

    public void Visit(ArrayCreationExpression node)
    {
        long length = node.Length is null ? node.Elements.Count : Evaluate(node.Length).AsInt;
        RuntimeArray array = new(node.ResultType, length, node.Position);
        for (int i = 0; i < node.Elements.Count; ++i)
        {
            array[i] = Evaluate(node.Elements[i]);
        }

        _stack.Push(new RuntimeValue(array));
    }

    public void Visit(IndexExpression node)
    {
        (RuntimeArray array, int index) = LocateElement(node);
        _stack.Push(array[index]);
    }

    public void Visit(IndexAssignmentStatement node)
    {
        (RuntimeArray array, int index) = LocateElement(node.Target);
        array[index] = Evaluate(node.Value);
    }

    public void Visit(UnaryExpression node)
    {
        _stack.Push(RuntimeOperations.Unary(node, Evaluate(node.Operand)));
    }

    public void Visit(BinaryExpression node)
    {
        RuntimeValue left = Evaluate(node.Left);
        switch (node.Operator)
        {
            case BinaryOperator.And:
                _stack.Push(new RuntimeValue(left.AsBool && Evaluate(node.Right).AsBool));
                break;
            case BinaryOperator.Or:
                _stack.Push(new RuntimeValue(left.AsBool || Evaluate(node.Right).AsBool));
                break;
            default:
                _stack.Push(RuntimeOperations.Binary(node, left, Evaluate(node.Right)));
                break;
        }
    }

    public void Visit(CallExpression node)
    {
        // Вычисляем аргументы в кадре вызывающей функции, строго слева направо.
        RuntimeValue[] arguments = new RuntimeValue[node.Arguments.Count];
        for (int i = 0; i < arguments.Length; ++i)
        {
            arguments[i] = Evaluate(node.Arguments[i]);
        }

        if (BuiltinFunctions.IsBuiltin(node.Callee))
        {
            CallBuiltin(node.Callee, arguments, node.Position);
        }
        else if (_functions.TryGetValue(node.Callee, out FunctionDeclaration? function))
        {
            CallFunction(function, arguments, node.Position);
        }
        else
        {
            throw new InvalidOperationException($"Неизвестная функция '{node.Callee}'");
        }
    }

    private (RuntimeArray Array, int Index) LocateElement(IndexExpression target)
    {
        RuntimeArray array = Evaluate(target.Array).AsArray;
        int index = array.CheckIndex(Evaluate(target.Index).AsInt, target.Position);
        return (array, index);
    }

    private void CallBuiltin(string name, RuntimeValue[] arguments, SourcePosition position)
    {
        switch (name)
        {
            case BuiltinFunctions.ReadInt:
                _stack.Push(new RuntimeValue(ParseInt(ReadInputLine(position), position)));
                break;
            case BuiltinFunctions.ReadFloat:
                _stack.Push(new RuntimeValue(ParseFloat(ReadInputLine(position), position)));
                break;
            case BuiltinFunctions.ReadString:
                _stack.Push(new RuntimeValue(ReadInputLine(position)));
                break;
            case BuiltinFunctions.PrintString:
                _environment.Write(arguments[0].AsString);
                break;
            case BuiltinFunctions.ParseInt:
                _stack.Push(new RuntimeValue(ParseInt(arguments[0].AsString, position)));
                break;
            case BuiltinFunctions.ParseFloat:
                _stack.Push(new RuntimeValue(ParseFloat(arguments[0].AsString, position)));
                break;
            case BuiltinFunctions.ToStringFunction:
                string text = arguments[0].Type == DataType.Int
                    ? arguments[0].AsInt.ToString(CultureInfo.InvariantCulture)
                    : FloatFormatter.Format(arguments[0].AsFloat);
                _stack.Push(new RuntimeValue(text));
                break;
            case BuiltinFunctions.Length:
                int length = arguments[0].Type == DataType.String
                    ? StringOperations.Length(arguments[0].AsString)
                    : arguments[0].AsArray.Length;
                _stack.Push(new RuntimeValue(length));
                break;
            case BuiltinFunctions.Substring:
                _stack.Push(new RuntimeValue(StringOperations.Substring(arguments[0].AsString, arguments[1].AsInt, arguments[2].AsInt, position)));
                break;
            case BuiltinFunctions.Copy:
                _stack.Push(new RuntimeValue(arguments[0].AsArray.Copy(position)));
                break;
            case BuiltinFunctions.PrintInt:
                _environment.Write(string.Create(CultureInfo.InvariantCulture, $"{arguments[0].AsInt}\n"));
                break;
            case BuiltinFunctions.PrintFloat:
                _environment.Write($"{FloatFormatter.Format(arguments[0].AsFloat)}\n");
                break;
            case BuiltinFunctions.PrintBool:
                _environment.Write(arguments[0].AsBool ? "true\n" : "false\n");
                break;
            case BuiltinFunctions.ToFloat:
                _stack.Push(new RuntimeValue((double)arguments[0].AsInt));
                break;
            case BuiltinFunctions.ToInt:
                _stack.Push(RuntimeOperations.ToInt(arguments[0].AsFloat, position));
                break;
            case BuiltinFunctions.Abs:
                long value = arguments[0].AsInt;
                if (value == long.MinValue)
                {
                    throw Error("целочисленное переполнение", position);
                }

                _stack.Push(new RuntimeValue(Math.Abs(value)));
                break;
            case BuiltinFunctions.Min:
                _stack.Push(new RuntimeValue(arguments.Min(argument => argument.AsInt)));
                break;
            case BuiltinFunctions.Max:
                _stack.Push(new RuntimeValue(arguments.Max(argument => argument.AsInt)));
                break;
            default:
                throw new InvalidOperationException($"Вычислитель не поддерживает встроенную функцию '{name}'");
        }
    }

    private void ExecuteStatements(BlockStatement block)
    {
        EnsureStack(block.Position);
        foreach (Statement statement in block.Statements)
        {
            statement.Accept(this);
            if (_frame.HasReturned || _frame.PendingJump != LoopJump.None)
            {
                break;
            }
        }
    }

    private RuntimeValue Evaluate(Expression expression)
    {
        EnsureStack(expression.Position);
        expression.Accept(this);
        return _stack.Pop();
    }

    // Обрабатывает итог выполнения тела цикла и возвращает true, если цикл должен перейти к следующей итерации.
    private bool ShouldRepeatLoop()
    {
        if (_frame.HasReturned)
        {
            return false;
        }

        LoopJump jump = _frame.PendingJump;
        _frame.PendingJump = LoopJump.None;
        return jump != LoopJump.Break;
    }

    private void CallFunction(FunctionDeclaration function, RuntimeValue[] arguments, SourcePosition position)
    {
        if (_callDepth == MaxCallDepth)
        {
            throw CallDepthError(position);
        }

        CallFrame caller = _frame;
        _frame = new CallFrame();
        ++_callDepth;
        try
        {
            for (int i = 0; i < arguments.Length; ++i)
            {
                _frame.Declare(function.Parameters[i].Name, arguments[i]);
            }

            function.Accept(this);
        }
        finally
        {
            --_callDepth;
            _frame = caller;
        }
    }

    // Выполнение рекурсивно спускается по дереву. Если вызов вложен в очень глубокие выражения или блоки,
    // стек заканчивается раньше, чем счётчик вызовов достигает предела, поэтому он проверяется перед каждым спуском.
    private static void EnsureStack(SourcePosition position)
    {
        if (!RuntimeHelpers.TryEnsureSufficientExecutionStack())
        {
            throw CallDepthError(position);
        }
    }

    private static RuntimeErrorException CallDepthError(SourcePosition position)
    {
        return Error("превышена глубина вызовов функций", position);
    }

    // Создаёт ошибку выполнения с указанной позицией.
    private static RuntimeErrorException Error(string description, SourcePosition position)
    {
        return new RuntimeErrorException(description, position);
    }

    private string ReadInputLine(SourcePosition position)
    {
        return _environment.ReadLine() ?? throw Error("поток ввода исчерпан", position);
    }

    private static long ParseInt(string input, SourcePosition position)
    {
        string text = input.Trim(' ', '\t');
        string digits = text.StartsWith('+') || text.StartsWith('-') ? text[1..] : text;
        if (digits.Length == 0 || !digits.All(char.IsAsciiDigit))
        {
            throw Error("ожидается десятичная запись целого числа", position);
        }

        // Формат строки уже проверен, поэтому разбор не удаётся, только если число вне диапазона int.
        if (!long.TryParse(text, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out long value))
        {
            throw Error("ожидается целое число в диапазоне int", position);
        }

        return value;
    }

    private static double ParseFloat(string input, SourcePosition position)
    {
        string text = input.Trim(' ', '\t');
        const NumberStyles styles = NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint | NumberStyles.AllowExponent;
        if (text.Contains('\0') || !double.TryParse(text, styles, CultureInfo.InvariantCulture, out double value) || !double.IsFinite(value))
        {
            throw Error("ожидается конечное число типа float", position);
        }

        return value;
    }
}