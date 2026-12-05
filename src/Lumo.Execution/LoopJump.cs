namespace Lumo.Execution;

/// <summary>Переход, который запросила инструкция внутри тела цикла и который ещё не обработан циклом.</summary>
internal enum LoopJump
{
    /// <summary>Перехода нет: выполнение идёт как обычно.</summary>
    None,

    /// <summary>Выполнен break: ближайший цикл должен завершиться.</summary>
    Break,

    /// <summary>Выполнен continue: ближайший цикл должен перейти к следующей итерации.</summary>
    Continue,
}