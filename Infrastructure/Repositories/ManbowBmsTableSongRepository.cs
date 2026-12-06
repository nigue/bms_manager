using System.IO;
using System.Text.Json;
using bms_manager.Domain.Model;
using bms_manager.Infrastructure.Dto;

namespace bms_manager.Infrastructure.Repositories;

public class ManbowBmsTableSongRepository
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower
    };
    
    public IReadOnlyList<TableSong> GetAll(int EventNumber)
    {
        string path = Path.Combine(
            AppContext.BaseDirectory,
            "Infrastructure",
            "Data",
            $"manbow-{EventNumber}.json");
        string json = File.ReadAllText(path);

        IReadOnlyList<ManbowBmsTableSongDto> _events = 
            JsonSerializer.Deserialize<List<ManbowBmsTableSongDto>>(json, JsonOptions)
            ?? throw new InvalidDataException("The Manbow table song data file contains no valid event list.");
        
        return _events
            .Select(it => it.ToModel())
            .ToArray();
    }
}