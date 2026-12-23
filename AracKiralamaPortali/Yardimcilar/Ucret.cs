namespace AracKiralamaPortali.Yardimcilar;

// Kiralama ücreti hesabı. Ücret her zaman sunucuda hesaplanır; tarayıcıdan gelen tutara güvenilmez.
public static class Ucret
{
    // 10 Aralık alış, 13 Aralık iade -> 3 gün
    public static int GunSayisi(DateOnly baslangic, DateOnly bitis)
    {
        return bitis.DayNumber - baslangic.DayNumber;
    }

    public static decimal Toplam(decimal gunlukUcret, DateOnly baslangic, DateOnly bitis)
    {
        return gunlukUcret * GunSayisi(baslangic, bitis);
    }
}
