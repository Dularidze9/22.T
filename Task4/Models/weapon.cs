using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp1.Models
{
    public class WeaponModel
    {
        public string Name { get; set; }
        public int Damage { get; set; }
        public int magazine { get; set; }

        public int BulletMagazine { get; set; }

        public WeaponModel(string name, int damage, int magazine)
        {
            Name = name;
            Damage = damage;
            this.magazine = magazine;
        }
        
        public void reload()
        {
            BulletMagazine = magazine;
        }


    }
}
