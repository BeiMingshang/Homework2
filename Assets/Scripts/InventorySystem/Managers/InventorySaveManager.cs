using System.IO;
using InventorySystem.Data;
using UnityEngine;

namespace InventorySystem.Managers
{
    /// <summary>
    /// 背包系统的序列化存储管理中心（逻辑主导类型）。
    /// 单例模式，负责在应用生命期提供对背包配置与实际状况的持久保存和拉取。
    /// </summary>
    public class InventorySaveManager : MonoBehaviour
    {
        #region Public Methods

        /// <summary>
        /// 基于 JSON 保存数据对象至本地永久路径记录。
        /// </summary>
        public void InventoryDataSave(InventoryData data)
        {
            string jsonData = JsonUtility.ToJson(data, true);
            File.WriteAllText(SaveFilePathGet(), jsonData);
            Debug.Log($"Inventory saved to {SaveFilePathGet()}");
        }

        /// <summary>
        /// 从本地永久路径加载备份的背包数据对象尝试读取。
        /// </summary>
        public InventoryData InventoryDataLoad()
        {
            string path = SaveFilePathGet();
            if (File.Exists(path))
            {
                string jsonLoad = File.ReadAllText(path);
                InventoryData data = JsonUtility.FromJson<InventoryData>(jsonLoad);
                return data;
            }
            
            Debug.LogWarning("No save file config found, resolving to a new empty inventory layout.");
            return new InventoryData();
        }

        /// <summary>
        /// 初始化和管理引擎级别的加载处理。
        /// </summary>
        public void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
                DontDestroyOnLoad(gameObject);
            }
            else
            {
                Destroy(gameObject);
            }
        }

        #endregion

        #region Private Methods

        /// <summary>
        /// 计算和获取到本地记录目标的专属路径。
        /// </summary>
        private string SaveFilePathGet()
        {
            return Path.Combine(Application.persistentDataPath, "inventory_save.json");
        }

        #endregion

        #region Properties

        /// <summary>
        /// 暴露出单例模式实例引用对象获取。
        /// </summary>
        public static InventorySaveManager Instance { get; private set; }

        #endregion

        #region Fields
        #endregion
    }
}
