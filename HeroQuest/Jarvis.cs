namespace HeroQuest
{
    public class Jarvis
    {
        //Javis facilitates the attack process for IronMan
        public string ConductAttack(IronMan suit, Villain target)
{
    if (!suit.IsAlive()) return "System offline.";
    
    // Access the active weapon through the inventory
    int damage = suit.SuitInventory.ActiveWeapon.DamageOutput;
    target.TakeDamage(damage);
    
    return $"{suit.SuitModel} fired {suit.SuitInventory.ActiveWeapon.SystemName} for {damage} damage!";
}

        //Jarvis counter attack process for Villain
        public string ProcessThreat(Villain attacker, IronMan suit)
        {
            suit.TakeDamage(attacker.AttackPower);
            return $"{attacker.Name} attacked! Armor integrity reduced by {attacker.AttackPower} points.";
        }
    }
}