using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TransferData.Dto;

namespace TransferData.Helper
{
    // 创建全局数据容器类
    public static class AppConfigData
    {
        // 存储解析后的完整数据
        public static List<TableItem> GlobalTableItems { get; private set; } = new List<TableItem>();

        // 存储模块列表（可直接访问comboBox1的数据源）
        public static List<string> GlobalModules { get; private set; } = new List<string>();

        // 初始化标志（防止重复加载）
        public static bool IsInitialized { get; private set; } = false;

        // 2. 提供安全的初始化方法
        public static void Initialize(string jsonPath)
        {
            if (IsInitialized) return;

            // 文件存在性检查
            if (!File.Exists(jsonPath))
                throw new FileNotFoundException($"配置文件丢失: {jsonPath}");

            // 反序列化
            string json = File.ReadAllText(jsonPath);
            if (string.IsNullOrWhiteSpace(json))
                throw new InvalidDataException("配置文件内容为空");

            var items = JsonConvert.DeserializeObject<List<TableItem>>(json);
            if (items == null || !items.Any())
                throw new InvalidOperationException("JSON解析后数据为空");

            // 数据加工
            GlobalTableItems = items;
            GlobalModules = items
                .Where(item => !string.IsNullOrEmpty(item.Module))
                .Select(item => item.Module)
                .Distinct()
                .ToList();
            IsInitialized = true;
        }
    }
}
