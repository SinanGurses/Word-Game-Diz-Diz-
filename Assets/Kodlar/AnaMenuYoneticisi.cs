using UnityEngine;
using UnityEngine.SceneManagement; // Sahneler arasý geçiþ için gerekli kütüphane

public class AnaMenuYoneticisi : MonoBehaviour
{
    // Oyna butonuna basýldýðýnda çalýþacak fonksiyon
    public void OyunaBasla()
    {
        // Oyun sahnenin adýný buraya yazýyorsun. 
        // Senin sahnende "SampleScene" yazýyordu, eðer adýný deðiþtirdiysen burayý da güncelle.
        SceneManager.LoadScene("SampleScene");
    }

    // Ýleride çýkýþ butonu eklersen diye hazýr bulunsun
    public void OyundanCik()
    {
        Application.Quit();
        Debug.Log("Oyundan Çýkýldý!"); // Sadece editörde çalýþtýðýný görmek için
    }
}