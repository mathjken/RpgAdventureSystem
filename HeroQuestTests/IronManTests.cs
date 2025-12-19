using Xunit;
using HeroQuest;

namespace HeroQuestTests
{
    public class IronManTests
    {
        [Fact]
        public void TakeDamage_ReducesArmorIntegrity()
        {
            // Arrange
            var ironMan = new IronMan("Mark III", 100, new SuitComponent("Punch", 10));

            // Act
            ironMan.TakeDamage(30);

            // Assert
            Assert.Equal(70, ironMan.ArmorIntegrity);
        }

        [Fact]
        public void IsAlive_ReturnsFalse_WhenIntegrityIsZero()
        {
            // Arrange
            var ironMan = new IronMan("Mark I", 5, new SuitComponent("Flamethrower", 5));

            // Act
            ironMan.TakeDamage(10);

            // Assert
            Assert.False(ironMan.IsAlive());
        }
    }
}