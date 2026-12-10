using Lumo.Ast;
using Lumo.Lexing;

namespace Lumo.Parsing;

/// <summary>
/// Строит AST рекурсивным спуском.
/// </summary>
public sealed class Parser
{
    // Лексер, из которого парсер по одному получает токены.
    private readonly Lexer _lexer;

    // Текущий токен — первый ещё не разобранный.
    private Token _current;

    public Parser(string source)
    {
        _lexer = new Lexer(source);
        _current = _lexer.NextToken();
    }

    public ProgramNode ParseProgram()
    {
        List<FunctionDeclaration> functions = [ParseFunctionDeclaration()];
        while (_current.Type == TokenType.KeywordFunc)
        {
            functions.Add(ParseFunctionDeclaration());
        }

        Expect(TokenType.EndOfFile);
        return new ProgramNode(functions);
    }

    private FunctionDeclaration ParseFunctionDeclaration()
    {
        Token keyword = Expect(TokenType.KeywordFunc);
        Token name = Expect(TokenType.Identifier);
        Expect(TokenType.LeftParen);
        List<Parameter> parameters = _current.Type == TokenType.RightParen ? [] : ParseParameterList();
        Expect(TokenType.RightParen);
        DataType returnType = DataType.Void;
        if (_current.Type == TokenType.Arrow)
        {
            Advance();
            returnType = ParseType();
        }

        return new FunctionDeclaration(name.Lexeme, name.Position, parameters, returnType, ParseBlock(), keyword.Position);
    }

    private List<Parameter> ParseParameterList()
    {
        List<Parameter> parameters = [ParseParameter()];
        while (_current.Type == TokenType.Comma)
        {
            Advance();
            parameters.Add(ParseParameter());
        }

        return parameters;
    }

    private Parameter ParseParameter()
    {
        Token name = Expect(TokenType.Identifier);
        Expect(TokenType.Colon);
        return new Parameter(name.Lexeme, name.Position, ParseType());
    }

    private DataType ParseType()
    {
        DataType type = _current.Type switch
        {
            TokenType.KeywordInt => DataType.Int,
            TokenType.KeywordFloat => DataType.Float,
            TokenType.KeywordBool => DataType.Bool,
            _ => throw Error($"ожидается тип 'int', 'float' или 'bool', получено {DescribeToken(_current)}", _current),
        };
        Advance();
        return type;
    }

    // Разбирает блок инструкций в фигурных скобках (правило block).
    private BlockStatement ParseBlock()
    {
        Token openBrace = Expect(TokenType.LeftBrace);
        List<Statement> statements = [];
        while (_current.Type is not (TokenType.RightBrace or TokenType.EndOfFile))
        {
            statements.Add(ParseStatement());
        }

        Expect(TokenType.RightBrace);
        return new BlockStatement(statements, openBrace.Position);
    }

    private Statement ParseStatement()
    {
        return _current.Type switch
        {
            TokenType.LeftBrace => ParseBlock(),
            TokenType.KeywordVar => ParseVariableDeclaration(),
            TokenType.KeywordReturn => ParseReturnStatement(),
            TokenType.KeywordIf => ParseIfStatement(),
            TokenType.KeywordWhile => ParseWhileStatement(),
            TokenType.KeywordFor => ParseForStatement(),
            TokenType.KeywordBreak => ParseBreakStatement(),
            TokenType.KeywordContinue => ParseContinueStatement(),
            _ => ParseExpressionStatement(),
        };
    }

    // Разбирает объявление переменной с точкой с запятой (правило variable_declaration).
    private VariableDeclarationStatement ParseVariableDeclaration()
    {
        VariableDeclarationStatement declaration = ParseVariableDefinition();
        Expect(TokenType.Semicolon);
        return declaration;
    }

    // Разбирает объявление переменной без завершающей точки с запятой (правило variable_definition).
    private VariableDeclarationStatement ParseVariableDefinition()
    {
        Advance();
        Token name = Expect(TokenType.Identifier);
        Expect(TokenType.Colon);
        DataType type = ParseType();
        Expect(TokenType.Assign);
        Expression initializer = ParseExpression();
        return new VariableDeclarationStatement(name.Lexeme, initializer, name.Position, type);
    }

    private ReturnStatement ParseReturnStatement()
    {
        Token keyword = Advance();
        Expression? value = _current.Type == TokenType.Semicolon ? null : ParseExpression();
        Expect(TokenType.Semicolon);
        return new ReturnStatement(value, keyword.Position);
    }

    // Разбирает инструкцию-выражение или присваивание с точкой с запятой (правило expression_statement).
    private Statement ParseExpressionStatement()
    {
        Statement statement = ParseSimpleStatement();
        Expect(TokenType.Semicolon);
        return statement;
    }

    // Разбирает выражение или присваивание без завершающей точки с запятой (правило simple_statement).
    private Statement ParseSimpleStatement()
    {
        SourcePosition start = _current.Position;
        Expression left = ParseExpression();
        if (_current.Type != TokenType.Assign)
        {
            return new ExpressionStatement(left, start);
        }

        if (left is not VariableExpression variable)
        {
            throw Error("слева от '=' ожидается имя переменной", _current);
        }

        Advance();
        Expression value = ParseExpression();
        return new AssignmentStatement(variable.Name, value, variable.Position);
    }

    // Разбирает ветвление; ветка else — блок либо следующее ветвление (правило if_statement).
    private IfStatement ParseIfStatement()
    {
        Token keyword = Advance();
        Expression condition = ParseCondition();
        BlockStatement thenBranch = ParseBlock();
        Statement? elseBranch = null;
        if (_current.Type == TokenType.KeywordElse)
        {
            Advance();
            elseBranch = _current.Type == TokenType.KeywordIf ? ParseIfStatement() : ParseBlock();
        }

        return new IfStatement(condition, thenBranch, elseBranch, keyword.Position);
    }

    // Разбирает цикл while (правило while_statement).
    private WhileStatement ParseWhileStatement()
    {
        Token keyword = Advance();
        Expression condition = ParseCondition();
        BlockStatement body = ParseBlock();
        return new WhileStatement(condition, body, keyword.Position);
    }

    // Разбирает цикл for; каждая из трёх частей заголовка может отсутствовать (правило for_statement).
    private ForStatement ParseForStatement()
    {
        Token keyword = Advance();
        Expect(TokenType.LeftParen);
        Statement? initializer = null;
        if (_current.Type != TokenType.Semicolon)
        {
            initializer = _current.Type == TokenType.KeywordVar ? ParseVariableDefinition() : ParseSimpleStatement();
        }

        Expect(TokenType.Semicolon);
        Expression? condition = _current.Type == TokenType.Semicolon ? null : ParseExpression();
        Expect(TokenType.Semicolon);
        Statement? step = _current.Type == TokenType.RightParen ? null : ParseSimpleStatement();
        Expect(TokenType.RightParen);
        BlockStatement body = ParseBlock();
        return new ForStatement(initializer, condition, step, body, keyword.Position);
    }

    private BreakStatement ParseBreakStatement()
    {
        Token keyword = Advance();
        Expect(TokenType.Semicolon);
        return new BreakStatement(keyword.Position);
    }

    private ContinueStatement ParseContinueStatement()
    {
        Token keyword = Advance();
        Expect(TokenType.Semicolon);
        return new ContinueStatement(keyword.Position);
    }

    // Разбирает условие в круглых скобках (правило condition).
    private Expression ParseCondition()
    {
        Expect(TokenType.LeftParen);
        Expression condition = ParseExpression();
        Expect(TokenType.RightParen);
        return condition;
    }

    // Разбирает выражение (правило expression).
    private Expression ParseExpression()
    {
        Expression left = ParseAndExpression();
        while (_current.Type == TokenType.Or)
        {
            Token operation = Advance();
            left = new BinaryExpression(BinaryOperator.Or, left, ParseAndExpression(), operation.Position);
        }

        return left;
    }

    private Expression ParseAndExpression()
    {
        Expression left = ParseComparisonExpression();
        while (_current.Type == TokenType.And)
        {
            Token operation = Advance();
            left = new BinaryExpression(BinaryOperator.And, left, ParseComparisonExpression(), operation.Position);
        }

        return left;
    }

    // Разбирает сравнение (правило comparison_expression). Оператор сравнения неассоциативен:
    // после первого сравнения второго оператора в той же цепочке нет, поэтому a < b < c — синтаксическая ошибка.
    private Expression ParseComparisonExpression()
    {
        Expression left = ParseAdditiveExpression();
        if (_current.Type is not (TokenType.Equal or TokenType.NotEqual or TokenType.Less
            or TokenType.LessEqual or TokenType.Greater or TokenType.GreaterEqual))
        {
            return left;
        }

        Token operation = Advance();
        Expression right = ParseAdditiveExpression();
        return new BinaryExpression(ToBinaryOperator(operation.Type), left, right, operation.Position);
    }

    // Разбирает сложение и вычитание (правило additive_expression).
    private Expression ParseAdditiveExpression()
    {
        Expression left = ParseMultiplicativeExpression();
        while (_current.Type is TokenType.Plus or TokenType.Minus)
        {
            Token operation = Advance();
            Expression right = ParseMultiplicativeExpression();
            left = new BinaryExpression(ToBinaryOperator(operation.Type), left, right, operation.Position);
        }

        return left;
    }

    // Разбирает умножение, деление и взятие остатка (правило multiplicative_expression).
    private Expression ParseMultiplicativeExpression()
    {
        Expression left = ParseUnaryExpression();
        while (_current.Type is TokenType.Star or TokenType.Slash or TokenType.Percent)
        {
            Token operation = Advance();
            Expression right = ParseUnaryExpression();
            left = new BinaryExpression(ToBinaryOperator(operation.Type), left, right, operation.Position);
        }

        return left;
    }

    // Разбирает унарный минус и логическое отрицание (правило unary_expression).
    private Expression ParseUnaryExpression()
    {
        if (_current.Type is not (TokenType.Minus or TokenType.Not))
        {
            return ParsePrimaryExpression();
        }

        Token operation = Advance();
        Expression operand = ParseUnaryExpression();
        UnaryOperator unary = operation.Type == TokenType.Minus ? UnaryOperator.Negate : UnaryOperator.Not;
        return new UnaryExpression(unary, operand, operation.Position);
    }

    // Имя без скобок — переменная; со скобками — вызов функции.
    // Скобки нужны только для порядка разбора, поэтому в дереве для них отдельного узла нет.
    private Expression ParsePrimaryExpression()
    {
        switch (_current.Type)
        {
            case TokenType.IntLiteral:
                Token literal = Advance();
                return new IntLiteralExpression(literal.IntValue, literal.Position);
            case TokenType.FloatLiteral:
                Token number = Advance();
                return new FloatLiteralExpression(number.FloatValue, number.Position);
            case TokenType.KeywordTrue:
            case TokenType.KeywordFalse:
                Token boolean = Advance();
                return new BoolLiteralExpression(boolean.Type == TokenType.KeywordTrue, boolean.Position);
            case TokenType.Identifier:
                Token name = Advance();
                if (_current.Type == TokenType.LeftParen)
                {
                    return ParseCallSuffix(name);
                }

                return new VariableExpression(name.Lexeme, name.Position);
            case TokenType.LeftParen:
                Advance();
                Expression inner = ParseExpression();
                Expect(TokenType.RightParen);
                return inner;
            default:
                throw Error("ожидается число, имя или выражение в скобках", _current);
        }
    }

    private CallExpression ParseCallSuffix(Token name)
    {
        Expect(TokenType.LeftParen);
        List<Expression> arguments = _current.Type == TokenType.RightParen ? [] : ParseArgumentList();
        Expect(TokenType.RightParen);
        return new CallExpression(name.Lexeme, arguments, name.Position);
    }

    // Разбирает аргументы вызова, разделённые запятыми (правило argument_list).
    private List<Expression> ParseArgumentList()
    {
        List<Expression> arguments = [ParseExpression()];
        while (_current.Type == TokenType.Comma)
        {
            Advance();
            arguments.Add(ParseExpression());
        }

        return arguments;
    }

    // Возвращает бинарный оператор AST для токена арифметической операции или операции сравнения.
    private static BinaryOperator ToBinaryOperator(TokenType type)
    {
        return type switch
        {
            TokenType.Plus => BinaryOperator.Add,
            TokenType.Minus => BinaryOperator.Subtract,
            TokenType.Star => BinaryOperator.Multiply,
            TokenType.Slash => BinaryOperator.Divide,
            TokenType.Percent => BinaryOperator.Remainder,
            TokenType.Equal => BinaryOperator.Equal,
            TokenType.NotEqual => BinaryOperator.NotEqual,
            TokenType.Less => BinaryOperator.Less,
            TokenType.LessEqual => BinaryOperator.LessEqual,
            TokenType.Greater => BinaryOperator.Greater,
            TokenType.GreaterEqual => BinaryOperator.GreaterEqual,
            _ => throw new InvalidOperationException("Неизвестный бинарный оператор"),
        };
    }

    // Создаёт ошибку с позицией указанного токена.
    private static CompilationException Error(string description, Token token)
    {
        return new CompilationException(description, token.Position);
    }

    // Описывает ожидаемый токен для сообщения об ошибке.
    private static string DescribeTokenType(TokenType type)
    {
        return type switch
        {
            TokenType.KeywordFunc => "'func'",
            TokenType.Identifier => "идентификатор",
            TokenType.LeftParen => "'('",
            TokenType.RightParen => "')'",
            TokenType.LeftBrace => "'{'",
            TokenType.RightBrace => "'}'",
            TokenType.Colon => "':'",
            TokenType.Assign => "'='",
            TokenType.Semicolon => "';'",
            TokenType.EndOfFile => "конец файла",
            _ => throw new InvalidOperationException("Нет описания для категории токена"),
        };
    }

    // Описывает встреченный токен для сообщения об ошибке.
    private static string DescribeToken(Token token)
    {
        return token.Type == TokenType.EndOfFile ? "конец файла" : $"'{token.Lexeme}'";
    }

    // Проверяет категорию текущего токена и переходит к следующему.
    private Token Expect(TokenType type)
    {
        if (_current.Type != type)
        {
            throw Error($"ожидается {DescribeTokenType(type)}, получено {DescribeToken(_current)}", _current);
        }

        return Advance();
    }

    // Переходит к следующему токену и возвращает текущий.
    private Token Advance()
    {
        Token previous = _current;
        _current = _lexer.NextToken();
        return previous;
    }
}