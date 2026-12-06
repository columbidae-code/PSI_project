using beveikZinojau.lt.Services.Accentuation.AccentuationModels;

namespace beveikZinojau.lt.Services.Accentuation.AccentuationInterfaces
{
    public interface IParserService
    {
        Task GenerateAllLevelsJsonAsync();
        Task<Dictionary<string, AccentuationWord>> ParseDocxAsync(string docxFilePath);
        Task ParseDocxToJsonFileAsync(string docxFilePath, string outputJsonPath);
    }
}