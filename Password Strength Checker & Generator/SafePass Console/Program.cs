//---------------Data----------------------------------
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks.Dataflow;

List<string> passlist = new List<string>();
string pasdata = "pasdata.txt";

if (File.Exists(pasdata))
{
    string[] paslar = File.ReadAllLines(pasdata);

    for (int i = 0; i < paslar.Length; i++)
    {
        passlist.Add(paslar[i]);
    }
}

//------------------Systems-----------------------------

Console.WriteLine("You are welcome to the Console application!");

void Test()
{
    Console.WriteLine("-----PasswordTest-----");
    Console.WriteLine("For the best password:");
    Console.WriteLine("1-Length: 8 \n2-Lower case letters: 2 \n3-Uppercase letters: 2 \n4-Numbers: 2 \n5-Special character: 2");
    Console.Write("Password: ");
    string pass = Console.ReadLine();
    double puan = 0;
    if (pass.Length >= 8)
    {
        puan += 2;
    }
    else if (pass.Length > 5)
    {
        puan += 1;
    }
    else if (pass.Length == 5)
    {
        puan += 0.5;
    }

    if (Regex.Matches(pass, @"^[a-z]").Count >=2)
    {
        puan += 1;
    }
    else if (Regex.IsMatch(pass, @"^[a-z]{1}$"))
    {
        puan += 0.5;
    }

    if (Regex.Matches(pass, @"^[A-Z]").Count >=2)
    {
        puan += 1;
    }
    else if (Regex.IsMatch(pass, @"^[A-Z]{1}$"))
    {
        puan += 0.5;
    }

    if (Regex.Matches(pass, @"^[0-9]").Count >=2)
    {
        puan += 2;
    }
    else if (Regex.IsMatch(pass, @"^[0-9]{1}$"))
    {
        puan += 1;
    }

    if (Regex.Matches(pass, @"[^a-zA-Z0-9]").Count >=2)
    {
        puan += 2;
    }
    else if (Regex.IsMatch(pass, @"[^a-zA-Z0-9]{1}$"))
    {
        puan += 1;
    }

    Console.WriteLine("Your Score:" + " " + puan);

    passlist.Add(pass + " " + "Score: " + puan);
    File.WriteAllLines(pasdata, passlist);

}

void creatpass()
{ 
    Console.WriteLine("--------Create Password---------");
    string kicikHerfler = "abcdefghijklmnopqrstuvwxyz";
    string boyukHerfler = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
    string reqemler = "0123456789";
    string xususiSimvollar = "!@#$%^&*()-_=+[]{};:,.<>?";

    Random random = new Random();

    StringBuilder pass = new StringBuilder();

    pass.Append(kicikHerfler[random.Next(kicikHerfler.Length)]);
    pass.Append(reqemler[random.Next(reqemler.Length)]);
    pass.Append(boyukHerfler[random.Next(boyukHerfler.Length)]);
    pass.Append(boyukHerfler[random.Next(boyukHerfler.Length)]);
    pass.Append(kicikHerfler[random.Next(kicikHerfler.Length)]);
    pass.Append(xususiSimvollar[random.Next(xususiSimvollar.Length)]);
    pass.Append(reqemler[random.Next(reqemler.Length)]);
    pass.Append(xususiSimvollar[random.Next(xususiSimvollar.Length)]);
    
    Console.WriteLine("Password Is Generated....");
    Console.WriteLine("Your Password: " + pass.ToString());

    passlist.Add(pass.ToString() + " " + "Auto Password");
    File.WriteAllLines(pasdata, passlist);
}

void history()
{
    Console.WriteLine("---------History--------");
    if (passlist.Count == 0)
    {
        Console.WriteLine("You have not created a password!");
    } else{
        for (int i = 0; i < passlist.Count; i++)
    {
        Console.WriteLine($"{i + 1}-{passlist[i]}");
    }
    }

}

//---------------------MENU----------------------------
do
{
    Console.WriteLine("--------Menu--------");
    Console.WriteLine("1-Password Strength Test \n2-Create Password \n3-Password History \n4-Exit");
    int id = 0;
    while (true)
    {
        Console.Write("ID: ");
       string input = Console.ReadLine();
        if (!int.TryParse(input, out id) || id < 1 || id > 4)
        {
            Console.WriteLine("Try Again");
        }
        else
        {
            break;
        }
    }
    if (id == 1)
    {
        Test();
    }
    else if (id == 2)
    {
        creatpass();
    }
    else if (id == 3)
    {
        history();
    }
    else if (id == 4)
    {
        break;
    }

} while (true);