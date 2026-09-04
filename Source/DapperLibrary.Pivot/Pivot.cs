namespace DapperLibrary;

public class Pivot
{
    private Pivot()
    {

    }

    public static IPivot CreateInstance()
    {
        return new PivotInternal();
    }
}