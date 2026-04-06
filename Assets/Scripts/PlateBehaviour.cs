using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro; // Esto permite que se reconozca el texto

public class PlateBehaviour : MonoBehaviour
{
    GrabManager grabManager;
    [SerializeField] GameObject holder;
    [SerializeField] GameObject victoryMessage; // Esto permite poner el mensaje de victoria al finalizar la misión

    public GameObject heldObject;
    private int contadorObjetos = 0; // Inicialmente el contador será 0, aumentará cuando se agreguen a la zona de carga

    void Start()
    {
        grabManager = GameObject.Find("GrabManager").GetComponent<GrabManager>();
        if (victoryMessage != null) // Se mantiene oculto el mensaje hasta que sea llamado
        {
            victoryMessage.SetActive(false);
        }
    }

    void FixedUpdate()
    {
        if (heldObject != null)
        {
            heldObject.transform.Rotate(Vector3.up * (10 * Time.deltaTime));
        }
    }

    public void OnPointerClickXR()
    {
        if (grabManager.heldItem != null)
        {
            /*if (heldObject != null)
            {
                heldObject.GetComponent<GrabObject>().Respawn();
            }*/

            heldObject = grabManager.heldItem;
            // grabManager.heldItem.GetComponent<GrabObject>().Place(holder.transform.position);

            // SE CREA UNA POSICIÓN AL AZAR PARA UBICAR A LOS OBJETOS EN EL HOLDER
            // Para definir la posición en donde se dejarán los objetos (dentro de la zona de carga) se divide la escala de esta para que el rango sea desde el centro
            // X: 3.5/2 = 1.75   y  Z: 5.8/2 = 2.9
            Vector3 randomPosition = holder.transform.position + new Vector3(Random.Range(-1.7f, 1.7f), 0, Random.Range(-2.8f, 2.8f));
            grabManager.heldItem.GetComponent<GrabObject>().Place(randomPosition);

            //// CONTADOR
            //contadorObjetos++; // Cada que soltamos un objeto en la zona de carga sumará el contador
            //if (contadorObjetos == 9) // Si ya se guardaron todos los objetos...
            //{
            //    if (victoryMessage != null) // y si este mensaje no está activado
            //    {
            //        victoryMessage.SetActive(true); // Se mostrará que la misión fue completada
            //    }
            //}
        }
        else
        {
            if (heldObject != null)
            {
                heldObject.GetComponent<GrabObject>().Grab();
                heldObject = null;
            }
        }
    }
}
