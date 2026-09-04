using DapperLibrary.Model;

namespace DapperLibrary.Merge.Tests.Model;

public class AsciiTests
{
    [Fact]
    public void Constants_HaveCorrectValues()
    {
        Assert.Equal('\x00', Ascii.NUL);
        Assert.Equal('\x01', Ascii.SOH);
        Assert.Equal('\x02', Ascii.STX);
        Assert.Equal('\x03', Ascii.ETX);
        Assert.Equal('\x04', Ascii.EOT);
        Assert.Equal('\x05', Ascii.ENQ);
        Assert.Equal('\x06', Ascii.ACK);
        Assert.Equal('\x07', Ascii.BEL);
        Assert.Equal('\x08', Ascii.BS);
        Assert.Equal('\x09', Ascii.TAB);
        Assert.Equal('\x0A', Ascii.LF);
        Assert.Equal('\x0B', Ascii.VT);
        Assert.Equal('\x0C', Ascii.FF);
        Assert.Equal('\x0D', Ascii.CR);
        Assert.Equal('\x0E', Ascii.SO);
        Assert.Equal('\x0F', Ascii.SI);
        Assert.Equal('\x10', Ascii.DLE);
        Assert.Equal('\x11', Ascii.DC1);
        Assert.Equal('\x12', Ascii.DC2);
        Assert.Equal('\x13', Ascii.DC3);
        Assert.Equal('\x14', Ascii.DC4);
        Assert.Equal('\x15', Ascii.NAK);
        Assert.Equal('\x16', Ascii.SYN);
        Assert.Equal('\x17', Ascii.ETB);
        Assert.Equal('\x18', Ascii.CAN);
        Assert.Equal('\x19', Ascii.EM);
        Assert.Equal('\x1A', Ascii.SUB);
        Assert.Equal('\x1B', Ascii.ESC);
        Assert.Equal('\x1C', Ascii.FS);
        Assert.Equal('\x1D', Ascii.GS);
        Assert.Equal('\x1E', Ascii.RS);
        Assert.Equal('\x1F', Ascii.US);
        Assert.Equal('\x7F', Ascii.DEL);
    }
}