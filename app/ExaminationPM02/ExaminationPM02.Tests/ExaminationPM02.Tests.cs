using Microsoft.VisualStudio.TestPlatform.TestHost;
using System;
using System.IO;
using Xunit;

public class ProgramTests
{
    [Fact]
    public void Main_FindsShortestPathAndCalculatesFuel()
    {

        string simulatedInput = string.Join(Environment.NewLine, new[]
        {
            "3",
            "1", "2", "3",
            "10", "50",
            "0", "20",
            "0", "0",
            "10",
            "1", "3",
            "0"     
        });

        var inputReader = new StringReader(simulatedInput);
        var outputWriter = new StringWriter();

        Console.SetIn(inputReader);
        Console.SetOut(outputWriter);
 
        Program.Main(Array.Empty<string>());

        string output = outputWriter.ToString();
        Assert.Contains("Кратчайшее расстояние: 30,00 км", output);
        Assert.Contains("Необходимый расход топлива: 3,00 л", output);
        Assert.Contains("Маршрут: 1 - 2 - 3", output);
    }
}
