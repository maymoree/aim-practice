using UnityEngine;
using UnityEngine.SceneManagement;

public class FlickshotManager : MonoBehaviour, ShootingGameManager
{
    [Header("Target Setup")]
    public Target targetPrefab;
    public Vector3 spawnAreaCenter = Vector3.zero;
    public Vector3 spawnAreaSize = new Vector3(10, 5, 0);
    public float targetVisibleTime = 1.5f;
    public int simultaneousTargets = 1;

    [Header("Round")]
    public float roundSeconds = 60f;

    [Header("Audio")]
    public AudioClip hitSfx;

    SimplePool<Target> pool;
    float timeLeft;
    int shots, hits;

    void Start()
    {
        timeLeft = roundSeconds;
        pool = new SimplePool<Target>(targetPrefab, simultaneousTargets, transform);
        InvokeRepeating(nameof(SpawnTarget), 0f, targetVisibleTime);
    }

    void Update()
    {
        timeLeft -= Time.deltaTime;

        UIFlickshotHUD.Instance?.SetStats(
            Mathf.Max(0f, timeLeft),
            hits,
            shots,
            shots == 0 ? 0f : (float)hits / shots
        );

        if (timeLeft <= 0f)
        {
            EndRound();
        }
    }

    void SpawnTarget()
    {
        var target = pool.Get();
        target.transform.position = GetRandomSpawnPosition();
        target.ResetForSpawn();
        target.OnPopped = OnTargetPopped;

        StartCoroutine(HideAfterDelay(target, targetVisibleTime));
    }

    System.Collections.IEnumerator HideAfterDelay(Target t, float delay)
    {
        yield return new WaitForSeconds(delay);
        if (t.gameObject.activeSelf)
        {
            t.gameObject.SetActive(false);
            pool.Return(t);
        }
    }

    Vector3 GetRandomSpawnPosition()
    {
        Vector3 offset = new Vector3(
            Random.Range(-spawnAreaSize.x / 2, spawnAreaSize.x / 2),
            Random.Range(-spawnAreaSize.y / 2, spawnAreaSize.y / 2),
            0f
        );
        return spawnAreaCenter + offset;
    }

    void OnTargetPopped(Target t)
    {
        if (hitSfx != null)
            AudioSource.PlayClipAtPoint(hitSfx, t.transform.position, 0.9f);

        pool.Return(t); // hide and reuse
    }

    public void RegisterShot(bool wasHit)
    {
        shots++;
        if (wasHit) hits++;
    }

    void EndRound()
    {
        enabled = false;
        CancelInvoke();

        foreach (var t in pool.AllActive())
            t.gameObject.SetActive(false);

        int best = PlayerPrefs.GetInt("FlickBest", 0);
        if (hits > best) PlayerPrefs.SetInt("FlickBest", hits);

        UIFlickshotHUD.Instance?.ShowResults(hits, shots, PlayerPrefs.GetInt("FlickBest", hits));
    }

    public void Retry() => SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    public void ToMenu() => SceneManager.LoadScene("Welcome");
}
