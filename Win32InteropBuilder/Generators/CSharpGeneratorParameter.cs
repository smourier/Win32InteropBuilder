using Win32InteropBuilder.Model;

namespace Win32InteropBuilder.Generators
{
    public class CSharpGeneratorParameter(string name, string typeName, ParameterDirection? direction)
    {
        public string Name => name;
        public string TypeName => typeName;
        public ParameterDirection? Direction => direction;

        public bool IsArray => typeName.EndsWith("[]");
        public bool IsPinned => direction.HasValue || IsArray;

        public string ToArgumentDeclaration() => IsPinned ? $"{ElementTypeName}*" : TypeName;
        public string ToArgument() => IsPinned ? PinnedName : Name;
        public string ToFixedStatement() => $"fixed ({ElementTypeName}* {PinnedName} = {(IsArray ? null : "&")}{Name})";

        private string ElementTypeName => IsArray ? typeName[..^2] : typeName;
        private string PinnedName => name.TrimStart('@') + "Ptr";
    }
}
