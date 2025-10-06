using System;

namespace Abstract__Factory_1
{
    class Program
    {
        static void Main(string[] args)
        {
            Hero elf = new Hero(new ElfFactory());
            elf.Hit();
            elf.Run();
            elf.Cloth();
            Console.WriteLine("");
            Hero voin = new Hero(new VoinFactory());
            voin.Hit();
            voin.Run();
            voin.Cloth();
            Console.ReadLine();
        }
    }

    // клиент - сам супергерой
    class Hero
    {
        private Weapon weapon;
        private Movement movement;
        private Cloth cloth;
        public Hero(HeroFactory factory)
        {
            weapon = factory.CreateWeapon();
            movement = factory.CreateMovement();
            cloth = factory.CreateCloth();

        }
        public void Run()
        {
            movement.Move();
        }
        public void Hit()
        {
            weapon.Hit();
        }

        public void Cloth()
        {
            cloth.PutOn();
        }
    }
    // класс абстрактной фабрики
    abstract class HeroFactory
    {
        public abstract Movement CreateMovement();
        public abstract Weapon CreateWeapon();
        public abstract Cloth CreateCloth();
    }

    // Фабрика создания летящего героя с арбалетом и футболкой
    class ElfFactory : HeroFactory
    {
        public override Movement CreateMovement()
        {
            return new FlyMovement();
        }
        public override Weapon CreateWeapon()
        {
            return new Arbalet();
        }
        public override Cloth CreateCloth()
        {
            return new TShirt();
        }
    }
    // Фабрика создания бегущего героя с мечом и штанами
    class VoinFactory : HeroFactory
    {
        public override Movement CreateMovement()
        {
            return new RunMovement();
        }

        public override Weapon CreateWeapon()
        {
            return new Sword();
        }
        public override Cloth CreateCloth()
        {
            return new Pants();
        }

    }

    //абстрактный класс - одежда
    abstract class Cloth
    {
        public abstract void PutOn();
    }
    // класс футболка
    class TShirt : Cloth
    {
        public override void PutOn()
        {
            Console.WriteLine("Надеваем футболку");
        }
    }

    // класс штаны
    class Pants : Cloth
    {
        public override void PutOn()
        {
            Console.WriteLine("Надеваем штаны");
        }
    }
    //абстрактный класс - оружие
    abstract class Weapon
    {
        public abstract void Hit();
    }
    // класс арбалет
    class Arbalet : Weapon
    {
        public override void Hit()
        {
            Console.WriteLine("Стреляем из арбалета");
        }
    }

    // класс меч
    class Sword : Weapon
    {
        public override void Hit()
        {
            Console.WriteLine("Бьем мечом");
        }
    }
    // абстрактный класс движение
    abstract class Movement
    {
        public abstract void Move();
    }

    // движение полета
    class FlyMovement : Movement
    {
        public override void Move()
        {
            Console.WriteLine("Летим");
        }
    }
    // движение - бег
    class RunMovement : Movement
    {
        public override void Move()
        {
            Console.WriteLine("Бежим");
        }
    }
}
