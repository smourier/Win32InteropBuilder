namespace Win32InteropBuilder.Generators
{
    public enum CSharpGeneratorParameterOptions
    {
        None = 0x0,
        OutAsRef = 0x1,
        ComOutPtrAsIntPtr = 0x2,
        ComPtrAsIntPtr = 0x4,
    }
}
