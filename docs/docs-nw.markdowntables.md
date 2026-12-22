# NW.MarkdownTables
Contact: numbworks@gmail.com

## Revision History

| Date | Author | Description |
|---|---|---|
| 2024-02-11 | numbworks | Created. |
| 2026-12-22 | numbworks | Last update (v3.0.1). |

## Introduction

`NW.MarkdownTables` is a library to create Markdown tables out of the provided objects.

## This Library In Action: Single Row

Let's imagine to have a `Car` class such as: 

```csharp
class Car
{
    public string Brand { get; set; }
    public string Model { get; set; }
    public uint Year { get; set; }
    public uint Price { get; set; }
    public string Currency { get; set; }
}
```

If we do have an instance of that class that we want to format as `Markdown` table, we can do that by writing the following few lines of code:

```csharp
using System;
using NW.MarkdownTables;

...

Car car = new Car()
{
    Brand = "Dodge",
    Model = "Charger",
    Year = 1966,
    Price = 13500,
    Currency = "USD"
};

IMarkdownTabulizer markdownTabulizer = new MarkdownTabulizer();
string markdownTable = markdownTabulizer.ToMarkdownTable(false, car);

Console.WriteLine(markdownTable);
```

The output will be:

|Brand|Model|Year|Price|Currency|
|---|---|---|---|---|
|Dodge|Charger|1966|13500|USD|

By setting the `smallerFontSize` boolean flag in the `ToMarkdownTable` method to `true`, you'll get all the cells to be surrounded with `<sub></sub>` tags. This is a known workaround in `Markdown` to obtain a smaller font.

## This Library In Action: Multiple Rows

If you want to create a `Markdown` table with multiple rows, the `ToMarkdownTable` method supports collections of objects as well. Each object in the list will be one row of the table. 

You'll be asked to provide one of the available `NullHandlingStrategies` in order to instruct the method about how you want to handle eventual `null` items in your collection:

Please check the following example:

```csharp
using System;
using System.Collections.Generic; 
using NW.MarkdownTables;
using NW.MarkdownTables.Strategies;

...

List<Car> cars = new List<Car>()
{

    new Car()
    {
        Brand = "Dodge",
        Model = "Charger",
        Year = 1966,
        Price = 13500,
        Currency = "USD"
    },
    new Car()
    {
        Brand = "Hummer",
        Model = "H2",
        Year = 2001,
        Price = 24200,
        Currency = "USD"
    }

};

IMarkdownTabulizer markdownTabulizer = new MarkdownTabulizer();
string markdownTable
    = markdownTabulizer.ToMarkdownTable(
        false,
        NullHandlingStrategies.ThrowException,
        cars);

Console.WriteLine(markdownTable);
```

The output will be:

|Brand|Model|Year|Price|Currency|
|---|---|---|---|---|
|Dodge|Charger|1966|13500|USD|
|Hummer|H2|2001|24200|USD|

## This Library In Action: Additional Methods

In addition to the `ToMarkdownTable` method, the `MarkdownTabulizer` class provides additional methods that could be useful in some specific use cases, such as:

```csharp
...
public string ToMarkdownRow
    (bool smallerFontSize, params string[] values) { ... }
public string ToMarkdownRow<T>
    (bool smallerFontSize, T obj) { ... }
public string ToMarkdownHeader
    (bool smallerFontSize, params string[] values) { ... }
public string ToMarkdownHeader<T>
    (bool smallerFontSize, T obj) { ... }
...
```

## See Also: `contributionguide`

If you would like to contribute to this project, please take a look at the following document first:

- [docs-contributionguide-csharp.md](SeeAlso-contributionguide/docs-contributionguide-csharp.md)

## See Also: `developerguide`

To get started with this project as a developer, please give a look to the following document:

- [docs-developerguide-csharp.md](SeeAlso-developerguide/docs-developerguide-csharp.md)

## See Also: `frameworkfreeze`

To learn more about the "framework freeze" strategy adopted by this project, please have a look at the following document:

- [docs-frameworkfreeze-csharp.md](SeeAlso-frameworkfreeze/docs-frameworkfreeze-csharp.md)

## See Also: `knownissues`

To learn more about some known issues that might have required a workaround to make this project work, please have a look at the following document:

- [docs-knownissues-csharp.md](SeeAlso-knownissues/docs-knownissues-csharp.md)

## See Also: `nwbuilders`

This project includes portions of the `nwbuilders` project, which is documented here:

- [docs-nwbuilders-csharp.md](SeeAlso-nwbuilders/docs-nwbuilders-csharp.md)

## See Also: `nwlaunchers`

This project includes portions of the `nwlaunchers` project, which is documented here:

- [docs-nwlaunchers-csharp.md](SeeAlso-nwlaunchers/docs-nwlaunchers-csharp.md)

## See Also: `nwmakefiles`

This project includes portions of the `nwmakefiles` project, which is documented here:

- [docs-nwmakefiles-csharp.md](SeeAlso-nwmakefiles/docs-nwmakefiles-csharp.md)

## See Also: `nwpublishers`

To know more about the package publishing logic, please give a look to the following document:

- [docs-nwpublishers-csharp.md](SeeAlso-nwpublishers/docs-nwpublishers-csharp.md)

## See Also: `responsibleai`

To understand the AI-related guidelines adopted by this project, please give a look to the following document:

- [docs-responsibleai](SeeAlso-responsibleai/docs-responsibleai.md)

## See Also: `userguide`

To get started with this project as a user, please give a look to the following document:

- [docs-userguide-csharp.md](SeeAlso-userguide/docs-userguide-csharp.md)

## Markdown Toolset

Suggested toolset to view and edit this Markdown file:

- [Visual Studio Code](https://code.visualstudio.com/)
- [Markdown Preview Enhanced](https://marketplace.visualstudio.com/items?itemName=shd101wyy.markdown-preview-enhanced)
- [Markdown PDF](https://marketplace.visualstudio.com/items?itemName=yzane.markdown-pdf)