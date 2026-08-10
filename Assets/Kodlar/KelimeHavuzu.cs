using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "YeniKelimeHavuzu", menuName = "KelimeOyunu/Kelime Havuzu")]
public class KelimeHavuzu : ScriptableObject
{
    [Header("Tüm Kelimeler")]
    public List<string> ucHarfliKelimeler;
    public List<string> dortHarfliKelimeler;
    public List<string> besHarfliKelimeler;
    public List<string> altiHarfliKelimeler;

    public string RastgeleAnaKelimeGetir(int harfSayisi)
    {
        List<string> liste = harfSayisi == 3 ? ucHarfliKelimeler :
                             harfSayisi == 4 ? dortHarfliKelimeler :
                             harfSayisi == 5 ? besHarfliKelimeler : altiHarfliKelimeler;

        if (liste != null && liste.Count > 0)
            return liste[Random.Range(0, liste.Count)];

        if (dortHarfliKelimeler != null && dortHarfliKelimeler.Count > 0)
            return dortHarfliKelimeler[Random.Range(0, dortHarfliKelimeler.Count)];

        return "HATA";
    }

    public List<string> AltKelimeleriBul(string anaKelime, int kacTane)
    {
        List<string> bulunanlar = new List<string>();
        // Önemli: Ana kelimeyi her zaman listenin baþýna ekliyoruz
        bulunanlar.Add(anaKelime.ToUpper());

        List<string> tumHavuz = new List<string>();
        if (ucHarfliKelimeler != null) tumHavuz.AddRange(ucHarfliKelimeler);
        if (dortHarfliKelimeler != null) tumHavuz.AddRange(dortHarfliKelimeler);
        if (besHarfliKelimeler != null) tumHavuz.AddRange(besHarfliKelimeler);
        // HATA BURADAYDI: 6 harfli kelimeler havuza eklenmemiþti
        if (altiHarfliKelimeler != null) tumHavuz.AddRange(altiHarfliKelimeler);

        // Listeyi karýþtýr (Fisher-Yates Shuffle)
        for (int i = tumHavuz.Count - 1; i > 0; i--)
        {
            int rastgeleIndeks = Random.Range(0, i + 1);
            string gecici = tumHavuz[i];
            tumHavuz[i] = tumHavuz[rastgeleIndeks];
            tumHavuz[rastgeleIndeks] = gecici;
        }

        for (int i = 0; i < tumHavuz.Count; i++)
        {
            string kelime = tumHavuz[i].ToUpper();
            string anaKelimeBuyuk = anaKelime.ToUpper();

            // Kendiyle ayný olmayan, daha önce eklenmemiþ ve harfleri uyan kelimeleri seç
            if (kelime != anaKelimeBuyuk && !bulunanlar.Contains(kelime) && HarflerUyusuyorMu(anaKelimeBuyuk, kelime))
            {
                bulunanlar.Add(kelime);
                if (bulunanlar.Count >= kacTane) break;
            }
        }
        return bulunanlar;
    }

    private bool HarflerUyusuyorMu(string kaynak, string hedef)
    {
        // Eðer hedef kelime kaynak kelimeden uzunsa zaten uyuþamaz
        if (hedef.Length > kaynak.Length) return false;

        List<char> kaynakHarfler = new List<char>(kaynak.ToCharArray());
        foreach (char harf in hedef)
        {
            if (kaynakHarfler.Contains(harf))
                kaynakHarfler.Remove(harf);
            else
                return false;
        }
        return true;
    }
}