using UnityEngine;

public class SpriteSheetAnimator : MonoBehaviour
{
    [SerializeField] private SpriteRenderer sr;

    private Sprite[] frames;
    private float fps = 10f;
    private float timer;
    private int index;

    private void Awake()
    {
        if (sr == null) sr = GetComponent<SpriteRenderer>();
    }

    public void Play(Sprite[] newFrames, float newFps, bool restart = true)
    {
        frames = newFrames;
        fps = Mathf.Max(1f, newFps);

        if (restart)
        {
            index = 0;
            timer = 0f;
        }

        ApplyFrame();
    }

    public void SetFirstFrame(Sprite[] newFrames)
    {
        frames = newFrames;
        index = 0;
        timer = 0f;
        ApplyFrame();
    }

    private void Update()
    {
        if (frames == null || frames.Length == 0) return;
        if (Time.timeScale == 0f) return;

        timer += Time.deltaTime;
        float frameTime = 1f / fps;

        if (timer >= frameTime)
        {
            timer -= frameTime;
            index = (index + 1) % frames.Length;
            ApplyFrame();
        }
    }

    private void ApplyFrame()
    {
        if (sr == null) return;
        if (frames == null || frames.Length == 0) return;
        sr.sprite = frames[Mathf.Clamp(index, 0, frames.Length - 1)];
    }
}