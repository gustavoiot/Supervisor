using Supervisor.Core.Services;

namespace Supervisor.Tests;

public class IniReaderTests
{
    [Fact]
    public void ReadParameters_ShouldParseExpectedFields()
    {
        const string ini = """
            [Parameters]
            Frente=8
            Fonte=12
            Idioma=2
            GMT-HH=5
            Regiao=0
            ExibeCDC=1
            """;

        var reader = new IniReader();
        var result = reader.ReadParameters(ini);

        Assert.Equal(8, result.Frente);
        Assert.Equal(12, result.Fonte);
        Assert.Equal(2, result.Idioma);
        Assert.Equal(5, result.GmtOffsetHours);
        Assert.Equal(0, result.Regiao);
        Assert.True(result.ExibeCdc);
    }

    [Fact]
    public void ReadOperations_ShouldReadGroupedCodes()
    {
        const string ini = """
            [OPERACOES]
            198=CUT
            509=MAINTENANCE
            [Operacoestransb]
            699=LOADING CANE
            """;

        var reader = new IniReader();
        var result = reader.ReadOperations(ini);

        Assert.Equal(3, result.Count);
        Assert.Contains(result, o => o.Group == "OPERACOES" && o.Code == 198);
        Assert.Contains(result, o => o.Group == "Operacoestransb" && o.Code == 699);
    }
}
