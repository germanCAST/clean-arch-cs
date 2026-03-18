namespace YugiOH.Infrastructure.Http.Responses;

public class YgoCardResponse
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty;
    public string Desc { get; set; } = string.Empty;
    public string Race { get; set; } = string.Empty;
    public string Archetype { get; set; } = string.Empty;
    public int? Atk { get; set; }
    public int? Def { get; set; }
    public int? Level { get; set; }
    public List<YgoCardImageResponse> Card_Images { get; set; } = [];
}

public class YgoCardImageResponse
{
    public string Image_Url { get; set; } = string.Empty;
}
