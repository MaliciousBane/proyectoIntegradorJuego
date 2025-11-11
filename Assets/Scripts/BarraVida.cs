using UnityEngine;
using UnityEngine.UI;

public class BarraVida : MonoBehaviour
{
    public Image rellenoBarraVida;
    private Player player;
    private float vidaMaxima;
    void Start()
    {
        player = GameObject.Find("Player").GetComponent<Player>();
        vidaMaxima = player.vida;
    }

    // Update is called once per frame
    void Update()
    {
        rellenoBarraVida.fillAmount = player.vida / vidaMaxima;
    }
}
