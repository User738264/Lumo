using System.Runtime.ExceptionServices;

namespace Lumo.Execution;

/// <summary>
/// Выполняет действие в отдельном потоке с большим стеком. Разбор, проверка и выполнение программы Lumo
/// рекурсивно обходят дерево, а стека основного потока (1 МБ в Windows, 8 МБ в Linux) на глубокие деревья не хватает.
/// </summary>
public static class LargeStackRunner
{
    // Размер стека потока. Вызов функции Lumo — это рекурсия вычислителя, и на один вызов уходит
    // от нескольких до десятков килобайт, поэтому для предельной глубины вызовов нужен большой запас.
    private const int StackSize = 256 * 1024 * 1024;

    /// <summary>
    /// Выполняет действие в потоке с большим стеком и возвращает его результат.
    /// Исключение, которое бросило действие, передаётся вызывающему коду без изменений.
    /// </summary>
    public static T Run<T>(Func<T> action)
    {
        T? result = default;
        ExceptionDispatchInfo? failure = null;
        Thread thread = new(
            () =>
            {
                try
                {
                    result = action();
                }
                catch (Exception exception)
                {
                    // Исключение нельзя пропустить из потока, поэтому оно запоминается и бросается заново в вызывающем потоке.
                    failure = ExceptionDispatchInfo.Capture(exception);
                }
            },
            StackSize);

        thread.Start();
        thread.Join();
        failure?.Throw();
        return result!;
    }

    /// <summary>Выполняет действие без результата в потоке с большим стеком.</summary>
    public static void Run(Action action)
    {
        _ = Run(() =>
        {
            action();
            return 0;
        });
    }
}