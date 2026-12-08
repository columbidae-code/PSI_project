using beveikZinojau.lt.Services.Geography.GeoGameEnum;
using beveikZinojau.lt.Services.Geography.GeoGameRecords;
using beveikZinojau.lt.Services.Geography.GeoGameModels;

namespace beveikZinojau.lt.Services.Geography.GeoGameInterfaces
{
    public interface IGeoAnswerService
    {
        (GeoAnswerChecked? Answer, GeoGameError Error) CheckAnswer(Guid sessionId, GeoAnswerRequest request);
    }
}