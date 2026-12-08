using beveikZinojau.lt.Services.Accentuation.AccentuationGameModels;

namespace beveikZinojau.lt.Services.Accentuation.AccentuationGameInterfaces
{
    public interface IParserService
    {
        Task GenerateAllLevelsJsonAsync();
        Task<Dictionary<string, AccentuationWord>> ParseDocxAsync(string docxFilePath);
        Task ParseDocxToJsonFileAsync(string docxFilePath, string outputJsonPath);
    }
}