namespace SpreadsheetLibrary.Extensions.BaseTypes
{
    /// <summary>
    ///     ByteArrayExtension class.
    /// </summary>
    public static class ByteArrayExtension
    {
        /// <summary>
        ///     Copies byte array to memory stream.
        /// </summary>
        /// <param name="bytes">The bytes.</param>
        /// <param name="memoryStream">The memory stream.</param>
        public static void CopyTo(this byte[] bytes, MemoryStream memoryStream)
        {
            memoryStream.Seek(0, SeekOrigin.Begin);
            memoryStream.Write(bytes, 0, bytes.Length);
        }
    }
}