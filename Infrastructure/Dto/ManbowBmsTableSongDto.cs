using bms_manager.Domain.Model;

namespace bms_manager.Infrastructure.Dto;

public record ManbowBmsTableSongDto(
    int SongNumber,
    string Team,
    string Artist,
    string Genre,
    string Title,
    int Total,
    string Regist,
    string Update
)
{
    public TableSong ToModel() => new(SongNumber, Team, Artist, Genre, Title, Total, Regist, Update);
};