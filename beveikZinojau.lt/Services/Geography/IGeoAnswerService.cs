using beveikZinojau.lt.Models;
using beveikZinojau.lt.Services.Geography.GeoGameEnum;
using beveikZinojau.lt.Services.Geography.GeoGameRecords;

namespace beveikZinojau.lt.Services.Geography
{
    public interface IGeoAnswerService
    {
        (GeoAnswerChecked? Answer, GeoGameError Error) CheckAnswer(Guid sessionId, GeoAnswerRequest request);
    }
}