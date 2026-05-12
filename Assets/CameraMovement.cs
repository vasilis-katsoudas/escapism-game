using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraMovement : MonoBehaviour
{
    [SerializeField] private Transform playerTransform;
    [SerializeField] private float followDistanceX;
    [SerializeField] private float followDistanceY;
    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void LateUpdate()
    {
        Vector3 delta = new Vector3(0f, 0f, 0f);
        float dx = playerTransform.position.x - transform.position.x;
        if (dx > followDistanceX)
            delta.x = dx - followDistanceX;
        else if (dx < -followDistanceX)
            delta.x = dx + followDistanceX;
        float dy = playerTransform.position.y - transform.position.y;
        if (dy > followDistanceY)
            delta.y = dy - followDistanceY;
        else if (dy < -followDistanceY)
            delta.y = dy + followDistanceY;
        transform.Translate(delta);
    }
}
