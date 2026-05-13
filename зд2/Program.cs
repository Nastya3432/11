using System;
namespace DecoratorExample
{
    public interface IWeapon
    {
        string GetDescription();
        int GetDamage();
    }
    public class BasicWeapon : IWeapon
    {
        public string GetDescription() => "Базовый меч";
        public int GetDamage() => 10;
    }
    public abstract class WeaponDecorator : IWeapon
    {
        protected IWeapon _decoratedWeapon;
        public WeaponDecorator(IWeapon weapon)
        {
            _decoratedWeapon = weapon;
        }
        public virtual string GetDescription() => _decoratedWeapon.GetDescription();
        public virtual int GetDamage() => _decoratedWeapon.GetDamage();
    }
    public class FireEnhancementDecorator : WeaponDecorator
    {
        public FireEnhancementDecorator(IWeapon weapon) : base(weapon) { }

        public override string GetDescription() => base.GetDescription() + ", с огненной атакой";
        public override int GetDamage() => base.GetDamage() + 15;
    }
    public class IceEnhancementDecorator : WeaponDecorator
    {
        public IceEnhancementDecorator(IWeapon weapon) : base(weapon) { }
        public override string GetDescription() => base.GetDescription() + ", с ледяным эффектом";
        public override int GetDamage() => base.GetDamage() + 10;
    }
    public class CriticalHitDecorator : WeaponDecorator
    {
        public CriticalHitDecorator(IWeapon weapon) : base(weapon) { }

        public override string GetDescription() => base.GetDescription() + ", с шансом критического удара";
        public override int GetDamage() => (int)(base.GetDamage() * 1.5); 
    }
    class Program
    {
        static void Main(string[] args)
        {
            IWeapon myWeapon = new BasicWeapon();
            Console.WriteLine($"Создано: {myWeapon.GetDescription()} (Урон: {myWeapon.GetDamage()})");
            myWeapon = new FireEnhancementDecorator(myWeapon);
            Console.WriteLine($"Улучшение 1: {myWeapon.GetDescription()} (Урон: {myWeapon.GetDamage()})");
            myWeapon = new IceEnhancementDecorator(myWeapon);
            Console.WriteLine($"Улучшение 2: {myWeapon.GetDescription()} (Урон: {myWeapon.GetDamage()})");
            myWeapon = new CriticalHitDecorator(myWeapon);
            Console.WriteLine($"Финальное: {myWeapon.GetDescription()} (Урон: {myWeapon.GetDamage()})");
            Console.WriteLine("\nНажмите любую клавишу для выхода...");
            Console.ReadKey();
        }
    }
}
