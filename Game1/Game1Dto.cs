namespace Ljy.GameSaveOver.Work.Game1;


public class Game1Config
{
    /// <summary>
    /// 原存档路径
    /// </summary>
    public required string Source_SavePath { get; set; }
    /// <summary>
    /// 深度备份
    /// </summary>
    public required string Backup_DeepPath { get; set; }
    /// <summary>
    /// 角色路径
    /// </summary>
    public required string Backup_RolePath { get; set; }
    /// <summary>
    /// 通用路径
    /// </summary>
    public required string Backup_CommonPath { get; set; }
    /// <summary>
    /// 角色存档文件名列表
    /// </summary>
    public required List<string> RoleFileNameList { get; set; }
    /// <summary>
    /// 材料存档文件名列表
    /// </summary>
    public required List<string> MaterialFileNameList { get; set; }
    /// <summary>
    /// 特殊存档文件名列表
    /// </summary>
    public required List<string> SpecialFileNameList { get; set; }
}

public class Game1RoleOutput
{
    public required string Name { get; set; }
    public required string Code { get; set; }
    public int Index { get; set; }
}
