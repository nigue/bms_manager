namespace bms_manager.Domain.Model;

public record TableSong(
    int SongNumber,
    string Team,
    string Artist,
    string Genre,
    string Title,
    int Total,
    string Regist,
    string Update)
{
}