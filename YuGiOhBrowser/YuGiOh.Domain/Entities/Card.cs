using System;

namespace YuGiOh.Domain.Entities;

public class Card
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    //? lo dejo asi por que el Type normal es una clase de C# y no quiero confundirlo con el Type de la carta
    public string TypeOf { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Race { get; set; } = string.Empty;
    public string ArcheType { get; set; } = string.Empty;
    public int? Attack { get; set; }
    public int? Defense { get; set; }
    public int? Level { get; set; }
    public string ImageUrl { get; set; } = string.Empty;
}
