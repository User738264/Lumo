# Lumo

Lumo — учебный интерпретатор на C#. Программа начинает работу с функции `main`.
Язык поддерживает `int`, `float`, `bool`, `string` и одномерные массивы,
а также рекурсивные функции, ветвления и циклы. Синтаксис и правила типов описаны в [спецификации языка](docs/specification.md).

## Требования

.NET 10 SDK (C# 14): https://dotnet.microsoft.com/en-us/download/dotnet/10.0

## Структура проекта

| Каталог | Назначение |
|---------|------------|
| `src/Lumo.Lexing` | Модуль лексического анализа: лексер, токены, таблица ключевых слов |
| `src/Lumo.Ast` | Узлы абстрактного синтаксического дерева и интерфейс посетителя `IAstVisitor` |
| `src/Lumo.Parsing` | Парсер рекурсивного спуска: строит AST и сообщает о синтаксических ошибках |
| `src/Lumo.Semantics` | Семантический анализ: проходы над AST (`AbstractPass` и его наследники: имена типов, таблица функций, переменные, вызовы, типы выражений, циклы, возвраты), атрибуты узлов и фасад `SemanticAnalyzer` |
| `src/Lumo.Execution` | Вычислитель AST (`AstEvaluator`) и окружение ввода/вывода (`IEnvironment`) |
| `src/Lumo.Cli` | Консольный интерпретатор `lumo`: конвейер лексер → парсер → AST → семантический анализатор → вычислитель |
| `tests/Lumo.Cli.AcceptanceTests` | Приёмочные тесты интерпретатора: запуск программ через CLI с подменёнными потоками |
| `tests/Lumo.Lexing.UnitTests` | Модульные тесты лексического анализатора |
| `tests/Lumo.Parsing.UnitTests` | Модульные тесты парсера: форма AST, приоритет и ассоциативность операторов, позиции узлов |
| `tests/Lumo.Execution.UnitTests` | Модульные тесты вычислителя AST: арифметика, порядок вычисления, ввод, ошибки выполнения |
| `tests/Lumo.Semantics.UnitTests` | Модульные тесты семантики: правила Т1–Т2, Ф1–Ф8, П1–П2, В1–В4, Ц1, обход по умолчанию, атрибуты узлов |
| `docs` | Спецификация языка и пример лексики `lexical-sample.lumo` |
| `examples` | Примеры программ на Lumo |

## Сборка и запуск

```bash
# Сборка
dotnet build

# Запуск тестов
dotnet test

# Запуск программы (введите 5 и нажмите Enter)
dotnet run --project src/Lumo.Cli -- examples/expressions.lumo
```

Пример выводит `11`, `1`, `-3`, `-1` — по одному числу в строке.
Перенаправленные ввод и вывод (файл или канал) интерпретатор считает текстом в UTF-8.
Интерпретатор разбирает весь файл и проверяет семантику до первого ввода или вывода.
При ошибке он печатает сообщение в stderr и завершается с кодом 1.
Если ошибка возникла во время выполнения, предыдущий вывод сохраняется.
[`docs/lexical-sample.lumo`](docs/lexical-sample.lumo) содержит пример объявления структуры для тестов лексера.

## Пример третьей итерации

Выполните команду и введите четыре координаты по одной на строку: `5`, `-2`, `1`, `3`.
Программа вызывает пользовательскую функцию и выводит площадь прямоугольника: `20`.

```bash
dotnet run --project src/Lumo.Cli -- tests/Lumo.Cli.AcceptanceTests/Programs/rectangle_area.lumo
```

Программа `scopes_and_functions.lumo` в том же каталоге показывает затенение имён, присваивание внешней
переменной из вложенного блока, `return` из вложенного блока и общее имя у переменной и функции.
Она не читает ввод и выводит: `20`, `10`, `23`, `1`, `30`, `2`, `23` — по одному числу в строке.

## Примеры четвёртой итерации

Программа `factorial.lumo` читает число и считает факториал рекурсивной функцией, `is_prime.lumo` проверяет простоту
чисел циклом `while`, а `break_and_continue.lumo` показывает `for`, `break` и `continue`.

```bash
# Введите 10 и нажмите Enter: программа выведет 3628800
dotnet run --project src/Lumo.Cli -- tests/Lumo.Cli.AcceptanceTests/Programs/factorial.lumo
```

Остальные программы (числа Фибоначчи, НОД, сумма цифр, таблица умножения, степень, квадратный корень методом Ньютона)
лежат в том же каталоге вместе с файлами `.stdin` и `.stdout`.

| Программа | Что проверяет | Ввод по строкам | Вывод |
|---|---|---|---|
| [leap_year.lumo](tests/Lumo.Cli.AcceptanceTests/Programs/leap_year.lumo) | Функция возвращает `bool`. Правила делимости на 4, 100 и 400 объединены операторами `&&` и `\|\|` | `2000` | `true` |
| [mean.lumo](tests/Lumo.Cli.AcceptanceTests/Programs/mean.lumo) | Цикл читает `float`, делит сумму на `to_float(count)` и печатает среднее | `3`, `1.5`, `2.25`, `3.75` | `2.5` |

```bash
dotnet run --project src/Lumo.Cli -- tests/Lumo.Cli.AcceptanceTests/Programs/mean.lumo
```

## Примеры пятой итерации

Программа `word_parts.lumo` читает слово и количество символов, которые нужно взять с начала. Если ввести `ёж🦔ик`
и `3` на отдельных строках, она выведет `ёж🦔 (5)`. В `score_copy.lumo` функция
прибавляет бонус к каждому баллу в копии массива. При бонусе `5` программа печатает
исходный и изменённый баллы на отдельных строках, `12` и `17`.

```bash
dotnet run --project src/Lumo.Cli -- tests/Lumo.Cli.AcceptanceTests/Programs/word_parts.lumo
dotnet run --project src/Lumo.Cli -- tests/Lumo.Cli.AcceptanceTests/Programs/score_copy.lumo
dotnet run --project src/Lumo.Cli -- tests/Lumo.Cli.AcceptanceTests/Programs/sieve_of_eratosthenes.lumo
```

Программа `sieve_of_eratosthenes.lumo` читает число `N` и решетом Эратосфена находит все простые числа от 2 до `N`,
просеивая только до квадратного корня из `N`. Числа выводятся по одному в строке.

## Анализ покрытия кода тестами

```bash
# Однократное восстановление локальных инструментов из dotnet-tools.json
dotnet tool restore

bash scripts/run-tests-with-coverage
```

HTML-отчёт появится в `tests/coverage-report/index.html`.