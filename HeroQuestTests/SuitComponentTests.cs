namespace HeroQuestTests;

public class SuitComponentTests
{
    [Fact]
    public void SuitComponent_StoresDataCorrectly()
    {
        // Arrange and Act
        var laser = new HeroQuest.SuitComponent("Repulsor Beam", 50);
        //Assert
        Assert.Equal("Repulsor Beam", laser.SystemName);
        Assert.Equal(50, laser.DamageOutput);
    }
}
