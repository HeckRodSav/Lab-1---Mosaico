using System.Collections;
using UnityEngine.InputSystem;
using UnityEngine;

public class DragAndDrop : MonoBehaviour
{
    Vector3 posicaoOriginal;
    bool propperPlace = false;

    void Start()
    {
        posicaoOriginal = transform.position;
    }

    public void Drag()
    {
        // GameObject.Find("Image").transform.position = Mouse.current.position.ReadValue();
        gameObject.transform.position = Mouse.current.position.ReadValue();
        // print("Arrastando " + gameObject.name);
    }

    public void Drop()
    {
        checkMatch();
    }

    public void posicaoInicialPartes()
    {
        posicaoOriginal = transform.position;
    }

    public void moveBack()
    {
        transform.position = posicaoOriginal;
    }

    public void snap(GameObject img, GameObject lm)
    {
        img.transform.position = lm.transform.position;
    }

    public void checkMatch()
    {
        // GameObject lm1 = GameObject.Find("LM1");
        // GameObject img = GameObject.Find("Image");
        GameObject img = gameObject;
        string tag = gameObject.tag;

        GameObject lm1 = GameObject.Find("LM" + tag);

        float distance = Vector3.Distance(lm1.transform.position, img.transform.position);

        // print("Distância " + distance);

        if(distance <= 50)
        {
            snap(img, lm1);
            propperPlace = true;
        } else {
            moveBack();
            propperPlace = false;
        }
    }

    public bool isCorrect()
    {
        return propperPlace;
    }
}
