using Curp;

namespace ExternalConsumer.SmokeTests;

public class ConsumerSmoke
{
    [Fact]
    public void Public_api_is_reachable_from_an_external_namespace()
    {
        Assert.True(CurpNumber.IsValid("HEGG560427MVZRRL04"));
        Assert.False(CurpNumber.IsValid("HEGG560427MVZRRL05"));
        Assert.True(CurpNumber.TryParse("HEGG560427MVZRRL04", out CurpInfo? info));
        Assert.Equal("Veracruz", info.StateName);
    }
}
