using System;
using System.IO;
using BepInEx;
using BepInEx.Logging;
using BepInEx.Unity.IL2CPP;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using UnityEngine;
using UnityEngine.UI;

namespace RedLifeMap;

[BepInPlugin("local.redlife.map", "Red Life Map", "0.4.0")]
public sealed class Plugin : BasePlugin
{
    internal static ManualLogSource MapLog;

    public override void Load()
    {
        MapLog = Log;
        AddComponent<MapBehaviour>();
        Log.LogInfo("Red Life Map loaded. M = open or close map.");
    }
}

public sealed class MapBehaviour : MonoBehaviour
{
    private const float MiniWorldWidth = 1000f;
    private sealed class JobSite
    {
        public readonly string Name;
        public readonly float X, Z;
        public JobSite(string name, float x, float z) { Name = name; X = x; Z = z; }
    }

    // Positions were read from the current Red Life scene, in world X/Z units.
    private static readonly JobSite[] Jobs =
    {
        new("Дом: заказы и дрова", 946f, -361f),
        new("Ферма у дома", 962f, -141f),
        new("Ферма у дороги", 1196f, 1448f),
        new("Городская ферма", -1645f, -61f),
        new("Южная ферма", -801f, -1487f),
        new("Завод: металлолом", -1748f, -622f),
        new("Механик", -1624f, -650f),
        new("Пекарня", 1147f, 165f),
        new("Пивной ларёк", -1658f, -596f),
        new("Поиск металлолома", 661f, -1039f),
    };

    private Texture2D mapTexture;
    private Transform player;
    private GameObject miniRoot, fullRoot;
    private RawImage miniImage, fullImage;
    private RectTransform fullMarker, fullBackground;
    private RectTransform legendBackground;
    private RectTransform[] fullJobMarkers;
    private GameObject[] miniJobMarkers;
    private RectTransform[] miniJobRects;
    private float minX, maxX, minZ, maxZ;
    private float nextScan;
    private bool boundsReady, fullOpen, lastVisible;
    private int terrainCount;

    public MapBehaviour(IntPtr pointer) : base(pointer) { }

    private void Start()
    {
        try
        {
            var bytes = File.ReadAllBytes(Path.Combine(Paths.PluginPath, "RedLifeMap.png"));
            mapTexture = new Texture2D(2, 2, TextureFormat.RGBA32, false);
            if (!ImageConversion.LoadImage(mapTexture, new Il2CppStructArray<byte>(bytes)))
                throw new InvalidDataException("Unity could not decode RedLifeMap.png");
            mapTexture.wrapMode = TextureWrapMode.Clamp;
            mapTexture.filterMode = FilterMode.Bilinear;
            Plugin.MapLog.LogInfo($"Map image loaded: {mapTexture.width}x{mapTexture.height}");
            CreateUi();
        }
        catch (Exception ex)
        {
            Plugin.MapLog.LogError($"Map initialization failed: {ex}");
        }
    }

    private static RectTransform NewRect(string name, Transform parent)
    {
        var go = new GameObject(name);
        var rect = go.AddComponent<RectTransform>();
        rect.SetParent(parent, false);
        rect.localScale = Vector3.one;
        return rect;
    }

    private static RawImage NewImage(string name, Transform parent, Texture texture, Color tint)
    {
        var rect = NewRect(name, parent);
        var image = rect.gameObject.AddComponent<RawImage>();
        image.texture = texture;
        image.color = tint;
        image.raycastTarget = false;
        return image;
    }

    private static Text NewText(string name, Transform parent, string value, Font font, int size, Color tint)
    {
        var rect = NewRect(name, parent);
        var label = rect.gameObject.AddComponent<Text>();
        label.font = font;
        label.fontSize = size;
        label.color = tint;
        label.text = value;
        label.raycastTarget = false;
        label.alignment = TextAnchor.MiddleCenter;
        return label;
    }

    private void CreateUi()
    {
        Font font = null;
        try { font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf"); } catch { }
        if (!font) try { font = Resources.GetBuiltinResource<Font>("Arial.ttf"); } catch { }
        if (!font) font = Font.CreateDynamicFontFromOSFont("Arial", 14);
        if (!font) Plugin.MapLog.LogWarning("No UI font available; job dots will be shown without numbers.");
        var canvasObject = new GameObject("RedLifeMapOverlay");
        UnityEngine.Object.DontDestroyOnLoad(canvasObject);
        var canvas = canvasObject.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.overrideSorting = true;
        canvas.sortingOrder = 32000;

        var miniBackground = NewImage("MiniBackground", canvasObject.transform, Texture2D.whiteTexture, new Color(0f, 0f, 0f, 0.9f));
        miniRoot = miniBackground.gameObject;
        var miniRect = miniBackground.rectTransform;
        miniRect.anchorMin = miniRect.anchorMax = miniRect.pivot = new Vector2(1f, 1f);
        miniRect.anchoredPosition = new Vector2(-14f, -14f);
        miniRect.sizeDelta = new Vector2(232f, 232f);

        miniImage = NewImage("MiniMap", miniRect, mapTexture, Color.white);
        var miniMapRect = miniImage.rectTransform;
        miniMapRect.anchorMin = miniMapRect.anchorMax = miniMapRect.pivot = new Vector2(0.5f, 0.5f);
        miniMapRect.anchoredPosition = Vector2.zero;
        miniMapRect.sizeDelta = new Vector2(220f, 220f);

        var miniMarker = NewImage("PlayerMarker", miniMapRect, Texture2D.whiteTexture, Color.red).rectTransform;
        miniMarker.anchorMin = miniMarker.anchorMax = miniMarker.pivot = new Vector2(0.5f, 0.5f);
        miniMarker.anchoredPosition = Vector2.zero;
        miniMarker.sizeDelta = new Vector2(7f, 7f);

        var fullBackdrop = NewImage("FullBackground", canvasObject.transform, Texture2D.whiteTexture, new Color(0f, 0f, 0f, 0.94f));
        fullRoot = fullBackdrop.gameObject;
        fullBackground = fullBackdrop.rectTransform;
        fullBackground.anchorMin = fullBackground.anchorMax = fullBackground.pivot = new Vector2(0.5f, 0.5f);
        fullBackground.anchoredPosition = Vector2.zero;

        fullImage = NewImage("FullMap", fullBackground, mapTexture, Color.white);
        var fullRect = fullImage.rectTransform;
        fullRect.anchorMin = fullRect.anchorMax = fullRect.pivot = new Vector2(0.5f, 0.5f);
        fullRect.anchoredPosition = Vector2.zero;

        fullMarker = NewImage("PlayerMarker", fullRect, Texture2D.whiteTexture, Color.red).rectTransform;
        fullMarker.anchorMin = fullMarker.anchorMax = fullMarker.pivot = new Vector2(0.5f, 0.5f);
        fullMarker.sizeDelta = new Vector2(9f, 9f);

        fullJobMarkers = new RectTransform[Jobs.Length];
        miniJobMarkers = new GameObject[Jobs.Length];
        miniJobRects = new RectTransform[Jobs.Length];
        for (int i = 0; i < Jobs.Length; i++)
        {
            var fullJob = NewImage("Job" + (i + 1), fullRect, Texture2D.whiteTexture, new Color(1f, 0.83f, 0.12f, 1f));
            var marker = fullJob.rectTransform;
            marker.anchorMin = marker.anchorMax = marker.pivot = new Vector2(0.5f, 0.5f);
            marker.sizeDelta = new Vector2(17f, 17f);
            if (font)
            {
                try
                {
                    var number = NewText("Number", marker, (i + 1).ToString(), font, 12, Color.black);
                    number.rectTransform.anchorMin = number.rectTransform.anchorMax = number.rectTransform.pivot = new Vector2(0.5f, 0.5f);
                    number.rectTransform.anchoredPosition = Vector2.zero;
                    number.rectTransform.sizeDelta = new Vector2(17f, 17f);
                }
                catch (Exception ex) { Plugin.MapLog.LogWarning($"Job number unavailable: {ex.Message}"); }
            }
            fullJobMarkers[i] = marker;

            var miniJob = NewImage("Job" + (i + 1), miniMapRect, Texture2D.whiteTexture, new Color(1f, 0.83f, 0.12f, 1f));
            miniJobRects[i] = miniJob.rectTransform;
            miniJobMarkers[i] = miniJob.gameObject;
            miniJobRects[i].anchorMin = miniJobRects[i].anchorMax = miniJobRects[i].pivot = new Vector2(0.5f, 0.5f);
            miniJobRects[i].sizeDelta = new Vector2(7f, 7f);
        }
        fullMarker.SetAsLastSibling();
        miniMarker.SetAsLastSibling();

        if (font)
        {
            try
            {
                var legend = NewImage("JobLegend", fullBackground, Texture2D.whiteTexture, new Color(0f, 0f, 0f, 0.88f));
                legendBackground = legend.rectTransform;
                legendBackground.anchorMin = legendBackground.anchorMax = legendBackground.pivot = new Vector2(0.5f, 0.5f);
                var legendText = NewText("LegendText", legendBackground,
                    "РАБОТА И ЗАРАБОТОК\n" + string.Join("\n", System.Linq.Enumerable.Select(Jobs, (job, index) => $"{index + 1}. {job.Name}")),
                    font, 14, new Color(1f, 0.9f, 0.5f, 1f));
                legendText.alignment = TextAnchor.UpperLeft;
                legendText.horizontalOverflow = HorizontalWrapMode.Wrap;
                legendText.verticalOverflow = VerticalWrapMode.Overflow;
                var legendTextRect = legendText.rectTransform;
                legendTextRect.anchorMin = new Vector2(0f, 0f);
                legendTextRect.anchorMax = new Vector2(1f, 1f);
                legendTextRect.offsetMin = new Vector2(10f, 10f);
                legendTextRect.offsetMax = new Vector2(-10f, -10f);
            }
            catch (Exception ex) { Plugin.MapLog.LogWarning($"Job legend unavailable: {ex.Message}"); }
        }

        miniRoot.SetActive(false);
        fullRoot.SetActive(false);
        Plugin.MapLog.LogInfo("Map overlay Canvas created");
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.M))
        {
            fullOpen = !fullOpen;
            Plugin.MapLog.LogInfo($"Full map toggled: {fullOpen}");
        }

        if (Time.unscaledTime >= nextScan)
        {
            nextScan = Time.unscaledTime + 1f;
            player = GameObject.Find("PLAYER")?.transform;
            ScanWorld();
        }

        if (!miniRoot || !fullRoot) return;
        bool visible = boundsReady && player && mapTexture;
        if (visible && !lastVisible) Plugin.MapLog.LogInfo("Map visible in gameplay");
        lastVisible = visible;
        miniRoot.SetActive(visible && !fullOpen);
        fullRoot.SetActive(visible && fullOpen);
        if (!visible) return;

        float worldSize = Math.Max(maxX - minX, maxZ - minZ) * 1.04f;
        var p = player.position;
        float u = 0.5f + (p.x - (minX + maxX) / 2f) / worldSize;
        float v = 0.5f + (p.z - (minZ + maxZ) / 2f) / worldSize;
        float span = MiniWorldWidth / worldSize;
        miniImage.uvRect = new Rect(u - span / 2f, v - span / 2f, span, span);

        float size = Math.Max(200f, Math.Min(Screen.height - 80f, Screen.width - 360f));
        fullBackground.sizeDelta = new Vector2(size + 24f, size + 24f);
        fullImage.rectTransform.sizeDelta = new Vector2(size, size);
        fullMarker.anchoredPosition = new Vector2((u - 0.5f) * size, (v - 0.5f) * size);
        float sideSpace = (Screen.width - size) / 2f - 18f;
        float legendWidth = Math.Min(260f, Math.Max(140f, sideSpace - 12f));
        if (legendBackground)
        {
            legendBackground.sizeDelta = new Vector2(legendWidth, 264f);
            legendBackground.anchoredPosition = new Vector2(size / 2f + legendWidth / 2f + 24f, 0f);
        }

        for (int i = 0; i < Jobs.Length; i++)
        {
            float ju = 0.5f + (Jobs[i].X - (minX + maxX) / 2f) / worldSize;
            float jv = 0.5f + (Jobs[i].Z - (minZ + maxZ) / 2f) / worldSize;
            fullJobMarkers[i].anchoredPosition = new Vector2((ju - 0.5f) * size, (jv - 0.5f) * size);
            float dx = (Jobs[i].X - p.x) / MiniWorldWidth * 220f;
            float dy = (Jobs[i].Z - p.z) / MiniWorldWidth * 220f;
            miniJobMarkers[i].SetActive(Math.Abs(dx) <= 107f && Math.Abs(dy) <= 107f);
            miniJobRects[i].anchoredPosition = new Vector2(dx, dy);
        }
    }

    private void ScanWorld()
    {
        var terrains = Terrain.activeTerrains;
        if (terrains == null || terrains.Length == 0) return;
        float left = float.PositiveInfinity, right = float.NegativeInfinity;
        float bottom = float.PositiveInfinity, top = float.NegativeInfinity;
        for (int i = 0; i < terrains.Length; i++)
        {
            var terrain = terrains[i];
            if (!terrain || !terrain.terrainData) continue;
            var p = terrain.transform.position;
            var size = terrain.terrainData.size;
            left = Math.Min(left, p.x);
            right = Math.Max(right, p.x + size.x);
            bottom = Math.Min(bottom, p.z);
            top = Math.Max(top, p.z + size.z);
        }
        if (float.IsInfinity(left)) return;
        if (!boundsReady || terrains.Length != terrainCount || left != minX || right != maxX || bottom != minZ || top != maxZ)
            Plugin.MapLog.LogInfo($"Map terrain: {terrains.Length} tiles, X {left:F0}..{right:F0}, Z {bottom:F0}..{top:F0}");
        minX = left; maxX = right; minZ = bottom; maxZ = top;
        terrainCount = terrains.Length;
        boundsReady = true;
    }
}
