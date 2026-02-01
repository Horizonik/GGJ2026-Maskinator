using System;
using UnityEngine;
using UnityEngine.EventSystems;

[DisallowMultipleComponent]
[RequireComponent(typeof(Collider2D))]
[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(AudioSource))]
public sealed class DraggableItem2D : MonoBehaviour,
    IPointerDownHandler, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    [SerializeField] private bool draggable = true;

    [Header("Audio")] [SerializeField] private AudioClip pickUpClip;
    [SerializeField] private AudioClip dropClip;
    [SerializeField] private AudioSource audioSource; // optional override

    public event Action<DraggableItem2D> Dropped;

    public bool IsDragging { get; private set; }
    public CraftMask AttachedMask { get; internal set; }

    private Camera cam;
    private Vector3 grabOffset;

    private void Awake()
    {
        // Audio setup
        if (audioSource == null)
            audioSource = GetComponent<AudioSource>();

        audioSource.playOnAwake = false;
        audioSource.spatialBlend = 0f;

        // Physics setup: REQUIRED for Trigger overlap reliability when moving with transform.position
        var rb = GetComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Kinematic;
        rb.gravityScale = 0f;
        rb.freezeRotation = true;
    }

    public void SetDraggable(bool value) => draggable = value;

    public void OnPointerDown(PointerEventData eventData)
    {
        if (!draggable) return;

        cam = eventData.pressEventCamera != null ? eventData.pressEventCamera : Camera.main;
        var world = ScreenToWorld(eventData.position, cam);
        grabOffset = transform.position - world;
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        if (!draggable) return;
        if (IsDragging) return;

        IsDragging = true;
        PlayPickUp();

        // If attached to a mask, detach temporarily while dragging
        if (AttachedMask != null)
            transform.SetParent(null, worldPositionStays: true);

        cam = eventData.pressEventCamera != null ? eventData.pressEventCamera : Camera.main;
        var world = ScreenToWorld(eventData.position, cam);
        grabOffset = transform.position - world;
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (!draggable) return;
        if (!IsDragging) return;

        var world = ScreenToWorld(eventData.position, cam);
        transform.position = world + grabOffset;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        if (!draggable) return;
        if (!IsDragging) return;

        IsDragging = false;
        PlayDrop();

        Dropped?.Invoke(this);
    }

    // External drag (optional)
    public void BeginExternalDrag(PointerEventData eventData)
    {
        if (!draggable) return;

        if (!IsDragging)
        {
            IsDragging = true;
            PlayPickUp();
        }

        if (AttachedMask != null)
            transform.SetParent(null, worldPositionStays: true);

        cam = eventData.pressEventCamera != null ? eventData.pressEventCamera : Camera.main;
        var world = ScreenToWorld(eventData.position, cam);
        grabOffset = transform.position - world;
    }

    public void ExternalDrag(PointerEventData eventData) => OnDrag(eventData);

    public void EndExternalDrag(PointerEventData eventData)
    {
        if (!draggable) return;
        if (!IsDragging) return;

        IsDragging = false;
        PlayDrop();

        Dropped?.Invoke(this);
    }

    private static Vector3 ScreenToWorld(Vector2 screenPos, Camera camera)
    {
        var screen = new Vector3(screenPos.x, screenPos.y, 0f);
        var world = camera.ScreenToWorldPoint(screen);
        world.z = 0f;
        return world;
    }

    private void PlayPickUp()
    {
        if (pickUpClip == null || audioSource == null) return;
        audioSource.clip = pickUpClip;
        audioSource.Play();
    }

    private void PlayDrop()
    {
        if (dropClip == null || audioSource == null) return;
        audioSource.clip = dropClip;
        audioSource.Play();
    }
}