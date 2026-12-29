namespace Triforge.Zelda1.Extract;

/// <summary>Reads a table of values between commas, a line at a time (empty lines passed, spaces around a value taken away).</summary>
internal sealed class TextFieldParser(Stream stream) : IDisposable
{
    private readonly StreamReader _text = new(stream);
    private string? _next;
    private bool _looked;

    public void SetDelimiters(string comma) { }

    public bool EndOfData
    {
        get
        {
            if (!_looked)
            {
                do _next = _text.ReadLine(); while (_next != null && string.IsNullOrWhiteSpace(_next));
                _looked = true;
            }
            return _next == null;
        }
    }

    public string? ReadLine()
    {
        string? line = EndOfData ? null : _next;
        _looked = false;
        return line;
    }

    public string[] ReadFields() => ReadLine()!.Split(',').Select(v => v.Trim()).ToArray();

    public void Dispose() => _text.Dispose();
}
