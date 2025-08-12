using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

//KALITIM: Kodun tekrarını en aza indirir ve ortak özellikleri/metotları paylaşmak için sınıflar arasında bir ilişki kurulur.
//POLİMORFİZM:Bir nesnenin birden fazla biçimde davranabilme yeteneğidir.
//Kodun genişletilebilirliğini arttırır.
//Esneklik sağlar(örneğin, türev sınıfında nasıl davranacağını göstermesi gerekir).
//temel sınıftan türetilmiş sınıfa kalıtım yoluyla aktarılan fakat türetilmiş sınıfta farklı bir şekilde kullanılabilmesine izin verilen sınıf üyesidir

// Ana Sınıf
class Sekil
{
    public virtual void Ciz()
    {
        Console.WriteLine("Bir şekil çiziliyor.");
    }
}

// Türetilmiş Sınıflar
class Kare : Sekil
{
    public override void Ciz() //devre dışı bırakıyor
    {
        Console.WriteLine("Bir kare çiziliyor.");
    }
}

class Daire : Sekil
{
    public override void Ciz()
    {
        Console.WriteLine("Bir daire çiziliyor.");
    }
}
namespace polimorfizm
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Sekil sekil1 = new Kare(); // Polimorfik Davranış
            Sekil sekil2 = new Daire();

            sekil1.Ciz(); // "Bir kare çiziliyor."
            sekil2.Ciz(); // "Bir daire çiziliyor."

        }
    }
}
