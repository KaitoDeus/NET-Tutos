using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace NET_Tutos.BuildingBlocks.Common.Sandbox;

/// <summary>
/// Syntax and SemanticModel allowlist validator for Roslyn C# scripts.
/// Closes namespace-alias, unqualified-import, global::, and reflection bypasses
/// that defeat naive substring keyword blacklists.
/// </summary>
public static class RoslynSemanticSandbox
{
    private static readonly HashSet<string> AllowedNamespaces = new(StringComparer.Ordinal)
    {
        "System",
        "System.Collections",
        "System.Collections.Generic",
        "System.Collections.ObjectModel",
        "System.Collections.Concurrent",
        "System.Collections.Immutable",
        "System.Linq",
        "System.Linq.Expressions",
        "System.Text",
        "System.Text.Json",
        "System.Text.Json.Serialization",
        "System.Text.RegularExpressions",
        "System.Threading.Channels",
        "System.Threading.Tasks",
        "System.Numerics",
        "System.Globalization"
    };

    private static readonly HashSet<string> AllowedSystemThreadingTypes = new(StringComparer.Ordinal)
    {
        "System.Threading.CancellationToken",
        "System.Threading.CancellationTokenSource"
    };

    private static readonly HashSet<string> BlockedFullTypeNames = new(StringComparer.Ordinal)
    {
        "System.Environment",
        "System.AppDomain",
        "System.Activator",
        "System.GC",
        "System.Threading.Tasks.Parallel",
        "System.Threading.Thread",
        "System.Threading.ThreadPool",
        "System.Threading.Timer",
        "System.Runtime.Loader.AssemblyLoadContext"
    };

    private static readonly HashSet<string> BlockedConsoleMembers = new(StringComparer.Ordinal)
    {
        "SetOut",
        "SetIn",
        "SetError",
        "OpenStandardInput",
        "OpenStandardOutput",
        "OpenStandardError",
        "Read",
        "ReadLine",
        "ReadKey",
        "In",
        "Out",
        "Error"
    };

    private static readonly HashSet<string> BlockedTaskMembers = new(StringComparer.Ordinal)
    {
        "Run",
        "Factory"
    };

    private static readonly HashSet<string> BlockedTypeMembers = new(StringComparer.Ordinal)
    {
        "Assembly",
        "GetMethod",
        "GetMethods",
        "GetField",
        "GetFields",
        "GetProperty",
        "GetProperties",
        "GetConstructor",
        "GetConstructors",
        "GetMember",
        "GetMembers",
        "InvokeMember",
        "GetType",
        "GetTypeFromProgID",
        "GetTypeFromCLSID"
    };

    /// <summary>
    /// Pre-compile syntax check that rejects unsafe language constructs, dynamic dispatch,
    /// extern declarations, disallowed using directives, and direct calls to dangerous Console members.
    /// </summary>
    public static string ValidateSyntax(string code)
    {
        var parseOptions = CSharpParseOptions.Default.WithKind(SourceCodeKind.Script);
        var tree = CSharpSyntaxTree.ParseText(code, parseOptions);
        var root = tree.GetRoot();

        foreach (var node in root.DescendantNodes())
        {
            switch (node)
            {
                case UnsafeStatementSyntax:
                case PointerTypeSyntax:
                    return Blocked("unsafe/pointer syntax");

                case MethodDeclarationSyntax m when m.Modifiers.Any(SyntaxKind.ExternKeyword) || m.Modifiers.Any(SyntaxKind.UnsafeKeyword):
                    return Blocked("extern/unsafe method");

                case UsingDirectiveSyntax u when u.Name != null:
                {
                    var nsName = u.Name.ToString();
                    if (nsName.StartsWith("global::", StringComparison.Ordinal))
                    {
                        nsName = nsName["global::".Length..];
                    }

                    // Allow namespace aliases only if they target an allowed namespace or allowed type prefix
                    if (!IsAllowedNamespaceOrTypePrefix(nsName))
                    {
                        return Blocked($"namespace '{nsName}'");
                    }
                    break;
                }

                case IdentifierNameSyntax id when id.Identifier.Text == "dynamic":
                    return Blocked("dynamic");

                case MemberAccessExpressionSyntax ma:
                {
                    var target = ma.Expression.ToString();
                    var member = ma.Name.Identifier.Text;
                    if ((target is "Console" or "System.Console" or "global::System.Console") &&
                        BlockedConsoleMembers.Contains(member))
                    {
                        return Blocked($"Console.{member}");
                    }
                    if ((target is "Task" or "System.Threading.Tasks.Task" or "global::System.Threading.Tasks.Task") &&
                        BlockedTaskMembers.Contains(member))
                    {
                        return Blocked($"Task.{member}");
                    }
                    break;
                }

                case AttributeSyntax attr:
                {
                    var name = attr.Name.ToString();
                    if (name.Contains("DllImport", StringComparison.OrdinalIgnoreCase) ||
                        name.Contains("LibraryImport", StringComparison.OrdinalIgnoreCase) ||
                        name.Contains("UnmanagedCallersOnly", StringComparison.OrdinalIgnoreCase))
                    {
                        return Blocked($"attribute '{name}'");
                    }
                    break;
                }
            }
        }

        return string.Empty;
    }

    /// <summary>
    /// Post-compile semantic check that resolves every referenced type/member symbol against the
    /// sandbox allowlist, defeating aliases, unqualified imports, and global:: prefixes.
    /// </summary>
    public static string ValidateCompilation(Compilation compilation)
    {
        foreach (var tree in compilation.SyntaxTrees)
        {
            var model = compilation.GetSemanticModel(tree, ignoreAccessibility: true);
            var root = tree.GetRoot();

            foreach (var node in root.DescendantNodes())
            {
                if (node is UsingDirectiveSyntax)
                {
                    continue;
                }

                var symbol = model.GetSymbolInfo(node).Symbol;
                if (symbol == null)
                {
                    continue;
                }

                // Ignore script-defined symbols declared inside the user's own source
                if (symbol.Locations.Any(l => l.IsInSource))
                {
                    continue;
                }

                if (symbol is ITypeSymbol typeSymbol)
                {
                    var typeError = CheckTypeSymbol(typeSymbol);
                    if (!string.IsNullOrEmpty(typeError)) return typeError;
                }
                else if (symbol is IMethodSymbol or IPropertySymbol or IFieldSymbol or IEventSymbol)
                {
                    var containingType = symbol.ContainingType;
                    if (containingType != null)
                    {
                        var typeError = CheckTypeSymbol(containingType);
                        if (!string.IsNullOrEmpty(typeError)) return typeError;

                        var fullName = GetFullTypeName(containingType);
                        if (fullName == "System.Console" && BlockedConsoleMembers.Contains(symbol.Name))
                        {
                            return Blocked($"Console.{symbol.Name}");
                        }
                        if (fullName == "System.Threading.Tasks.Task" && BlockedTaskMembers.Contains(symbol.Name))
                        {
                            return Blocked($"Task.{symbol.Name}");
                        }
                        if (fullName == "System.Type" && BlockedTypeMembers.Contains(symbol.Name))
                        {
                            return Blocked($"Type.{symbol.Name}");
                        }
                    }
                }
            }
        }

        return string.Empty;
    }

    private static string CheckTypeSymbol(ITypeSymbol type)
    {
        if (type is IDynamicTypeSymbol)
        {
            return Blocked("dynamic");
        }

        if (type is IPointerTypeSymbol or IFunctionPointerTypeSymbol)
        {
            return Blocked("pointer type");
        }

        if (type is IArrayTypeSymbol arrayType)
        {
            return CheckTypeSymbol(arrayType.ElementType);
        }

        if (type is ITypeParameterSymbol or IErrorTypeSymbol)
        {
            return string.Empty;
        }

        if (type.Locations.Any(l => l.IsInSource))
        {
            return string.Empty;
        }

        var fullName = GetFullTypeName(type);
        if (BlockedFullTypeNames.Contains(fullName))
        {
            return Blocked(fullName);
        }

        if (AllowedSystemThreadingTypes.Contains(fullName))
        {
            return string.Empty;
        }

        var ns = type.ContainingNamespace?.ToDisplayString() ?? string.Empty;
        if (string.IsNullOrEmpty(ns) || ns == "<global namespace>")
        {
            return string.Empty;
        }

        if (!AllowedNamespaces.Contains(ns))
        {
            return Blocked(fullName);
        }

        return string.Empty;
    }

    private static bool IsAllowedNamespaceOrTypePrefix(string name)
    {
        if (AllowedNamespaces.Contains(name) || AllowedSystemThreadingTypes.Contains(name))
        {
            return true;
        }

        if (BlockedFullTypeNames.Contains(name))
        {
            return false;
        }

        // Allow `using Alias = AllowedNamespace.Type;` (e.g., `using J = System.Text.Json.JsonSerializer;`)
        int lastDot = name.LastIndexOf('.');
        if (lastDot > 0)
        {
            string parentNs = name[..lastDot];
            if (AllowedNamespaces.Contains(parentNs))
            {
                return true;
            }
        }

        return false;
    }

    private static string GetFullTypeName(ITypeSymbol type)
    {
        var original = type is INamedTypeSymbol named ? named.ConstructedFrom : type;
        var ns = original.ContainingNamespace?.ToDisplayString() ?? string.Empty;
        return string.IsNullOrEmpty(ns) || ns == "<global namespace>"
            ? original.Name
            : $"{ns}.{original.Name}";
    }

    private static string Blocked(string reason) =>
        $"Từ chối thực thi: Mã nguồn chứa API hoặc cú pháp bị cấm vì lý do an toàn bảo mật ({reason}).";
}
