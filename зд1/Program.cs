using System;
namespace FactoryMethodExample
{
    public interface ICharacter
    {
        void Attack();
    }
    public class Mage : ICharacter
    {
        public void Attack() => Console.WriteLine("Маг выпускает огненный шар!");
    }
    public class Warrior : ICharacter
    {
        public void Attack() => Console.WriteLine("Воин наносит удар мечом!");
    }
    public class Archer : ICharacter
    {
        public void Attack() => Console.WriteLine("Лучник выпускает стрелу!");
    }
    public abstract class CharacterFactory
    {
        public abstract ICharacter CreateCharacter();
        public void RenderCharacter()
        {
            ICharacter character = CreateCharacter();
            Console.Write("Персонаж на арене: ");
            character.Attack();
        }
    }
    public class MageFactory : CharacterFactory
    {
        public override ICharacter CreateCharacter() => new Mage();
    }
    public class WarriorFactory : CharacterFactory
    {
        public override ICharacter CreateCharacter() => new Warrior();
    }
    public class ArcherFactory : CharacterFactory
    {
        public override ICharacter CreateCharacter() => new Archer();
    }
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("--- Создание персонажей через фабрики ---\n");
            CharacterFactory[] factories = new CharacterFactory[]
            {
                new WarriorFactory(),
                new MageFactory(),
                new ArcherFactory()
            };
            foreach (var factory in factories)
            {
                factory.RenderCharacter();
            }
            Console.ReadKey();
        }
    }
}
