namespace Lumo.Ast;

/// <summary>Посетитель узлов AST: по одному методу Visit на каждый вид узла.</summary>
public interface IAstVisitor
{
    void Visit(ProgramNode node);

    void Visit(ArrayTypeDeclaration node);

    void Visit(StringLiteralExpression node);

    void Visit(ArrayCreationExpression node);

    void Visit(IndexExpression node);

    void Visit(IndexAssignmentStatement node);

    void Visit(FunctionDeclaration node);

    void Visit(Parameter node);

    void Visit(BlockStatement node);

    void Visit(ExpressionStatement node);

    void Visit(VariableDeclarationStatement node);

    void Visit(AssignmentStatement node);

    void Visit(ReturnStatement node);

    void Visit(IfStatement node);

    void Visit(WhileStatement node);

    void Visit(ForStatement node);

    void Visit(BreakStatement node);

    void Visit(ContinueStatement node);

    void Visit(VariableExpression node);

    void Visit(IntLiteralExpression node);

    void Visit(FloatLiteralExpression node);

    void Visit(BoolLiteralExpression node);

    void Visit(UnaryExpression node);

    void Visit(BinaryExpression node);

    void Visit(CallExpression node);
}