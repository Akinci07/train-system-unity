using UnityEngine;
using System.Collections;

public class Coal : MonoBehaviour
{
    public Rigidbody rb;

    public bool isAttached = false;
    public Vector3 originalScale;
    public Transform model; // CoalModel buraya verilecek
    private bool isDestroying = false;
    public float fuelValue = 10f;
    [HideInInspector] public FixedJoint joint;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        originalScale = transform.localScale;

    }
    
    
    public void StartSmoothDestroy()
    {
        if (isDestroying) return;
        isDestroying = true;

        if (rb != null)
        {
            rb.velocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
            rb.isKinematic = true;
        }

        StartCoroutine(SmoothDestroyRoutine());
    }

    IEnumerator SmoothDestroyRoutine()
    {

        Vector3 startScale = model.localScale;
        float time = 0f;
        float duration = 0.7f;

        while (time < duration)
        {
            time += Time.deltaTime;
            float t = time / duration;
            model.localScale = Vector3.Lerp(startScale, Vector3.zero, t);
            yield return null;
        }
        
        TrainController train = FindObjectOfType<TrainController>();

        if (train != null)
        {
            train.AddCoal(fuelValue);
            Debug.Log("Trene kömür eklendi: " + fuelValue);
        }
        else
        {
            Debug.LogWarning("TrainController bulunamadı!");
        }
        

        Destroy(gameObject);
    }
}