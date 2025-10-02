// Target.cs
using UnityEngine;

public class Target : MonoBehaviour
{
    public System.Action<Target> OnPopped;
    public float popScale = 1.0f; //expand on hit
    public float popDuration = 0.06f;
    Vector3 baseScale;

    void Awake() => baseScale = transform.localScale;

    public void Hit()
    {
        StopAllCoroutines();
        StartCoroutine(PopThenDisable());
    }

    System.Collections.IEnumerator PopThenDisable()
    {
        transform.localScale = baseScale * popScale;
        yield return new WaitForSeconds(popDuration);
        transform.localScale = baseScale;
        OnPopped?.Invoke(this);            // notify manager BEFORE disable
        gameObject.SetActive(false);       // returned to pool by manager
    }

    public void ResetForSpawn()
    {
        transform.localScale = baseScale;
        gameObject.SetActive(true);
    }
}