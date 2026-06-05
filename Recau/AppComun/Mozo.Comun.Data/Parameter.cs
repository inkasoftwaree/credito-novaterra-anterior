using System.Data;

namespace Mozo.Comun.Data;

public class Parameter
{
    public Parameter()
    {
    }

    public Parameter(string name, object value, ParameterDirection direction = ParameterDirection.Input)
    {
        Name = name;
        Value = value;
        Direction = direction;
    }

    public Parameter(string name, object value, int size, ParameterDirection direction = ParameterDirection.Input)
    {
        Name = name;
        Value = value;
        Direction = direction;
        Size = size;
    }

    public ParameterDirection Direction { get; set; }

    public string Name { get; set; }

    public int Size { get; set; }

    public object Value { get; set; }
}