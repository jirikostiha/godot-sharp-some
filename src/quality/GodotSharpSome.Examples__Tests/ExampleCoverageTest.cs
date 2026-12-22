using System.Reflection;
using System.Reflection.Metadata;
using System.Reflection.Metadata.Ecma335;
using System.Reflection.PortableExecutable;
using GodotSharpSome.Drawing2D.Examples;

namespace GodotSharpSome.Examples.Tests;

/// <summary> Every drawing function and control of every library has an example. </summary>
public class ExampleCoverageTest
{
    private static readonly Assembly s_examples = typeof(ExampleNodeBase).Assembly;

    /// <summary> Libraries this build depends on; the output folder may also hold those of another branch. </summary>
    public static TheoryData<string> Libraries() => new(
        ((string)AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES")!).Split(Path.PathSeparator)
            .Select(file => Path.GetFileNameWithoutExtension(file))
            .Where(name => name.StartsWith("GodotSharpSome.", StringComparison.Ordinal)
                && !name.StartsWith("GodotSharpSome.Examples", StringComparison.Ordinal)));

    [Theory]
    [MemberData(nameof(Libraries))]
    public void DrawingFunctionsAndControls_AreUsedByExamples(string library)
    {
        var functions = DrawingFunctions(Assembly.Load(library)).ToHashSet();

        Assert.NotEmpty(functions);
        Assert.Empty(functions.Except(CalledFunctions()));
    }

    /// <summary> Overloads are one function; a pen is called through its interface, by the multiline. </summary>
    private static IEnumerable<string> DrawingFunctions(Assembly library) =>
        library.GetExportedTypes()
            .Where(type => !typeof(Drawing2D.IStraightLineAppender).IsAssignableFrom(type))
            .SelectMany(type => type.GetMembers(BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly))
            .OfType<MethodBase>()
            .Where(method => method.Name.StartsWith("Draw", StringComparison.Ordinal)
                || method.Name.StartsWith("Append", StringComparison.Ordinal)
                || (method.IsConstructor && !method.DeclaringType!.IsAbstract && method.DeclaringType.IsAssignableTo(typeof(Godot.CanvasItem))))
            .Select(FullName);

    private static IEnumerable<string> CalledFunctions()
    {
        using var file = new PEReader(File.OpenRead(s_examples.Location));
        var count = file.GetMetadataReader().GetTableRowCount(TableIndex.MemberRef);

        // any types will do: a signature with type parameters is only read when they are given
        var genericArguments = Enumerable.Repeat(typeof(object), 8).ToArray();

        return Enumerable.Range(1, count)
            .Select(row => MetadataTokens.GetToken(MetadataTokens.MemberReferenceHandle(row)))
            .Select(token => s_examples.ManifestModule.ResolveMember(token, genericArguments, genericArguments))
            .OfType<MethodBase>()
            .Select(FullName)
            .ToList();
    }

    /// <summary> An override goes by its base function, which is the one the compiler calls. </summary>
    private static string FullName(MethodBase method)
    {
        method = (method as MethodInfo)?.GetBaseDefinition() ?? method;
        var type = method.DeclaringType!;

        return $"{(type.IsGenericType ? type.GetGenericTypeDefinition() : type).Name}.{method.Name}";
    }
}
