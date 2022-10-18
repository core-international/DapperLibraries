namespace DapperLibrary.Model;

public class Tuple<T1, T2>
{
    /// <summary>Initializes a new instance of the <see cref="T:System.Tuple`2" /> class.</summary>
    /// <param name="item1">The value of the tuple's first component.</param>
    /// <param name="item2">The value of the tuple's second component.</param>
    public Tuple(T1 item1, T2 item2)
    {
        Item1 = item1;
        Item2 = item2;
    }

    /// <summary>Gets the value of the current <see cref="T:System.Tuple`2" /> object's first component.</summary>
    /// <returns>The value of the current <see cref="T:System.Tuple`2" /> object's first component.</returns>
    public T1 Item1 { get; set;}

    /// <summary>Gets the value of the current <see cref="T:System.Tuple`2" /> object's second component.</summary>
    /// <returns>The value of the current <see cref="T:System.Tuple`2" /> object's second component.</returns>
    public T2 Item2 { get; set; }

#pragma warning disable CS0659
    public override bool Equals(object obj)
#pragma warning restore CS0659
    {
        if (obj is Tuple<T1, T2> t)
        {
            return t.Item2 != null && t.Item1 != null && t.Item1.Equals(Item1) && t.Item2.Equals(Item2);
        }
        return false;
    }

}
