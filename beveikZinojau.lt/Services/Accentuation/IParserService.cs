using beveikZinojau.lt.Models;

namespace beveikZinojau.lt.Services.Accentuation
{
    public interface IParserService
    {
        Task GenerateAllLevelsJsonAsync();
        Task<Dictionary<string, AccentuationWord>> ParseDocxAsync(string docxFilePath);
        Task ParseDocxToJsonFileAsync(string docxFilePath, string outputJsonPath);
    }
}