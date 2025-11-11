using UnityEngine;
using UnityEngine.UI;

public class lifeBar : MonoBehaviour
{
    public Image rellenoBarraVida;
    private player player;
    private float vidaMaxima;
    void Start()
    {
        player = GameObject.Find("Player").GetComponent<player>();
        vidaMaxima = player.vida;
    }

    // Update is called once per frame
    void Update()
    {
        rellenoBarraVida.fillAmount = player.vida / vidaMaxima;
    }
}