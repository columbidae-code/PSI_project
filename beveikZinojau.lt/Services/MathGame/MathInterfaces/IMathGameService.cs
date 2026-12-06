using beveikZinojau.lt.Services.Geography.GeoGameRecords;
using beveikZinojau.lt.Services.Geography.GeoModels;
using beveikZinojau.lt.Services.MathGame.MathEnum;
using beveikZinojau.lt.Services.MathGame.MathModels;
using beveikZinojau.lt.Services.MathGame.MathRecords;

namespace beveikZinojau.lt.Services.MathGame.MathInterfaces
{
    public interface IMathGameService
    {
        (MathAnswerChecked? Answer, MathGameError Error) CheckAnswer(Guid sessionId, MathAnswerRequest request);
        (GeoSessionCreated? Session, string? Error) CreateSession(GeoSessionCreateRequest request, string? userId = null);
        (MathQuestionIssued? Question, bool SessionMissing) GetQuestion(Guid sessionId);
        Task<(GeoGameResult? Result, MathGameError Error)> GetResultAsync(Guid sessionId, Guid playerId);
    }
}