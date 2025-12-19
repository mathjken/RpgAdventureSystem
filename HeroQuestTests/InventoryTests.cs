using Xunit;
using HeroQuest;

namespace HeroQuestTests
{
    public class InventoryTests
    {
        // Ensure this is NOT inside another { } block
        [Fact]
        public void Inventory_CanSwitchWeapons()
        {
            // Arrange
            var repulsors = new SuitComponent("Repulsors", 20);
            var missiles = new SuitComponent("Missiles", 50);
            var inventory = new Inventory(repulsors);
            inventory.AddWeapon(missiles);

            // Act
            inventory.EquipWeapon(1); 

            // Assert
            Assert.Equal("Missiles", inventory.ActiveWeapon.SystemName);
        }
    } // End of Class
}