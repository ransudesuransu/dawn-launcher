namespace DawnLauncher.Contracts
{
    /// <summary>
    /// 破晓启动器入口加载器的公共接口契约。
    /// 本文件只定义接口；可运行实现（封版、内容保护、内存加载与密钥处理）由私有维护仓库提供。
    /// </summary>
    public interface IEntryLoader
    {
        /// <summary>列出包内可用的入口名称。</summary>
        string[] ListEntries();

        /// <summary>读取指定入口的内容。</summary>
        string ReadEntry(string name);

        /// <summary>以给定参数运行指定入口。</summary>
        void RunEntry(string name, string[] args);
    }
}
