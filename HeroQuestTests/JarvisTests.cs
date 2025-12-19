using Xunit;
using HeroQuest;

namespace HeroQuestTests
{
    public class JarvisTests
    {
        [Fact]
        public void ConductAttack_ReducesVillainHealth_BasedOnSuitComponent()
        {
            // Arrange
            var ironMan = new IronMan("Mark XLVI", 100, new SuitComponent("Unibeam", 50));
            var villain = new Villain("Yellowjacket", 100, 10);
            var jarvis = new Jarvis();

            // Act
            jarvis.ConductAttack(ironMan, villain);

            // Assert
            Assert.Equal(50, villain.Health);
        }

        [Fact]
        public void ProcessThreat_ReducesIronManArmor_BasedOnVillainAttack()
        {
            // Arrange
            var ironMan = new IronMan("Mark XLVI", 100, new SuitComponent("Repulsors", 20));
            var villain = new Villain("Thanos", 100, 40);
            var jarvis = new Jarvis();

            // Act
            jarvis.ProcessThreat(villain, ironMan);

            // Assert
            Assert.Equal(60, ironMan.ArmorIntegrity);
        }
    }
}