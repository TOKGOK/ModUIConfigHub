using System;
using System.Collections.Generic;
using UnityEngine;

namespace ModUIConfigHub
{
    /// <summary>配置数据类型</summary>
    public enum ConfigDataType { Int, Float, Bool, String, Enum }

    /// <summary>配置项元数据</summary>
    [Serializable]
    public class ConfigEntry
    {
        public string key;
        public ConfigDataType type;
        public string defaultValue;
        public string label;
        public string description;
        public string category;
        public float min;
        public float max;
        public float step;
        public string enumValues;
    }

    /// <summary>单个 Mod 的配置数据</summary>
    [Serializable]
    public class ConfigData
    {
        public string version = "1.0";
        public string lastModified;
        public List<ConfigValue> values = new List<ConfigValue>();
    }

    /// <summary>配置值键值对（兼容 JsonUtility）</summary>
    [Serializable]
    public class ConfigValue
    {
        public string key;
        public string value;
    }

    /// <summary>全局注册表</summary>
    [Serializable]
    public class RegistryData
    {
        public List<ModRegistry> mods = new List<ModRegistry>();
    }

    /// <summary>单个 Mod 的注册信息</summary>
    [Serializable]
    public class ModRegistry
    {
        public string modId;
        public string version;
        public List<ConfigEntry> configs = new List<ConfigEntry>();
    }
}
