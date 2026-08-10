using UnityEngine;
using UnityEngine.UI;

public class AyarlarMenusu : MonoBehaviour
{
    [Header("Menü Panelleri")]
    public GameObject acilirMenuPaneli;

    // ==========================================
    // YENÝ: RENK DEÐÝÞTÝRME SÝSTEMÝ
    // ==========================================
    [Header("Ana Buton Renk Ayarlarý")]
    public Image anaAyarlarButonuImaj;
    public Color kapaliRenk = Color.black; // Menü kapalýyken (Orijinal)
    public Color acikRenk = Color.white;   // Menü açýkken

    [Header("Buton Ýmajlarý (UI)")]
    public Image muzikButonuImaj;
    public Image sesButonuImaj;

    [Header("Açýk Durum Ýkonlarý")]
    public Sprite muzikAcikIkon;
    public Sprite sesAcikIkon;

    [Header("Kapalý Durum Ýkonlarý")]
    public Sprite muzikKapaliIkon;
    public Sprite sesKapaliIkon;

    private bool menuAcikMi = false;

    private void Start()
    {
        if (acilirMenuPaneli != null) acilirMenuPaneli.SetActive(false);

        // Oyun baþlarken ana butonun rengini SÝYAH (kapalý renk) yap
        if (anaAyarlarButonuImaj != null) anaAyarlarButonuImaj.color = kapaliRenk;

        IkonlariGuncelle();
    }

    public void MenuyuAcKapat()
    {
        menuAcikMi = !menuAcikMi;
        if (acilirMenuPaneli != null) acilirMenuPaneli.SetActive(menuAcikMi);

        // YENÝ: Menü açýldýysa Beyaz, kapandýysa Siyah yap
        if (anaAyarlarButonuImaj != null)
        {
            anaAyarlarButonuImaj.color = menuAcikMi ? acikRenk : kapaliRenk;
        }

        if (SesYoneticisi.Instance != null) SesYoneticisi.Instance.ButonSesiCal();
    }

    public void MuzikButonunaBasildi()
    {
        if (SesYoneticisi.Instance != null)
        {
            SesYoneticisi.Instance.MuzikTetikle();
            SesYoneticisi.Instance.ButonSesiCal();
            IkonlariGuncelle();
        }
    }

    public void SesButonunaBasildi()
    {
        if (SesYoneticisi.Instance != null)
        {
            SesYoneticisi.Instance.SesEfektiTetikle();
            SesYoneticisi.Instance.ButonSesiCal();
            IkonlariGuncelle();
        }
    }

    private void IkonlariGuncelle()
    {
        if (SesYoneticisi.Instance == null) return;

        if (muzikButonuImaj != null)
        {
            muzikButonuImaj.sprite = SesYoneticisi.Instance.MuzikAcikMi ? muzikAcikIkon : muzikKapaliIkon;
        }

        if (sesButonuImaj != null)
        {
            sesButonuImaj.sprite = SesYoneticisi.Instance.SesEfektiAcikMi ? sesAcikIkon : sesKapaliIkon;
        }
    }
}