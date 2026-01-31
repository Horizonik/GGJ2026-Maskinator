using System;
using System.Collections.Generic;
using UnityEngine;

public class PlacedItemManager : MonoBehaviour
{
    public static PlacedItemManager Instance { get; private set; }

    [Serializable]
    public class PlacedRecord
    {
        public string instanceGuid;
        public string itemId;
        public Vector3 position;
        public float rotationZ;
        public bool draggable;
    }

    private readonly Dictionary<string, PlacedRecord> byGuid = new();

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    public void RegisterOrUpdate(PlacedRecord record)
    {
        byGuid[record.instanceGuid] = record;
    }

    public void Unregister(string instanceGuid)
    {
        byGuid.Remove(instanceGuid);
    }
}