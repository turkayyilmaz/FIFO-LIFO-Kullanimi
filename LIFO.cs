// LIFO Prensibi: Koleksiyona en son eklenen öğe, erişilen veya kaldırılan ilk öğedir.
// Temel Metotlar:
// Push(item): Stack'in en üstüne yeni bir öğe ekler.
// Pop(): Stack'in en üstündeki öğeyi kaldırır ve döndürür.
// Peek(): Stack'in en üstündeki öğeyi kaldırmadan döndürür.
// Count: Stack içindeki toplam öğe sayısını verir.

Stack<string> tabak = new();

tabak.Push("1. Tabak");
tabak.Push("2. Tabak");
tabak.Push("3. Tabak");

System.Console.WriteLine("En üstteki tabak : " + tabak.Peek());

while (tabak.Count > 0)
{
    string alinacakTabak = tabak.Pop();
    System.Console.WriteLine($"{alinacakTabak} alındı.");
}

System.Console.WriteLine("-------------------------------");

// ctrl + z simülasyonu, bir cümle oluşturma uygulaması, geriAl metodyla son kelimeyi sileceğiz.

string metin = "";
Stack<string> gecmis = new();

void Yaz(string ek)
{
    gecmis.Push(metin); // yeni eki eklemeden önce metni kaydediyoruz
    metin += ek;
    System.Console.WriteLine("Metin : " + metin);
}
void GeriAl()
{
    if (gecmis.Count is 0)
    {
        System.Console.WriteLine("Geri alınacak bir şey yok");
        Console.ReadKey();
    }
    metin = gecmis.Pop();
    System.Console.WriteLine("Geri alındı, metin : " + metin);
}
Yaz("Merhaba");
Yaz(" Ben");
Yaz(" Türkay");
Yaz(" Yılmaz");
Yaz(" Sizinle");
Yaz(" Selam");
GeriAl();
GeriAl();
System.Console.WriteLine("gecmis stack verileri");
foreach (var m in gecmis)
{
    System.Console.WriteLine(m);
}