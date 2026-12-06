using beveikZinojau.lt.Services.Geography.GeoGameRecords;

namespace beveikZinojau.lt.Services.Geography.GeoInterfaces
{
    public interface IGeoQuestionService
    {
        Task<(GeoQuestionIssued? Question, bool SessionMissing)> GetQuestionAsync(Guid sessionId);
    }
}