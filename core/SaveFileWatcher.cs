using System.Collections.ObjectModel;
using System.Text.RegularExpressions;
using CommunityToolkit.Mvvm.ComponentModel;

namespace DRSTCore;

public partial class SaveFileWatcher : ObservableObject
{
    public static readonly string FilePattern = "filech*";
    public static readonly string IniFilename = "dr.ini";
    [GeneratedRegex(@"^(filech(\d)_([012]))(?:_(\d+))?$")]
    public static partial Regex FileNameRegex();
    public SaveFileWatcher()
    {
        mainWatcher = new()
        {
            Filter = FilePattern,
            Path = string.Empty,
        };
        mainWatcher.Changed += WatcherChanged;
        mainWatcher.Created += WatcherChanged;
        mainWatcher.Deleted += WatcherChanged;
        rmi = new();
        saves = [];
    }
    public async Task Init()
    {
        if (WatchDirectory != string.Empty)
            RefreshInfo();
    }
    ~SaveFileWatcher()
    {
        if (mainWatcher != null)
        {
            mainWatcher.Changed -= WatcherChanged;
            mainWatcher.Created -= WatcherChanged;
            mainWatcher.Deleted -= WatcherChanged;
            mainWatcher.Dispose();
        }
        Saves?.Clear();
    }
    public void UpdateFileInfo(string filename, string? name = null)
    {
        Console.WriteLine("Called UFI w/ {0} {1}", filename, name);
        name ??= Path.GetFileName(filename);
        var changed = Saves.FirstOrDefault(f => f.OriginalFileName == name);
        if (changed == null)
            return;
        int ind = Saves.IndexOf(changed);
        changed = new(filename, rmi, BackupDirectory);
        changed.MakeBackup(BackupDirectory);
        Saves[ind].CopyFrom(changed);
        Console.WriteLine("Changed Save: {0}", changed);
    }
    private void WatcherChanged(object sender, FileSystemEventArgs args)
    {
        try
        {
            mainWatcher.EnableRaisingEvents = false;
            // Saves.Remove(Saves.First())
            // do the thang
            if ((args.ChangeType & (WatcherChangeTypes.Created | WatcherChangeTypes.Deleted)) != 0)
                RefreshInfo();
            UpdateFileInfo(args.FullPath, args.Name);
        }
        finally
        {
            mainWatcher.EnableRaisingEvents = true;
        }
    }
    public void RefreshInfo()
    {
        // only run when WatchDirectory is set or updated
        if (!Directory.Exists(WatchDirectory))
        {
            Console.WriteLine("watch directory doesn't exists");
            return;
        }
        //! backupdirectory must be set before watchdirectory in order for this to work
        var saves = Directory
            .GetFiles(WatchDirectory, FilePattern)
            .Select(f => new SaveFileInfo(f, rmi, BackupDirectory))
            .Where(s => s.FileExists);
        foreach (var save in saves)
        {
            if (save.Backups.Count == 0)
                save.MakeBackup(BackupDirectory);
        }
        var backups = Directory
            .GetDirectories(
                BackupDirectory,
                FilePattern,
                SearchOption.TopDirectoryOnly)
            .Select(d => new SaveFileInfo(d, rmi, BackupDirectory));
        var allSaves = saves
            .Concat(backups)
            .GroupBy(s => s.OriginalFileName)
            .Select(sg => sg.First())
            .OrderBy(s => s.Chapter)
            .ThenBy(s => s.Slot)
            .Where(s => s.Slot != -1);
        BackupSizes = allSaves.Sum(s => s.BackupSize);
        Saves = new ObservableCollection<SaveFileInfo>(allSaves);
    }
    private readonly RoomMapper rmi;
    private readonly FileSystemWatcher mainWatcher;
    [ObservableProperty]
    private ObservableCollection<SaveFileInfo> saves;
    [ObservableProperty]
    private long backupSizes = 0;
    public bool IsEnabled
    {
        get { return mainWatcher.EnableRaisingEvents; }
        set
        {
            mainWatcher.EnableRaisingEvents = value;
            OnPropertyChanged(nameof(IsEnabled));
        }
    }

    public string WatchDirectory
    {
        get { return mainWatcher.Path; }
        set { mainWatcher.Path = value; }
    }
    public string BackupDirectory { get; set; } = string.Empty;
}