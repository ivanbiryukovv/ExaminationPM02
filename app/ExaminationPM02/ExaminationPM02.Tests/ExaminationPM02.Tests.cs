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
        Assert.Contains("Êðàò÷àéøåå ðàññòîÿíèå: 30.00 êì", output);
        Assert.Contains("Íåîáõîäèìûé ðàñõîä òîïëèâà: 3.00 ë", output);
        Assert.Contains("Ìàðøðóò: 1 - 2 - 3", output);
    }
}
