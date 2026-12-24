using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp1.Models
{
    public class PlayerModel
    {
        public string Name { get; set; }
        public int Health { get; set; }
        public WeaponModel Weapon { get; set; }

        public void shoot(PlayerModel enemy)
        {
            if (Weapon.BulletMagazine == 0)
            {
                Weapon.reload();
                enemy.Health -= Weapon.Damage;
                Weapon.BulletMagazine--;
            }
            else
            {
                Console.WriteLine("No bullets left! Reload your weapon.");
            }

            Console.WriteLine($"{Name} shot {enemy.Name} with {Weapon.Name}. {enemy.Name}'s health is now {enemy.Health}.");
        }


    }

    
}
