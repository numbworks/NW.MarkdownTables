using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Text.Json;

#region Shared Logic

string libraryName = ReadLibraryName();

LoadLibrary(libraryName);
Console.WriteLine($"Library '{libraryName}' loaded successfully.");

#endregion

#region Custom Logic

string entryPointName = "MarkdownTabulizer";
dynamic markdownTabulizer = CreateLibraryEntryPoint(entryPointName, Array.Empty<object>(), libraryName);

Type strategiesType = Type.GetType($"NW.MarkdownTables.Strategies.NullHandlingStrategies, {libraryName}")
    ?? throw new TypeLoadException($"Could not resolve NullHandlingStrategies in '{libraryName}'.");
object throwException = Enum.Parse(strategiesType, "ThrowException");

var car = new { Brand = "Dodge", Model = "Charger", Year = 1966u, Price = 13500u, Currency = "USD" };
Type carType = car.GetType();
var cars = (System.Collections.IList)Activator.CreateInstance(typeof(List<>).MakeGenericType(carType))!;
cars.Add(car);
cars.Add(new { Brand = "Hummer", Model = "H2", Year = 2001u, Price = 24200u, Currency = "USD" });

var toMarkdownTable = ((object)markdownTabulizer).GetType()
    .GetMethods()
    .First(m => m.Name == "ToMarkdownTable" && m.GetParameters().Length == 3)
    .MakeGenericMethod(carType);
    
Console.WriteLine(toMarkdownTable.Invoke(markdownTabulizer, new object[] { false, throwException, cars }));

#endregion

#region Helpers

private string ReadLibraryName()
{

    if (Args.Count == 0 || string.IsNullOrWhiteSpace(Args[0]))
        throw new ArgumentException("Library name must be provided as the first argument from launch.json.");

    return Args[0];

}
private void LoadLibrary(string libraryName)
{

    string binPath = Environment.GetEnvironmentVariable("DOTNET_BIN_PATH")
        ?? throw new InvalidOperationException("DOTNET_BIN_PATH environment variable is not set.");

    string libraryDir = Path.Combine(binPath, libraryName, "bin", "net8.0");
    string mainDllPath = Path.Combine(libraryDir, $"{libraryName}.dll");

    if (!File.Exists(mainDllPath))
        throw new FileNotFoundException($"Assembly not found at: {mainDllPath}");

    AppDomain.CurrentDomain.AssemblyResolve += (sender, args) =>
    {
        string rawName = new AssemblyName(args.Name).Name;
        string assemblyFileName = rawName + ".dll";

        string localPath = Path.Combine(libraryDir, assemblyFileName);
        if (File.Exists(localPath))
            return Assembly.LoadFrom(localPath);

        string[] matches = Directory.GetFiles(binPath, assemblyFileName, SearchOption.AllDirectories);
        if (matches.Length > 0)
            return Assembly.LoadFrom(matches[0]);

        return null;
    };

    Assembly.LoadFrom(mainDllPath);

}
private dynamic CreateLibraryEntryPoint(string entrlyPointName, object[] entrlyPointParams, string libraryName)
{

    string typeName = $"{libraryName}.{entrlyPointName}, {libraryName}";

    Type counterType = Type.GetType(typeName)
        ?? throw new TypeLoadException($"Could not resolve '{typeName}' type.");

    return Activator.CreateInstance(counterType, entrlyPointParams);

}

#endregion