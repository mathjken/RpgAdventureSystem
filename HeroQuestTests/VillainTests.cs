using HeroQuest;
using Xunit;

namespace HeroQuestTests
{
    public class VillainTests
    {
        [Fact]
        public void Villain_TakesDamage_AndStaysAlive()
        {
            // Arrange
            var villain = new Villain("Ultron", 50, 10);

            // Act
            villain.TakeDamage(20);

            // Assert
            Assert.Equal(30, villain.Health);
            Assert.True(villain.IsAlive());
        }
    }
}