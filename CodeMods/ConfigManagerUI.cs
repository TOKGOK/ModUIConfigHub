using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using System.Collections.Generic;

namespace ModUIConfigHub
{
    /// <summary>配置管理界面（F6 切换）</summary>
    public class ConfigManagerUI : MonoBehaviour
    {
        private static ConfigManagerUI _inst;
        private GameObject _panel;
        private Transform _content;
        private bool _visible;
        private List<GameObject> _entries = new List<GameObject>();

        public static ConfigManagerUI Instance
        {
            get
            {
                if (_inst == null)
                {
                    var go = new GameObject("[ModUIConfigHub] ConfigManager");
                    _inst = go.AddComponent<ConfigManagerUI>();
                    DontDestroyOnLoad(go);
                }
                return _inst;
            }
        }

        public void Show() => BuildUI();

        private void Update()
        {
            if (Keyboard.current != null && Keyboard.current.f6Key.wasPressedThisFrame)
                Toggle();
        }

        public void Toggle()
        {
            if (_panel == null) BuildUI();
            _visible = !_visible;
            _panel.SetActive(_visible);
            if (_visible) Refresh();
        }

        private void BuildUI()
        {
            // Canvas
            var canvasGo = new GameObject("ConfigCanvas");
            var canvas = canvasGo.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 999;
            canvasGo.AddComponent<CanvasScaler>();
            canvasGo.AddComponent<GraphicRaycaster>();
            DontDestroyOnLoad(canvasGo);

            // Panel
            _panel = new GameObject("ConfigPanel");
            _panel.transform.SetParent(canvasGo.transform, false);
            var prt = _panel.AddComponent<RectTransform>();
            prt.anchorMin = new Vector2(0.15f, 0.1f);
            prt.anchorMax = new Vector2(0.85f, 0.9f);
            _panel.AddComponent<Image>().color = new Color(0.12f, 0.12f, 0.15f, 0.95f);
            var vl = _panel.AddComponent<VerticalLayoutGroup>();
            vl.padding = new RectOffset(20, 20, 15, 15);
            vl.spacing = 10;
            vl.childForceExpandWidth = true;
            vl.childForceExpandHeight = false;

            // Title
            AddText(_panel.transform, "配置管理 (F6 切换)", 22, FontStyle.Bold, Color.white, 40);

            // Scroll
            var scroll = new GameObject("Scroll");
            scroll.transform.SetParent(_panel.transform, false);
            var srt = scroll.AddComponent<RectTransform>();
            var sr = scroll.AddComponent<ScrollRect>();
            sr.horizontal = false;
            scroll.AddComponent<Image>().color = new Color(0.18f, 0.18f, 0.2f, 0.8f);

            var vp = new GameObject("Viewport");
            vp.transform.SetParent(scroll.transform, false);
            var vprt = vp.AddComponent<RectTransform>();
            vprt.anchorMin = Vector2.zero; vprt.anchorMax = Vector2.one;
            vprt.offsetMin = new Vector2(5, 5); vprt.offsetMax = new Vector2(-5, -5);
            vp.AddComponent<Mask>().showMaskGraphic = false;
            vp.AddComponent<Image>().color = Color.white;

            var contentGo = new GameObject("Content");
            contentGo.transform.SetParent(vp.transform, false);
            var crt = contentGo.AddComponent<RectTransform>();
            crt.anchorMin = new Vector2(0, 1); crt.anchorMax = new Vector2(1, 1);
            crt.pivot = new Vector2(0.5f, 1);
            var clg = contentGo.AddComponent<VerticalLayoutGroup>();
            clg.padding = new RectOffset(10, 10, 10, 10);
            clg.spacing = 8;
            clg.childForceExpandWidth = true;
            clg.childForceExpandHeight = false;
            contentGo.AddComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            sr.viewport = vprt; sr.content = crt;
            _content = crt;

            var sle = scroll.AddComponent<LayoutElement>();
            sle.flexibleHeight = 1;

            // Buttons
            var btnBar = new GameObject("Buttons");
            btnBar.transform.SetParent(_panel.transform, false);
            var hl = btnBar.AddComponent<HorizontalLayoutGroup>();
            hl.spacing = 10; hl.childForceExpandWidth = true; hl.childForceExpandHeight = false;
            var ble = btnBar.AddComponent<LayoutElement>();
            ble.preferredHeight = 40;

            AddButton(btnBar.transform, "保存全部", () => { ConfigAPI.SaveAll(); Debug.Log("[配置中枢] 已保存"); });
            AddButton(btnBar.transform, "刷新", Refresh);
            AddButton(btnBar.transform, "关闭", Toggle);

            _panel.SetActive(false);
        }

        private void Refresh()
        {
            foreach (var e in _entries) Destroy(e);
            _entries.Clear();

            var modIds = ConfigAPI.GetModIds();
            if (modIds.Count == 0)
            {
                var hint = AddText(_content, "暂无配置项\n\n其他 Mod 可通过 ConfigAPI.Register() 注册", 14, FontStyle.Italic, new Color(0.6f, 0.6f, 0.6f), 80);
                _entries.Add(hint);
                return;
            }

            foreach (var modId in modIds)
            {
                // Mod header
                var header = AddText(_content, $"[{modId}]", 16, FontStyle.Bold, new Color(0.5f, 0.8f, 1f), 28);
                header.GetComponent<Image>().color = new Color(0.2f, 0.25f, 0.35f, 0.9f);
                _entries.Add(header);

                foreach (var entry in ConfigAPI.GetEntries(modId))
                {
                    var row = CreateEntryRow(modId, entry);
                    _entries.Add(row);
                }
            }
        }

        private GameObject CreateEntryRow(string modId, ConfigEntry entry)
        {
            var row = new GameObject($"Row_{entry.key}");
            row.transform.SetParent(_content, false);
            row.AddComponent<Image>().color = new Color(0.2f, 0.2f, 0.22f, 0.9f);
            var hl = row.AddComponent<HorizontalLayoutGroup>();
            hl.padding = new RectOffset(10, 10, 5, 5);
            hl.spacing = 10;
            hl.childForceExpandWidth = false;
            hl.childForceExpandHeight = true;
            var rle = row.AddComponent<LayoutElement>();
            rle.preferredHeight = 50;

            // Label
            var label = AddText(row.transform, $"{entry.label}\n<size=10><color=#888>{entry.description}</color></size>", 13, FontStyle.Normal, Color.white, 0);
            var lle = label.GetComponent<LayoutElement>();
            lle.preferredWidth = 200; lle.flexibleWidth = 0;

            // Input
            var inputGo = new GameObject("Input");
            inputGo.transform.SetParent(row.transform, false);
            inputGo.AddComponent<Image>().color = new Color(0.3f, 0.3f, 0.32f);
            var input = inputGo.AddComponent<InputField>();
            var it = new GameObject("Text");
            it.transform.SetParent(inputGo.transform, false);
            var itc = it.AddComponent<Text>();
            itc.font = Font.CreateDynamicFontFromOSFont("Arial", 14);
            itc.fontSize = 14; itc.color = Color.white; itc.alignment = TextAnchor.MiddleLeft;
            var itr = it.GetComponent<RectTransform>();
            itr.anchorMin = Vector2.zero; itr.anchorMax = Vector2.one;
            itr.offsetMin = new Vector2(8, 0); itr.offsetMax = new Vector2(-8, 0);
            input.textComponent = itc;
            var ile = inputGo.AddComponent<LayoutElement>();
            ile.flexibleWidth = 1;

            // Set current value
            string curVal = GetCurrentValue(modId, entry);
            input.text = curVal;

            // Save button
            var saveBtn = new GameObject("Save");
            saveBtn.transform.SetParent(row.transform, false);
            saveBtn.AddComponent<Image>().color = new Color(0.3f, 0.6f, 0.3f);
            var btn = saveBtn.AddComponent<Button>();
            btn.targetGraphic = saveBtn.GetComponent<Image>();
            AddText(saveBtn.transform, "保存", 12, FontStyle.Normal, Color.white, 0);
            var sle = saveBtn.AddComponent<LayoutElement>();
            sle.preferredWidth = 60;

            btn.onClick.AddListener(() => SaveEntry(modId, entry, input.text));

            return row;
        }

        private string GetCurrentValue(string modId, ConfigEntry entry)
        {
            switch (entry.type)
            {
                case ConfigDataType.Int: return ConfigAPI.GetInt(modId, entry.key, 0).ToString();
                case ConfigDataType.Float: return ConfigAPI.GetFloat(modId, entry.key, 0f).ToString("F2");
                case ConfigDataType.Bool: return ConfigAPI.GetBool(modId, entry.key, false).ToString();
                case ConfigDataType.String: return ConfigAPI.GetString(modId, entry.key, "");
                default: return "";
            }
        }

        private void SaveEntry(string modId, ConfigEntry entry, string value)
        {
            try
            {
                switch (entry.type)
                {
                    case ConfigDataType.Int:
                        if (int.TryParse(value, out int iv)) ConfigAPI.SetInt(modId, entry.key, iv);
                        break;
                    case ConfigDataType.Float:
                        if (float.TryParse(value, out float fv)) ConfigAPI.SetFloat(modId, entry.key, fv);
                        break;
                    case ConfigDataType.Bool:
                        if (bool.TryParse(value, out bool bv)) ConfigAPI.SetBool(modId, entry.key, bv);
                        break;
                    case ConfigDataType.String:
                        ConfigAPI.SetString(modId, entry.key, value);
                        break;
                }
                ConfigAPI.Save(modId);
                Debug.Log($"[配置中枢] 已保存: {modId}.{entry.key} = {value}");
            }
            catch (System.Exception ex) { Debug.LogError("[配置中枢] 保存失败: " + ex.Message); }
        }

        private GameObject AddText(Transform parent, string text, int size, FontStyle style, Color color, float height)
        {
            var go = new GameObject("Text_" + text.GetHashCode());
            go.transform.SetParent(parent, false);
            var t = go.AddComponent<Text>();
            t.text = text; t.fontSize = size; t.fontStyle = style; t.color = color;
            t.font = Font.CreateDynamicFontFromOSFont("Arial", size);
            t.alignment = TextAnchor.MiddleLeft;
            t.supportRichText = true;
            if (height > 0)
            {
                var le = go.AddComponent<LayoutElement>();
                le.preferredHeight = height;
            }
            return go;
        }

        private void AddButton(Transform parent, string label, System.Action onClick)
        {
            var go = new GameObject("Btn_" + label);
            go.transform.SetParent(parent, false);
            go.AddComponent<Image>().color = new Color(0.3f, 0.5f, 0.8f);
            var btn = go.AddComponent<Button>();
            btn.targetGraphic = go.GetComponent<Image>();
            btn.onClick.AddListener(() => onClick?.Invoke());
            AddText(go.transform, label, 14, FontStyle.Normal, Color.white, 0);
        }
    }
}
