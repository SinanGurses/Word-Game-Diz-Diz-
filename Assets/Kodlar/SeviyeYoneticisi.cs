using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using System.Linq;
using TMPro;

public class SeviyeYoneticisi : MonoBehaviour
{
    [Header("Otomatik Bölüm Ayarlarý")]
    public KelimeHavuzu havuz;
    public int mevcutSeviye = 1;

    [Header("Görsel Ayarlar")]
    public Image arkaPlanResmi;
    public List<Sprite> arkaPlanlar;

    [Header("Arayüz (UI)")]
    public TextMeshProUGUI bolumYazisi;

    [Header("Referanslar")]
    public TahtaYoneticisi tahta;
    public CarkYoneticisi cark;
    public GameObject kazandinPaneli;

    private List<string> sorulanAnaKelimeler = new List<string>();

    private string seviyeKayitAnahtari = "KalinanSeviye";
    private string kelimeHafizasiAnahtari = "SorulanKelimeler";

    void Start()
    {
        OyunuYukle();
        BolumUretVeYukle();
    }

    public void SonrakiBolumeGec()
    {
        // 1. ADIM: SAYAÇ MANTIÐI - Bölümü 1'er 1'er artýr.
        // Sadece mevcut seviye 999'dan küçükse artýr, 999'a gelince artmayý durdur.
        if (mevcutSeviye < 999)
        {
            mevcutSeviye++;
        }

        // 2. ADIM: GÝZLÝ DÖNGÜ (SONSUZ OYUN TAKTÝÐÝ)
        if (sorulanAnaKelimeler.Count >= 180)
        {
            sorulanAnaKelimeler.Clear();
            Debug.Log("Kelime hafýzasý gizlice sýfýrlandý, havuz baþa sardý!");
        }

        OyunuKaydet();
        BolumUretVeYukle();
    }

    public void OyunuKaydet()
    {
        PlayerPrefs.SetInt(seviyeKayitAnahtari, mevcutSeviye);
        string birlesikKelimeler = string.Join(",", sorulanAnaKelimeler);
        PlayerPrefs.SetString(kelimeHafizasiAnahtari, birlesikKelimeler);
        PlayerPrefs.Save();
        Debug.Log("Oyun Kaydedildi! Seviye: " + mevcutSeviye);
    }

    private void OyunuYukle()
    {
        mevcutSeviye = PlayerPrefs.GetInt(seviyeKayitAnahtari, 1);
        string kayitliKelimeler = PlayerPrefs.GetString(kelimeHafizasiAnahtari, "");
        if (!string.IsNullOrEmpty(kayitliKelimeler))
        {
            sorulanAnaKelimeler = kayitliKelimeler.Split(',').ToList();
        }
        else
        {
            sorulanAnaKelimeler = new List<string>();
        }
        Debug.Log("Oyun Yüklendi! Baþlanacak Seviye: " + mevcutSeviye);
    }

    public void KayitlariSifirla()
    {
        PlayerPrefs.DeleteKey(seviyeKayitAnahtari);
        PlayerPrefs.DeleteKey(kelimeHafizasiAnahtari);
        mevcutSeviye = 1;
        sorulanAnaKelimeler.Clear();
        BolumUretVeYukle();
        Debug.Log("Tüm kayýtlar sýfýrlandý!");
    }

    private void BolumUretVeYukle()
    {
        if (kazandinPaneli != null)
        {
            kazandinPaneli.GetComponent<PanelAnimasyonu>().PaneliGizle();
        }

        // =========================================================
        // EKRANDAKÝ YAZIYI GÜNCELLE
        // =========================================================
        if (bolumYazisi != null)
        {
            bolumYazisi.text = "BÖLÜM " + mevcutSeviye;
        }

        if (arkaPlanlar.Count > 0 && arkaPlanResmi != null)
        {
            int resimIndeksi = (mevcutSeviye - 1) % arkaPlanlar.Count;
            arkaPlanResmi.sprite = arkaPlanlar[resimIndeksi];
        }

        int harfUzunlugu = 4;
        int kelimeSayisi = 3;

        if (mevcutSeviye > 30) { harfUzunlugu = 5; kelimeSayisi = 4; }
        if (mevcutSeviye > 120) { harfUzunlugu = 6; kelimeSayisi = 5; }
        if (mevcutSeviye > 170) { kelimeSayisi = 6; }

        BolumVerisi yeniLvl = ScriptableObject.CreateInstance<BolumVerisi>();
        yeniLvl.yerlesimPlani = new List<KelimeYerlesimi>();

        string anaKelime = "";
        List<string> kelimeler = new List<string>();
        int denemeSayisi = 0;

        do
        {
            anaKelime = havuz.RastgeleAnaKelimeGetir(harfUzunlugu);
            kelimeler = havuz.AltKelimeleriBul(anaKelime, kelimeSayisi);
            denemeSayisi++;
        }
        while ((sorulanAnaKelimeler.Contains(anaKelime) || kelimeler.Count < kelimeSayisi) && denemeSayisi < 200);

        if (kelimeler.Count < kelimeSayisi)
        {
            Debug.LogWarning($"DÝKKAT! '{anaKelime}' kelimesi için havuzda yeterli alt kelime yok! Ýstenen: {kelimeSayisi}, Bulunan: {kelimeler.Count}.");
        }

        sorulanAnaKelimeler.Add(anaKelime);
        yeniLvl.harfler = anaKelime;

        Dictionary<Vector2, char> tahtaHafizasi = new Dictionary<Vector2, char>();
        kelimeler.Sort((a, b) => b.Length.CompareTo(a.Length));

        foreach (string kelime in kelimeler)
        {
            if (yeniLvl.yerlesimPlani.Count == 0)
            {
                KelimeYaz(kelime, 0, 0, false, yeniLvl.yerlesimPlani, tahtaHafizasi);
            }
            else
            {
                bool yerlestiMi = false;
                int mevcutPlanSayisi = yeniLvl.yerlesimPlani.Count;

                for (int p = 0; p < mevcutPlanSayisi; p++)
                {
                    if (yerlestiMi) break;
                    KelimeYerlesimi yerlesim = yeniLvl.yerlesimPlani[p];

                    for (int i = 0; i < yerlesim.kelime.Length; i++)
                    {
                        for (int j = 0; j < kelime.Length; j++)
                        {
                            if (yerlesim.kelime[i] == kelime[j])
                            {
                                bool dikeyMi = !yerlesim.dikeyMi;
                                int yeniX = yerlesim.dikeyMi ? yerlesim.baslangicX - j : yerlesim.baslangicX + i;
                                int yeniY = yerlesim.dikeyMi ? yerlesim.baslangicY - i : yerlesim.baslangicY + j;

                                if (CakismaYok(kelime, yeniX, yeniY, dikeyMi, tahtaHafizasi))
                                {
                                    KelimeYaz(kelime, yeniX, yeniY, dikeyMi, yeniLvl.yerlesimPlani, tahtaHafizasi);
                                    yerlestiMi = true;
                                    break;
                                }
                            }
                        }
                        if (yerlestiMi) break;
                    }
                }
            }
        }

        tahta.gecerliBolum = yeniLvl;
        cark.gecerliBolum = yeniLvl;

        tahta.TahtayiOlustur();
        cark.HarfleriDiz();
    }

    private void KelimeYaz(string kelime, int x, int y, bool dikey, List<KelimeYerlesimi> plan, Dictionary<Vector2, char> tahta)
    {
        KelimeYerlesimi k = new KelimeYerlesimi { kelime = kelime, baslangicX = x, baslangicY = y, dikeyMi = dikey };
        plan.Add(k);

        for (int i = 0; i < kelime.Length; i++)
        {
            int harfX = dikey ? x : x + i;
            int harfY = dikey ? y - i : y;
            tahta[new Vector2(harfX, harfY)] = kelime[i];
        }
    }

    private bool CakismaYok(string kelime, int basX, int basY, bool dikey, Dictionary<Vector2, char> tahta)
    {
        int ortakHarfSayisi = 0;
        for (int i = 0; i < kelime.Length; i++)
        {
            int x = dikey ? basX : basX + i;
            int y = dikey ? basY - i : basY;
            Vector2 poz = new Vector2(x, y);

            if (tahta.ContainsKey(poz))
            {
                if (tahta[poz] != kelime[i]) return false;
                ortakHarfSayisi++;
            }
            else
            {
                if (dikey)
                {
                    if (tahta.ContainsKey(new Vector2(x - 1, y))) return false;
                    if (tahta.ContainsKey(new Vector2(x + 1, y))) return false;
                }
                else
                {
                    if (tahta.ContainsKey(new Vector2(x, y + 1))) return false;
                    if (tahta.ContainsKey(new Vector2(x, y - 1))) return false;
                }
            }
        }

        Vector2 oncesi = dikey ? new Vector2(basX, basY + 1) : new Vector2(basX - 1, basY);
        if (tahta.ContainsKey(oncesi)) return false;

        Vector2 sonrasi = dikey ? new Vector2(basX, basY - kelime.Length) : new Vector2(basX + kelime.Length, basY);
        if (tahta.ContainsKey(sonrasi)) return false;

        if (ortakHarfSayisi > 1) return false;

        return true;
    }
}