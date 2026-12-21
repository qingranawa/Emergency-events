using System.Reflection;
using System.Runtime.Versioning;

if (args.Length != 2)
{
    Console.Error.WriteLine("Usage: AssemblyValidation <assembly-path> <expected-version>");
    return 2;
}

string path = Path.GetFullPath(args[0]);
string expectedVersion = args[1];
if (!File.Exists(path) || new FileInfo(path).Length == 0)
{
    Console.Error.WriteLine($"Assembly is missing or empty: {path}");
    return 1;
}

AssemblyName identity;
try
{
    identity = AssemblyName.GetAssemblyName(path);
}
catch (BadImageFormatException exception)
{
    Console.Error.WriteLine($"Invalid managed PE assembly: {exception.Message}");
    return 1;
}

if (!string.Equals(identity.Name, "EmergencyEvents", StringComparison.Ordinal)
    || !string.Equals(identity.Version?.ToString(), expectedVersion + ".0", StringComparison.Ordinal))
{
    Console.Error.WriteLine($"Unexpected assembly identity {identity.Name} {identity.Version}; expected EmergencyEvents {expectedVersion}.0");
    return 1;
}

Assembly assembly = Assembly.LoadFile(path);
TargetFrameworkAttribute? framework = assembly.GetCustomAttribute<TargetFrameworkAttribute>();
if (framework?.FrameworkName != ".NETFramework,Version=v4.8")
{
    Console.Error.WriteLine($"Unexpected target framework metadata: {framework?.FrameworkName ?? "missing"}");
    return 1;
}

Console.WriteLine($"Assembly valid: {identity.Name} {identity.Version}, {framework.FrameworkName}, {new FileInfo(path).Length} bytes.");
return 0;
