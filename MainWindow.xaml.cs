using Ljy.GameSaveOver.Work.Game1;
using System.IO;
using System.Windows;

namespace Ljy.GameSaveOver.Work;

/// <summary>
/// Interaction logic for MainWindow.xaml
/// </summary>
public partial class MainWindow : Window
{
    //private Game1Config _config = new Game1Config
    //{
    //    Source_SavePath = @"D:\Projects\Ljy.Wpf.Work\Ljy.GameSaveOver.Work\testdemo\data",
    //    Backup_DeepPath = @"D:\Projects\Ljy.Wpf.Work\Ljy.GameSaveOver.Work\testdemo\深度备份",
    //    Backup_RolePath = @"D:\Projects\Ljy.Wpf.Work\Ljy.GameSaveOver.Work\testdemo\[RoleName]",
    //    Backup_CommonPath = @"D:\Projects\Ljy.Wpf.Work\Ljy.GameSaveOver.Work\testdemo\通用配置",
    //    RoleFileNameList = new List<string> { "角色1数据1.txt", "角色1数据2.txt", "角色2数据1.txt", "角色2数据2.txt" },
    //    MaterialFileNameList = new List<string> { "材料.txt" },
    //    SpecialFileNameList = new List<string> { }
    //};
    private Game1Config _config = new Game1Config
    {
        Source_SavePath = @"C:\Users\Administrator\AppData\LocalLow\Eleventh Hour Games\Last Epoch\Saves",
        Backup_DeepPath = @"C:\Users\Administrator\AppData\LocalLow\Eleventh Hour Games\Last Epoch\存档备份\深度备份",
        Backup_RolePath = @"C:\Users\Administrator\AppData\LocalLow\Eleventh Hour Games\Last Epoch\存档备份\[RoleName]",
        Backup_CommonPath = @"C:\Users\Administrator\AppData\LocalLow\Eleventh Hour Games\Last Epoch\存档备份\通用配置",
        RoleFileNameList = new List<string> { "1CHARACTERSLOT_BETA_0", "1CHARACTERSLOT_BETA_0.bak", "1CHARACTERSLOT_BETA_1", "1CHARACTERSLOT_BETA_1.bak" },
        MaterialFileNameList = new List<string> { "STASH_0", "STASH_0.bak" },
        SpecialFileNameList = new List<string> { }
    };

    private List<Game1RoleOutput> _game1RoleList = new List<Game1RoleOutput>
    {
        new Game1RoleOutput { Name = "游侠", Code = "YX", Index = 0 },
        new Game1RoleOutput { Name = "侍祭", Code = "SJ", Index = 1 }
    };

    public MainWindow()
    {
        InitializeComponent();

        foreach (var game1RoleItem in _game1RoleList)
        {
            cb_game1_role.Items.Add(game1RoleItem.Name);
        }
    }


    #region Game1
    /// <summary>
    /// 存档备份
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="e"></param>
    private void btn_game1_backup_Click(object sender, RoutedEventArgs e)
    {
        MessageBoxResult result = System.Windows.MessageBox.Show(
            "确定要执行此操作吗？",
            "操作确认",
            MessageBoxButton.YesNo,
            MessageBoxImage.Question
        );

        if (result == MessageBoxResult.Yes)
        {
            var fileList = Directory.GetFiles(_config.Source_SavePath);
            if (fileList == null || !fileList.Any()) return;

            string deepBackupPath = CreateDeepBackupDirectory(_config.Backup_DeepPath);//获取深度备份地址
            foreach (var fileitem in fileList)
            {
                string fileName = Path.GetFileName(fileitem);
                if (File.Exists(fileitem))
                {
                    //是否角色文件
                    if (_config.RoleFileNameList.Contains(fileName))
                    {
                        //何种角色
                        string rolePath_Tmp = _config.Backup_RolePath.Replace("[RoleName]", GetRoleName(fileName));
                        //复制到角色文件夹
                        File.Copy(fileitem, Path.Combine(rolePath_Tmp, fileName), true);
                    }
                    //是否材料文件
                    else if (_config.MaterialFileNameList.Contains(fileName))
                    {
                        //遍历角色
                        foreach (var roleitem in _game1RoleList)
                        {
                            string rolePath_Tmp = _config.Backup_RolePath.Replace("[RoleName]", roleitem.Name);
                            File.Copy(fileitem, Path.Combine(rolePath_Tmp, fileName), true);
                        }
                    }
                    else File.Copy(fileitem, Path.Combine(_config.Backup_CommonPath, fileName), true);

                    //深度备份
                    File.Copy(fileitem, Path.Combine(deepBackupPath, fileName), true);
                }
            }
            System.Windows.MessageBox.Show("复制完成", "提示", MessageBoxButton.OK, MessageBoxImage.Information);

            //清除历史数据
            Task.Run(DeleteDeepBackupData);
        }
    }


    /// <summary>
    /// 重置仓库数据
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="e"></param>
    private void btn_game1_reset_warehouse_Click(object sender, RoutedEventArgs e)
    {
        MessageBoxResult result = System.Windows.MessageBox.Show(
            "确定要执行此操作吗？",
            "操作确认",
            MessageBoxButton.YesNo,
            MessageBoxImage.Question
        );

        if (result == MessageBoxResult.Yes)
        {
            var fileList = Directory.GetFiles(_config.Backup_CommonPath);
            if (fileList == null || !fileList.Any()) return;

            foreach (var fileitem in fileList)
            {
                string fileName = Path.GetFileName(fileitem);
                if (File.Exists(fileitem))
                {
                    File.Copy(fileitem, Path.Combine(_config.Source_SavePath, fileName), true);
                }
            }
            System.Windows.MessageBox.Show("重置仓库完成", "提示", MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }


    /// <summary>
    /// 重置角色数据
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="e"></param>
    private void btn_game1_reset_role_Click(object sender, RoutedEventArgs e)
    {
        MessageBoxResult result = System.Windows.MessageBox.Show(
            "确定要执行此操作吗？",
            "操作确认",
            MessageBoxButton.YesNo,
            MessageBoxImage.Question
        );

        if (result == MessageBoxResult.Yes)
        {
            //获取重置当前选中角色
            if(cb_game1_role.SelectedItem == null)
            {
                System.Windows.MessageBox.Show("请先选择角色[0]", "警告", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            string roleName = cb_game1_role.SelectedItem.ToString() ?? "";
            if(string.IsNullOrEmpty(roleName))
            {
                System.Windows.MessageBox.Show("请先选择角色[1]", "警告", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if(!_game1RoleList.Any(t=>t.Name == roleName))
            {
                System.Windows.MessageBox.Show("选中角色异常", "警告", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            string rolePath_Tmp = _config.Backup_RolePath.Replace("[RoleName]", roleName);
            var fileList = Directory.GetFiles(rolePath_Tmp);
            if (fileList == null || !fileList.Any()) return;

            foreach (var fileitem in fileList)
            {
                string fileName = Path.GetFileName(fileitem);
                if (File.Exists(fileitem))
                {
                    File.Copy(fileitem, Path.Combine(_config.Source_SavePath, fileName), true);
                }
            }
            System.Windows.MessageBox.Show("重置角色完成", "提示", MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }


    /// <summary>
    /// 获取角色文件名
    /// </summary>
    /// <param name="fileName"></param>
    /// <returns></returns>
    private string GetRoleName(string fileName)
    {
        if (fileName.Contains("1CHARACTERSLOT_BETA_0")) return _game1RoleList[0].Name;
        else if (fileName.Contains("1CHARACTERSLOT_BETA_1")) return _game1RoleList[1].Name;
        else return "其他角色";
    }

    /// <summary>
    /// 深度备份地址
    /// </summary>
    /// <param name="path"></param>
    /// <returns></returns>
    private string CreateDeepBackupDirectory(string path)
    {
        if (!Directory.Exists(_config.Backup_DeepPath)) Directory.CreateDirectory(_config.Backup_DeepPath);

        string dayDirectory = Path.Combine(_config.Backup_DeepPath, DateTime.Today.ToString("yyyy-MM-dd"));
        if (!Directory.Exists(dayDirectory)) Directory.CreateDirectory(dayDirectory);

        string secondDirectory = Path.Combine(dayDirectory, DateTime.Now.ToString("HHmmss"));
        if (!Directory.Exists(secondDirectory)) Directory.CreateDirectory(secondDirectory);

        return secondDirectory;
    }

    /// <summary>
    /// 删除深度备份历史数据
    /// </summary>
    /// <returns></returns>
    private void DeleteDeepBackupData()
    {
        var directoryList = Directory.GetDirectories(_config.Backup_DeepPath);
        //保留最后三天的数据
        if (directoryList != null && directoryList.Count() > 3)
        {
            directoryList.OrderByDescending(t=>t).Skip(3).ToList().ForEach(t => Directory.Delete(t, true));
        }
    }
    #endregion
}
