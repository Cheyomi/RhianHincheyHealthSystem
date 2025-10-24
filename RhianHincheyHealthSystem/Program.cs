using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;

namespace RhianHincheyHealthSystem
{
    internal class Program
    {
        static int health = 100;
        static string healthStatus;
        static int shield = 100;
        static int lives = 3;
        static int xp = 0;
        static int level = 1;
        static void Main(string[] args)
        {
            ResetGame();
            ShowHUD();
            TakeDamage(30);
            ShowHUD();
            Heal(15);
            ShowHUD();
            RegenerateShield(25);
            ShowHUD();

            TakeDamage(200);
            ShowHUD();

            Revive();
            ShowHUD();

            Revive();
            Revive();
            Revive();
            ShowHUD();

            ResetGame();
            ShowHUD();
            Heal(-20);
            RegenerateShield(-15);
            ShowHUD();

            IncreaseXP(50);
            ShowHUD();

            IncreaseXP(50);
            ShowHUD();
            IncreaseXP(200);
            ShowHUD();

            IncreaseXP(10000);
            ShowHUD();

            TakeDamage(-50);
            ShowHUD();

            ResetGame();
            TakeDamage(50);
            RegenerateShield(10);
            Heal(20);
            TakeDamage(120);
            Heal(50);
            ShowHUD();

            IncreaseXP(90);
            IncreaseXP(15);
            IncreaseXP(500);
            ShowHUD();

            Revive();
            ShowHUD();

        }

        static void ShowHUD()
        {
            Console.ReadKey();
            Console.WriteLine("Health: " + health + "% | Shield: " + shield + "% | Lives: " + lives);
            Console.WriteLine("Current XP: " + xp + " | Level: " + level);
            if (health <= 0)
            {
                Console.ForegroundColor = ConsoleColor.DarkRed;
                Console.WriteLine("You died!");
                xp = 0;
                Console.ForegroundColor = ConsoleColor.White;
            }
            else if (health <= 10)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("You are in imminent danger!");
                Console.ForegroundColor = ConsoleColor.White;
                
            }
            else if (health <= 50)
            {
                Console.ForegroundColor = ConsoleColor.DarkYellow;
                Console.WriteLine("You are badly hurt!");
                Console.ForegroundColor = ConsoleColor.White;
            }
            else if (health <= 75)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("You are hurt!");
                Console.ForegroundColor = ConsoleColor.White;
            }
            else if (health == 100)
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("You are healthy.");
                Console.ForegroundColor = ConsoleColor.White;
            }

            Console.ReadKey();
            Console.Clear();
        }

        static void TakeDamage(int damage)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("You took " + damage + " damage.");
            Console.ForegroundColor = ConsoleColor.White;

            if (damage < 0)
            {
                Console.WriteLine("Error: Damage cannot be negative.");
                return;
            }

            if (shield > 0)
            {
                if (damage <= shield)
                {
                    shield -= damage;
                }
                else
                {
                    int leftover = damage - shield;
                    shield = 0;

                    health -= leftover;

                    if (health < 0)
                    {
                        health = 0;
                    }
                }
            }



        }



        static void Heal(int hp)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("You healed " + hp + " health.");
            Console.ForegroundColor = ConsoleColor.White;

            if (hp < 0)
            {
                Console.WriteLine("Error: Healing cannot be negative.");
                return;
            }


            health += hp;

            if (health < 0)
            {
                health = 0;
            }

            if(health > 100)
            {
                health = 100;
            }
        }

        static void RegenerateShield(int hp)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("Regenerated " + hp + " shield.");
            Console.ForegroundColor = ConsoleColor.White;


            if (hp < 0)
            {
                Console.WriteLine("Error: Shield regeneration cannot be negative.");
                return;
            }

            shield += hp;

            if (shield > 100)
            {
                shield = 100;
            }

            if (shield < 0)
            {
                shield = 0;
            }
        }

        static void Revive()
        {
            Console.ForegroundColor= ConsoleColor.Green;
            Console.WriteLine("You have used a revive.");
            Console.ForegroundColor = ConsoleColor.White;

            if (lives <= 0)
            {
                Console.WriteLine("No lives remaining. You can't revive.");

                return;
            }

            health = 100;
            shield = 100;
            lives--;

        }
        
        static void IncreaseXP(int experience)
        {
            if (experience < 0)
            {
                Console.WriteLine("XP cannot be negative.");
                return;
            }

            xp += experience;
            Console.WriteLine("Gained " + experience + " xp!");
          

            while (xp >= level * 100)
            {
                xp -= level * 100;
                level++;
            }

        }

        static void ResetGame()
        {

            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.WriteLine("Press any key to begin.");
            Console.ForegroundColor = ConsoleColor.White;

            shield = 100;
            health = 100;
            lives = 3;

            xp = 0;
            level = 1;
        }


        static void UnitTestHealthSystem()
        {
            Debug.WriteLine("Unit testing Health System started...");

            // TakeDamage()

            // TakeDamage() - only shield
            shield = 100;
            health = 100;
            lives = 3;
            TakeDamage(10);
            Debug.Assert(shield == 90);
            Debug.Assert(health == 100);
            Debug.Assert(lives == 3);

            // TakeDamage() - shield and health
            shield = 10;
            health = 100;
            lives = 3;
            TakeDamage(50);
            Debug.Assert(shield == 0);
            Debug.Assert(health == 60);
            Debug.Assert(lives == 3);

            // TakeDamage() - only health
            shield = 0;
            health = 50;
            lives = 3;
            TakeDamage(10);
            Debug.Assert(shield == 0);
            Debug.Assert(health == 40);
            Debug.Assert(lives == 3);

            // TakeDamage() - health and lives
            shield = 0;
            health = 10;
            lives = 3;
            TakeDamage(25);
            Debug.Assert(shield == 0);
            Debug.Assert(health == 0);
            Debug.Assert(lives == 3);

            // TakeDamage() - shield, health, and lives
            shield = 5;
            health = 100;
            lives = 3;
            TakeDamage(110);
            Debug.Assert(shield == 0);
            Debug.Assert(health == 0);
            Debug.Assert(lives == 3);

            // TakeDamage() - negative input
            shield = 50;
            health = 50;
            lives = 3;
            TakeDamage(-10);
            Debug.Assert(shield == 50);
            Debug.Assert(health == 50);
            Debug.Assert(lives == 3);

            // Heal()

            // Heal() - normal
            shield = 0;
            health = 90;
            lives = 3;
            Heal(5);
            Debug.Assert(shield == 0);
            Debug.Assert(health == 95);
            Debug.Assert(lives == 3);

            // Heal() - already max health
            shield = 90;
            health = 100;
            lives = 3;
            Heal(5);
            Debug.Assert(shield == 90);
            Debug.Assert(health == 100);
            Debug.Assert(lives == 3);

            // Heal() - negative input
            shield = 50;
            health = 50;
            lives = 3;
            Heal(-10);
            Debug.Assert(shield == 50);
            Debug.Assert(health == 50);
            Debug.Assert(lives == 3);

            // RegenerateShield()

            // RegenerateShield() - normal
            shield = 50;
            health = 100;
            lives = 3;
            RegenerateShield(10);
            Debug.Assert(shield == 60);
            Debug.Assert(health == 100);
            Debug.Assert(lives == 3);

            // RegenerateShield() - already max shield
            shield = 100;
            health = 100;
            lives = 3;
            RegenerateShield(10);
            Debug.Assert(shield == 100);
            Debug.Assert(health == 100);
            Debug.Assert(lives == 3);

            // RegenerateShield() - negative input
            shield = 50;
            health = 50;
            lives = 3;
            RegenerateShield(-10);
            Debug.Assert(shield == 50);
            Debug.Assert(health == 50);
            Debug.Assert(lives == 3);

            // Revive()

            // Revive()
            shield = 0;
            health = 0;
            lives = 2;
            Revive();
            Debug.Assert(shield == 100);
            Debug.Assert(health == 100);
            Debug.Assert(lives == 1);

            Debug.WriteLine("Unit testing Health System completed.");
            Console.Clear();
        }

        static void UnitTestXPSystem()
        {
            Debug.WriteLine("Unit testing XP / Level Up System started...");

            // IncreaseXP()

            // IncreaseXP() - no level up; remain at level 1
            xp = 0;
            level = 1;
            IncreaseXP(10);
            Debug.Assert(xp == 10);
            Debug.Assert(level == 1);

            // IncreaseXP() - level up to level 2 (costs 100 xp)
            xp = 0;
            level = 1;
            IncreaseXP(105);
            Debug.Assert(xp == 5);
            Debug.Assert(level == 2);

            // IncreaseXP() - level up to level 3 (costs 200 xp)
            xp = 0;
            level = 2;
            IncreaseXP(210);
            Debug.Assert(xp == 10);
            Debug.Assert(level == 3);

            // IncreaseXP() - level up to level 4 (costs 300 xp)
            xp = 0;
            level = 3;
            IncreaseXP(315);
            Debug.Assert(xp == 15);
            Debug.Assert(level == 4);

            // IncreaseXP() - level up to level 5 (costs 400 xp)
            xp = 0;
            level = 4;
            IncreaseXP(499);
            Debug.Assert(xp == 99);
            Debug.Assert(level == 5);

            Debug.WriteLine("Unit testing XP / Level Up System completed.");
            Console.Clear();
        }
    }
}
