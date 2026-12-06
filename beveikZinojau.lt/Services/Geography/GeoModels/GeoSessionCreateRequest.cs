namespace beveikZinojau.lt.Services.Geography.GeoModels
{
    public class GeoSessionCreateRequest
    {
        public int QuestionCount { get; set; }

        public List<string> QuestionTypes { get; set; } = new();
        public bool? IsMultiplayer { get; set; }
    }
}
