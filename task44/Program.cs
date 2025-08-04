//"1-vazifa. Aqlli robot (switch expressions + ternary operator)

//Bu vazifada siz robotga buyruq berasiz. U esa shu buyruqni bajaradi. Agar buyruq notoʻgʻri boʻlsa, robot xato xabarini 
//chiqaradi.

////Qadamlar
//Foydalanuvchidan buyruq kiritishini soʻrang (“yur”, “tushun”, “sakra”, “oʻgiril”).

//Switch expression yordamida robot harakatini aniqlang.



//Notoʻgʻri kiritilgan mahsulot uchun default holatidan foydalaning."


namespace ConsoleApp20
{
    internal class Program
    {
        static void Main(string[] args)
        {

            Console.Write("Robotga buyruq bering!(“yur”, “tushun”, “sakra”, “oʻgiril”):");

            string buyruq = Console.ReadLine();

            switch (buyruq)

            {
                case "yur":
                    Console.WriteLine("Robot Yuguryapti!");
                    break;


                case "tushun":

                    Console.WriteLine("Robot Tushunyapti!");
                    break;

                case "sakra":

                    Console.WriteLine("Robot Sakrayapri!");

                    break;
                case "o'giril":
                    Console.WriteLine("Robot O'girilyapti!");

                    break;

                default:
                    Console.WriteLine("Notugri Buyruq!");
                    break;
            }

        }
    }
}



//"2-vazifa. Sehrli doʻkon (switch-case)

//Foydalanuvchi doʻkondan mahsulot tanlaydi va dastur uning narxini koʻrsatadi. Agar mahsulot mavjud boʻlmasa,
//“Bu mahsulot yoʻq” degan xabar chiqaradi.

//Qadamlar





//Foydalanuvchidan mahsulot nomini kiritishni soʻrang (“olma”, “banan”, “anor”, “gilos”).



//If, else mantiqiy shartlaridan foydalaning.



//Notoʻgʻri kiritilgan mahsulot uchun else holatini ishlating."
namespace ConsoleApp20
{
    internal class Program
    {
        static void Main(string[] args)
        {

            Console.Write("Maxsulot nomini kiriting!(“olma”, “banan”, “anor”, “gilos”):");

            string maxsulot = Console.ReadLine();

            if (maxsulot == "olma")

            {

                Console.WriteLine("5000 so'm");
            }

            else if (maxsulot == "banan")
            {
                Console.WriteLine("7000 so'm");
            }

            else if (maxsulot == "anor")
            {
                Console.WriteLine("17000 so'm");
            }

            else if (maxsulot == "gilos")
            {
                Console.WriteLine("2000 so'm");
            }
            else
            {
                Console.WriteLine("Kechirasiz, bu maxsulot yoq");
            }
        }
    }
}


//"3-vazifa. Trafik yoritgich (ternary operator + logical AND(&&)/OR(||)

//Bu vazifada siz trafik yoritgichning ranglariga qarab harakat qilasiz. Qoʻshimcha qoida: agar ketma-ket 2 marta “yashil” 
//kiritilsa, maxsus xabar chiqariladi.

//Qadamlar





//Foydalanuvchidan rang kiritishni soʻrang (“qizil”, “sariq”, “yashil”).



//Asosiy shartlar uchun ternar operator ishlating.



//Ketma-ket “yashil” uchun mantiqiy AND (&&) ishlating.

//Namuna"

namespace ConsoleApp20
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int n = 10;

            for (int i = 0; i < n; i++)
            {
                Console.Write("Rang kiriting:(qizil,sariq,yashil)");

                string rang = Console.ReadLine();

                if (rang == "yashil")
                {

                    Console.WriteLine("yuring");

                    Console.Write("Rang kiriting:(qizil,sariq,yashil)");
                    string rang2 = Console.ReadLine();

                    if (rang == "yashil" && rang2 == "yashil")
                    {
                        Console.WriteLine("tez yurmayman!");
                    }
                }
                else if (rang == "sariq")
                {
                    Console.WriteLine("tuxtang!");
                }
                else if (rang == "qizil")
                {
                    Console.WriteLine("Diqqat, Kuting!");

                }
                else
                {
                    Console.WriteLine("Nomalum rang!");

                }
            }
        }
    }
}
