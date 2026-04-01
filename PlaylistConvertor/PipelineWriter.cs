using System.Text;
using System.Management.Automation;

internal class PipelineWriter : TextWriter
{
    private readonly Cmdlet _cmdlet;
    private readonly StringBuilder _sb;
    public PipelineWriter(Cmdlet cmdlet)
    {
        _cmdlet = cmdlet;
        _sb = new StringBuilder();
    }

    public override Encoding Encoding => Encoding.UTF8;

    public override void Write(string? value)
    {
        if (_sb.Length > 0 || !string.IsNullOrEmpty(value))
        {
            string str = string.Empty;
            if (_sb.Length > 0)
            {
                str += _sb.ToString();
                _sb.Clear();
            }
            if (!string.IsNullOrEmpty(value))
            {
                var trim = 0;
                if (value[^1] == '\n')
                {
                    trim++;
                    if (value[^2] == '\r')
                        trim++;
                }
                str += value[..^trim];
            }
            _cmdlet.WriteObject(str);
        }
    }

    public override void Write(char value)
    {
        if (value == '\r')
            return;

        if (value == '\n')
        {
            FlushChars();
            return;
        }

        _sb.Append(value);
    }

    public override void Close()
    {
        Flush();
    }

    public override void Flush()
    {
        FlushChars();
    }

    private void FlushChars()
    {
        if (_sb.Length > 0)
        {
            _cmdlet.WriteObject(_sb.ToString());
            _sb.Clear();
        }
    }
}