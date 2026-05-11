using System;

class Yigin
{
    private int[] dizi;
    private int enUst;
    private int kapasite;

    public Yigin(int boyut)
    {
        kapasite = boyut;
        dizi = new int[kapasite];
        enUst = -1;
    }

    
    public void Push(int veri)
    {
        
        if (enUst == kapasite - 1)
        {
            Console.WriteLine("Hata: Yığın Dolu (Stack Overflow)!");
        }
        else
        {
            enUst++; 
            dizi[enUst] = veri;
            Console.WriteLine(veri + " eklendi.");
        }
    }

    
    public int Pop()
    {
        
        if (enUst == -1)
        {
            Console.WriteLine("Hata: Yığın Boş (Stack Underflow)!");
            return -1; 
        }
        else
        {
            int silinen = dizi[enUst];
            enUst--; 
            return silinen;
        }
    }

   
    public int Peek()
    {

        if (enUst == -1)
        {
            Console.WriteLine("Hata: Yığın Boş!");
            return -1;
        }
        else
        {
            return dizi[enUst];
        }
    }
}

class Program
{
    static void Main()
    {
        Yigin nesne = new Yigin(5);
        nesne.Push(10);
        nesne.Push(20);
        Console.WriteLine("En üstteki eleman (Peek): " + nesne.Peek());
        Console.WriteLine("Çıkarılan eleman (Pop): " + nesne.Pop());
        Console.WriteLine("şimdi en üstteki eleman: " + nesne.Peek());
    }
}