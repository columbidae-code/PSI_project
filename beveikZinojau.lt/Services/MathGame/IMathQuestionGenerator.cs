using beveikZinojau.lt.Services.MathGame.MathRecords;

namespace beveikZinojau.lt.Services.MathGame
{
    public interface IMathQuestionGenerator
    {
        GeneratedMathQuestion Generate(IReadOnlyList<string> questionTypes);
        bool IsSupported(string questionType);
    }
}