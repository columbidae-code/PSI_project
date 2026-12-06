using beveikZinojau.lt.Services.Geography.GeoGameEnum;
using beveikZinojau.lt.Services.Geography.GeoGameRecords;
using beveikZinojau.lt.Services.Geography.GeoModels;

namespace beveikZinojau.lt.Services.Geography.GeoInterfaces
{
    public interface IGeoAnswerService
    {
        (GeoAnswerChecked? Answer, GeoGameError Error) CheckAnswer(Guid sessionId, GeoAnswerRequest request);
    }
}