namespace FinalProject1.UsersInterface;

internal interface FileInterface<T>
{
    List<T> Load();

    Task SaveAsync(List<T> data);
}
