using UnityEngine;
using UnityEngine.UI;

public class VidaUI : MonoBehaviour
{
    public Image coracao1;
    public Image coracao2;
    public Image coracao3;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (GameController.gameOver)
        {
            coracao1.gameObject.SetActive(false);
            coracao2.gameObject.SetActive(false);
            coracao3.gameObject.SetActive(false);
            return;
        }

        int vidas = GameController.Vidas;

        coracao1.gameObject.SetActive(vidas >= 1);
        coracao2.gameObject.SetActive(vidas >= 2);
        coracao3.gameObject.SetActive(vidas >= 3);
    }
}
