// Where the commands write, usually the console UI
public interface IKommandOutput
{
    void WriteLine(string message);
    void WriteError(string message);
    void Clear();
    void Close();
}
