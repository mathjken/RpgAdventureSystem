namespace HeroQuest
{
    public class IronMan
    {
        public string SuitModel { get; set; }
        public int ArmorIntegrity { get; set; }
        public Inventory SuitInventory { get; set; } // Tony now owns an Inventory

        public IronMan(string model, int integrity, SuitComponent startingWeapon)
        {
            SuitModel = model;
            ArmorIntegrity = integrity;
            SuitInventory = new Inventory(startingWeapon);
        }

        public void TakeDamage(int damage)
        {
            ArmorIntegrity -= damage;
            if (ArmorIntegrity < 0) ArmorIntegrity = 0;
        }

        public void Repair(int amount)
        {
            ArmorIntegrity += amount;
            if (ArmorIntegrity > 100) ArmorIntegrity = 100;
        }

        public bool IsAlive() => ArmorIntegrity > 0;
    }
}