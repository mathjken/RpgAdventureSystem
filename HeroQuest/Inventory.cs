using System.Collections.Generic;

namespace HeroQuest
{
    public class Inventory
    {
        public List<SuitComponent> Weapons { get; set; }
        public SuitComponent ActiveWeapon { get; private set; }

        public Inventory(SuitComponent startingWeapon)
        {
            Weapons = new List<SuitComponent> { startingWeapon };
            ActiveWeapon = startingWeapon;
        }

        public void AddWeapon(SuitComponent newWeapon)
        {
            Weapons.Add(newWeapon);
        }

        public string EquipWeapon(int index)
        {
            if (index >= 0 && index < Weapons.Count)
            {
                ActiveWeapon = Weapons[index];
                return $"[JARVIS]: Switching to {ActiveWeapon.SystemName}.";
            }
            return "[ERROR]: Invalid weapon slot.";
        }
    }
}