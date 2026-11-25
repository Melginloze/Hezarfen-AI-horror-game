using UnityEngine;

public class LatihanDasar : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {    
        string namaKarakter = "Melginloze";
        int nyawa = 100;
        float kecepatan = 5.5f;
        char rank = 'b';
        bool hidup = true;

        Debug.Log(namaKarakter);
        Debug.Log(nyawa);
        Debug.Log(kecepatan);
        Debug.Log(rank);
        Debug.Log(hidup);

        int damageMusuh = 35;
        int healPotion = 20;

        nyawa -= damageMusuh;
        nyawa += healPotion;
        Debug.Log("Sisa nyawa: " + nyawa);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
