namespace W10_CW1.JsonFileRepository;

public interface IJsonRepository
{
    bool WriteFile();

    bool ReadFromFile();
}