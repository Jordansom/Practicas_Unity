using UnityEngine;

public class componente1 : MonoBehaviour
{
    public static GameObject miObjeto;
    private void Awake()
    {
        
    }
    void Start(){
        miObjeto = this.gameObject;
    }

    void Update(){

    }
}
