// GridshotManager.cs
using UnityEngine;
using UnityEngine.SceneManagement;

public class GridshotManager : MonoBehaviour, ShootingGameManager
{

 
    System.Collections.Generic.List<Vector3> cellPositions;
    System.Collections.Generic.HashSet<int> occupied = new();
    int[] slotCellIndex; // which cell each active slot currently uses (-1 = none)

    [Header("Target Setup")]
    public Target targetPrefab;
    public int rows = 3;
    public int cols = 3;
    public Vector2 spacing = new(2.0f, 2.0f);
    public Vector3 gridOrigin = new(-4f, -2f, 0f); // bottom-left corner
    public int simultaneousTargets = 9;

    [Header("Round")]
    public float roundSeconds = 60f;

    [Header("Audio")]
    public AudioClip hitSfx;

    SimplePool<Target> pool;
    Target[] activeSlots;
    float timeLeft;
    int shots, hits;

    void Start()
    {
    timeLeft = roundSeconds;
    pool = new SimplePool<Target>(targetPrefab, rows * cols, transform);

    // Precompute all grid cell positions
    cellPositions = new System.Collections.Generic.List<Vector3>(rows * cols);
    for (int y = 0; y < rows; y++)
    for (int x = 0; x < cols; x++)
        cellPositions.Add(gridOrigin + new Vector3(x * spacing.x, y * spacing.y, 0f));

    activeSlots = new Target[simultaneousTargets];
    slotCellIndex = new int[simultaneousTargets];
    for (int i = 0; i < slotCellIndex.Length; i++) slotCellIndex[i] = -1;

    for (int i = 0; i < simultaneousTargets; i++)
        SpawnIntoSlot(i);
    }

    int GetRandomFreeCellExcluding(int excludeIndex)
    {
    // build a simple list of possible cells
    var candidates = new System.Collections.Generic.List<int>();
    for (int i = 0; i < cellPositions.Count; i++)
    {
        if (occupied.Contains(i)) continue; // skip occupied
        if (i == excludeIndex) continue;    // skip the same as last time
        candidates.Add(i);
    }

    // if exclusion leaves no options (e.g., tiny grid),
    // fall back to any free cell
    if (candidates.Count == 0)
    {
        for (int i = 0; i < cellPositions.Count; i++)
            if (!occupied.Contains(i)) candidates.Add(i);
    }

    return candidates[Random.Range(0, candidates.Count)];
    }



    void Update()
    {
        timeLeft -= Time.deltaTime;
        UIGridshotHUD.Instance?.SetStats(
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

    public void RegisterShot(bool wasHit)
    {
        shots++;
        if (wasHit) hits++;
    }

    void SpawnIntoSlot(int slot)
    {
    var t = pool.Get();

    // Get a free cell index that isn't the one this slot just had
    int exclude = slotCellIndex[slot];
    int chosen = GetRandomFreeCellExcluding(exclude);

    // Mark occupied and remember for this slot
    occupied.Add(chosen);
    slotCellIndex[slot] = chosen;

    // Place target
    t.transform.position = cellPositions[chosen];
    t.ResetForSpawn();
    t.OnPopped = OnTargetPopped;
    activeSlots[slot] = t;
    }

    void OnTargetPopped(Target t)
    {
    if (hitSfx != null)
        AudioSource.PlayClipAtPoint(hitSfx, t.transform.position, 0.9f);

    int slot = System.Array.IndexOf(activeSlots, t);
    if (slot >= 0)
        {
        // free previous cell
        int prev = slotCellIndex[slot];
        if (prev >= 0) occupied.Remove(prev);

        // respawn into a different free cell
        SpawnIntoSlot(slot);
        }
    }

    Vector2Int RandomCell() => new(Random.Range(0, cols), Random.Range(0, rows));

    void EndRound()
    {
        enabled = false; // stop ticking
        foreach (var t in activeSlots) if (t) t.gameObject.SetActive(false);

        // persist best
        int best = PlayerPrefs.GetInt("GridshotBest", 0);
        if (hits > best) PlayerPrefs.SetInt("GridshotBest", hits);

        UIGridshotHUD.Instance?.ShowResults(hits, shots, PlayerPrefs.GetInt("GridshotBest", hits));
    }

    // public buttons
    public void Retry()   => SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    public void ToMenu()  => SceneManager.LoadScene("Welcome");
}

