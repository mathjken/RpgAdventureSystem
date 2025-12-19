namespace HeroQuest
{
    public class SuitComponent
    {
        public string SystemName { get; set; }
        public int DamageOutput { get; set; }

        public SuitComponent(string systemName, int damageOutput)
        {
            SystemName = systemName;
            DamageOutput = damageOutput;
        }
    }
}