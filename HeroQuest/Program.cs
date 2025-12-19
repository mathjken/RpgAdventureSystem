using HeroQuest;

namespace HeroQuest
{
    class Program
    {
        static void Main(string[] args)
        {
            // 1. Initialize our Objects
            SuitComponent repulsors = new SuitComponent("Repulsor Rays", 25);
            SuitComponent missiles = new SuitComponent("Micro-Missiles", 50);

            IronMan tony = new IronMan("Mark XLVI", 100, repulsors);
            tony.SuitInventory.AddWeapon(missiles); 
            
            Villain whiplash = new Villain("Whiplash", 80, 15);
            Jarvis jarvis = new Jarvis();

            // 2. Intro Screen
            Console.Clear();
            Console.WriteLine("==============================================");
            Console.WriteLine("        STARK INDUSTRIES - COMBAT OS          ");
            Console.WriteLine("==============================================");
            Console.WriteLine($"[SYSTEM]: Target Locked: {whiplash.Name}");
            Console.WriteLine($"[SYSTEM]: Suit {tony.SuitModel} is now ACTIVE.");
            Console.WriteLine("==============================================\n");

            // 3. Interactive Battle Loop
            while (tony.IsAlive() && whiplash.IsAlive())
            {
                Console.WriteLine("\n--- JARVIS: Awaiting your command, sir ---");
                Console.WriteLine($"Current Weapon: {tony.SuitInventory.ActiveWeapon.SystemName}");
                Console.WriteLine("1. Engage Weapon Systems (Attack)");
                Console.WriteLine("2. Switch Weapon (Repulsors/Missiles)");
                Console.WriteLine("3. Reroute Power (Repair Armor +20%)");
                Console.WriteLine("4. Tactical Scan (Enemy Stats)");
                Console.WriteLine("5. Emergency Eject (Quit Game)");
                Console.Write("Selection: ");
                
                string choice = Console.ReadLine()!;

                if (choice == "1")
                {
                    Console.WriteLine("\n[IRON MAN]: Firing...");
                    Console.WriteLine(jarvis.ConductAttack(tony, whiplash));
                }
                else if (choice == "2")
                {
                    Console.WriteLine("\n[1] Repulsor Rays | [2] Micro-Missiles");
                    Console.Write("Choose Slot: ");
                    string slot = Console.ReadLine()!;
                    int index = (slot == "2") ? 1 : 0;
                    Console.WriteLine(tony.SuitInventory.EquipWeapon(index));
                    continue; // Switching weapons doesn't end the turn!
                }
                else if (choice == "3")
                {
                    tony.Repair(20);
                    Console.WriteLine("\n[JARVIS]: Armor plates integrity restored.");
                }
                else if (choice == "4")
                {
                    Console.WriteLine($"\n[JARVIS]: {whiplash.Name} Health: {whiplash.Health} HP");
                    continue; 
                }

                else if (choice == "5")
{
                Console.WriteLine("\n[IRON MAN]: I'm getting out of here!");
                tony.TakeDamage(999); // This forces the "IsAlive" check to fail
                break; // This jumps out of the while loop to the Conclusion screen
                }

                else
                {
                    Console.WriteLine("\n[ERROR]: Invalid input.");
                    continue;
                }

                // 4. Villain's Turn (Counter-Attack)
                if (whiplash.IsAlive())
                {
                    Console.WriteLine("\n[WARNING]: Incoming projectile detected!");
                    System.Threading.Thread.Sleep(1000); 
                    Console.WriteLine(jarvis.ProcessThreat(whiplash, tony));
                }

                // 5. Turn Summary
                Console.WriteLine("\n----------------------------------------------");
                Console.WriteLine($"ARMOR INTEGRITY: {tony.ArmorIntegrity}% | ENEMY HEALTH: {whiplash.Health} HP");
                Console.WriteLine("----------------------------------------------");
            }

            // 6. Conclusion
            Console.WriteLine("\n==============================================");
            if (tony.IsAlive())
            {
                Console.WriteLine("   VICTORY: The threat has been neutralized.  ");
                Console.WriteLine("   Jarvis: 'Shall I order some shawarma, sir?'");
            }
            else
            {
                Console.WriteLine("   CRITICAL FAILURE: Suit destroyed.          ");
                Console.WriteLine("   Jarvis: 'Emergency protocols engaged...'   ");
            }
            Console.WriteLine("==============================================");

            // 7. Exit Prompt
            Console.WriteLine("\n[SYSTEM]: Combat log complete.");
            Console.WriteLine("Press any key to exit the Stark OS...");
            
            // This line keeps the window open until the user presses a key
            Console.ReadKey(); 
        }
    }
}