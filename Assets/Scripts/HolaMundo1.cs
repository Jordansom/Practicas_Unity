using UnityEngine;

public class HolaMundo : MonoBehaviour
{
    int x;
    void Start(){
        x=0;
        
        Debug.Log("Hola Mundo");
        Debug.LogWarning("Algo Salió Medianamente Mal");
        Debug.LogError("Algo Salió Muy Mal");
    }

    void Update(){
        //x= x+1;
        //Debug.Log(x);
        Debug.Log("hola desde update");
    }
    private void FixedUpdate()
    {
        Debug.Log("hola desde FixedUpdate cada 50 frames");
    }
    private void LateUpdate()
    {
        Debug.Log("hola desde LateUpdate");
    }

    private void OnEnable()
    {
        Debug.Log("Objeto habilitado");
    }
    private void OnDisable()
    {
        Debug.Log("Objeto desabilitado");
    }
}
