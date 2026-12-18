using MyApp;

namespace MyApp.Tests;

public class UnitTest1
{
    [Fact]
    public void Evaluate_DlaWartosciWiekszejOd5_ZwracaTrue()
    {
        Assert.True(Porownanie.Sprawdz(10));
    }

    [Fact]
    public void Evaluate_DlaWartosciMniejszejLubRownej5_ZwracaFalse()
    {
        Assert.False(Porownanie.Sprawdz(3));
    }

    [Fact]
    public void Evaluate_DlaWartosciRownej5_ZwracaFalse()
    {
        Assert.False(Porownanie.Sprawdz(5));
    }
}
