using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using Bogus.DataSets;

namespace ConsoleAppUtil.PropertyFinder;

public class PropertyFinderExecutable(ILogger<PropertyFinderExecutable> logger) : IExecutable
{
    public string ComponentName => Constants.ComponentName.PropertyFinder;

    public Task ExecuteAsync()
    {
        var rawPath = Console.ReadLine() ?? "";
        var path = rawPath.Split('.');

        Property[] schema =
        [
            new Property { Name = "prop1", Type = "string" },
            new Property
            {
                Name = "nested1",
                Type = "array",
                Properties =
                [
                    new Property { Name = "child1", Type = "string" },
                    new Property { Name = "child2", Type = "boolean" },
                    new Property
                    {
                        Name = "nested2",
                        Type = "array",
                        Properties =
                        [
                            new Property { Name = "childOfChild1", Type = "date" },
                            new Property { Name = "childOfChild2", Type = "number" }
                        ]
                    }
                ]
            }
        ];

        var result = FindProperty(schema, 0, path);

        if (result is null)
        {
            logger.LogInformation("Property not found!");
        }
        else
        {
            result = result with { Properties = null };
            logger.LogInformation("{@Property}", result);
        }

        return Task.CompletedTask;
    }

    private static Property? FindProperty(Property[] currentSchema, int keyIndex, string[] pathKeys)
    {
        if (keyIndex >= pathKeys.Length)
        {
            return null;
        }

        var key = pathKeys[keyIndex];
        var prop = Array.Find(currentSchema, x => x.Name == key);

        if (prop is null)
        {
            return null;
        }

        if (keyIndex == pathKeys.Length - 1)
        {
            return prop;
        }

        if (prop.Type == "array")
        {
            return FindProperty(prop.Properties?.ToArray() ?? [], keyIndex + 1, pathKeys);
        }

        return null;
    }

    private record Property
    {
        public required string Name { get; init; }
        public required string Type { get; init; }
        public IEnumerable<Property>? Properties { get; init; }
    }
}