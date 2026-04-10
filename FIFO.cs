// FIFO first in first out örnekleri
// İşlem sırası önceliği olan durumlar için kullanılır.
// Temel Queue Metotları
// Enqueue(T item): Kuyruğun sonuna bir eleman ekler.
// Dequeue(): Kuyruğun başındaki elemanı döndürür ve kuyruktan çıkarır. Kuyruk boşsa InvalidOperationException hatası verir.
// Peek(): Kuyruğun başındaki elemanı silmeden döndürür.
// Clear(): Kuyruktaki tüm elemanları temizler.
// Contains(T item): Kuyrukta belirli bir elemanın olup olmadığını kontrol eder.
// ToArray(): Kuyruktaki elemanları yeni bir diziye (array) kopyalar.
// Count: Kuyruktaki eleman sayısını döndüren özelliktir (metot değil, property).

// uygulanış şekli: kasa simülasyonu

Queue<string> kasa = new Queue<string>();

// Müşteriler sıraya giriyor
kasa.Enqueue("Ali");
kasa.Enqueue("Ayşe");
kasa.Enqueue("Mehmet");

Console.WriteLine("Sıradaki: " + kasa.Peek()); // İlk kişiyi göster, çıkarma

while (kasa.Count > 0)
{
    string musteri = kasa.Dequeue(); // İlk giren çıkar
    Console.WriteLine(musteri + " kasadan geçti.");
}

System.Console.WriteLine("--------------------------------------------------");


// bir mesaj gönderme uygulaması
System.Console.WriteLine("Sisteme kaç adet mesaj göndereceksiniz ?");
int sayi = Convert.ToInt32(Console.ReadLine());
int baslangic = 0;
string message;
Queue<string> messages = new();
while (baslangic < sayi)
{
    System.Console.WriteLine("Lütfen göndermek istediğiniz mesajı giriniz\n\nMesaj :");
    message = Console.ReadLine();
    messages.Enqueue(message);
    baslangic++;
}
System.Console.WriteLine("--------------------------------------------------");
System.Console.WriteLine("Gönderilecek mesajlar");
foreach (var msg in messages)
{
    System.Console.WriteLine("- " + msg);
}
System.Console.WriteLine("Mesajlar gönderilsin mi? e/H :");
string resp = Console.ReadLine();
switch (resp.ToLower())
{
    case "e":
        do
        {
            System.Console.WriteLine("Mesaj gönderildi ve taslaktan silindi :" + messages.Dequeue());
        } while (messages.Count != 0);
        System.Console.WriteLine($"Taslakta gönderilmeyi bekelyen mesaj sayısı {messages.Count}");
        break;
    case "h":
        System.Console.WriteLine($"Taslakta gönderilmeyi bekelyen mesaj sayısı {messages.Count}");    
        break;
    default:
        System.Console.WriteLine("Hatalı komut.");
        break;
}