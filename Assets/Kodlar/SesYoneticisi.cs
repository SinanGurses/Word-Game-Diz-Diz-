using UnityEngine;

public class SesYoneticisi : MonoBehaviour
{
    public static SesYoneticisi Instance;

    [Header("Baðlantýlar")]
    public AudioSource sesKaynagi;     // Mevcut: Ses efektleri için
    public AudioSource muzikKaynagi;   // YENÝ: Arka plan müziði için

    [Header("Senin Mevcut Seslerin")]
    public AudioClip harfSecmeSesi;
    public AudioClip dogruKelimeSesi;
    public AudioClip yanlisKelimeSesi;

    [Header("Yeni Eklenecek Sesler")]
    public AudioClip harfYerlesmeSesi;
    public AudioClip butonTiklamaSesi;

    // --- NOTA DEÐÝÞÝMÝ (PITCH KOMBO) ÝÇÝN HAFIZA ---
    private int harfSayaci = 0;
    private float sonHarfZamani = 0f;

    // --- AYARLAR HAFIZASI ---
    public bool MuzikAcikMi { get; private set; } = true;
    public bool SesEfektiAcikMi { get; private set; } = true;

    private void Awake()
    {
        if (Instance == null) Instance = this;

        // Oyuncu daha önce ayarlarla oynadýysa onu hatýrla (Yoksa 1 yani AÇIK kabul et)
        MuzikAcikMi = PlayerPrefs.GetInt("Ayarlar_Muzik", 1) == 1;
        SesEfektiAcikMi = PlayerPrefs.GetInt("Ayarlar_Ses", 1) == 1;
    }

    private void Start()
    {
        // Oyun baþlarken kayýtlý ayarlara göre kanallarý sustur veya aç
        MuzikGuncelle();
        SesEfektiGuncelle();
    }

    // ==========================================
    // YENÝ: AÇ/KAPAT ÞALTERLERÝ
    // ==========================================
    public void MuzikTetikle()
    {
        MuzikAcikMi = !MuzikAcikMi;
        PlayerPrefs.SetInt("Ayarlar_Muzik", MuzikAcikMi ? 1 : 0);
        MuzikGuncelle();
    }

    public void SesEfektiTetikle()
    {
        SesEfektiAcikMi = !SesEfektiAcikMi;
        PlayerPrefs.SetInt("Ayarlar_Ses", SesEfektiAcikMi ? 1 : 0);
        SesEfektiGuncelle();
    }

    private void MuzikGuncelle()
    {
        if (muzikKaynagi != null) muzikKaynagi.mute = !MuzikAcikMi;
    }

    private void SesEfektiGuncelle()
    {
        if (sesKaynagi != null) sesKaynagi.mute = !SesEfektiAcikMi;
    }

    // ==========================================
    // HARF SEÇME: GÝDEREK ÝNCELEN SES (KOMBO)
    // ==========================================
    public void HarfSecmeSesiCal()
    {
        if (Time.time - sonHarfZamani > 1f) harfSayaci = 0;

        if (sesKaynagi != null && SesEfektiAcikMi)
        {
            sesKaynagi.pitch = 1f + (harfSayaci * 0.1f);
            if (harfSecmeSesi != null) sesKaynagi.PlayOneShot(harfSecmeSesi);
        }

        harfSayaci++;
        sonHarfZamani = Time.time;
    }
    public void HarfSesiCal() { HarfSecmeSesiCal(); }

    // ==========================================
    // DOÐRU / YANLIÞ / BUTON SESLERÝ
    // ==========================================
    public void DogruKelimeSesiCal()
    {
        SesiNormaleDondur();
        Cal(dogruKelimeSesi);
    }
    public void DogruSesiCal() { DogruKelimeSesiCal(); }

    public void YanlisKelimeSesiCal()
    {
        SesiNormaleDondur();
        Cal(yanlisKelimeSesi);
    }
    public void YanlisSesiCal() { YanlisKelimeSesiCal(); }

    public void ButonSesiCal()
    {
        SesiNormaleDondur();
        Cal(butonTiklamaSesi);
    }

    public void HarfYerlesmeSesiCal()
    {
        if (harfYerlesmeSesi != null && sesKaynagi != null && SesEfektiAcikMi)
        {
            sesKaynagi.pitch = Random.Range(0.9f, 1.15f);
            sesKaynagi.PlayOneShot(harfYerlesmeSesi, 0.8f);
        }
    }

    private void Cal(AudioClip klip)
    {
        if (klip != null && sesKaynagi != null && SesEfektiAcikMi)
        {
            sesKaynagi.PlayOneShot(klip);
        }
    }

    private void SesiNormaleDondur()
    {
        if (sesKaynagi != null) sesKaynagi.pitch = 1f;
        harfSayaci = 0;
    }
}