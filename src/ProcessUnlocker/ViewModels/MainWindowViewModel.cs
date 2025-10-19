using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Management;
using Avalonia.Controls;
using CommunityToolkit.Mvvm.ComponentModel;
using ProcessUnlocker.Models;

namespace ProcessUnlocker.ViewModels;

public partial class MainWindowViewModel : ViewModelBase
{
    private const string testProcess = "D:\\Games\\ppsspp_win\\PPSSPPWindows64.exe";

    [ObservableProperty] private ListBox _processes = new();

    public MainWindowViewModel()
    {
        UpdateProcesses();
    }

    private void UpdateProcesses()
    {
        Processes.ItemsSource = GetProcessesByFilePath(testProcess);
    }

    private static List<ProcessInfo> GetProcessesByFilePath(string filePath)
    {
        var collection = new List<ProcessInfo>();

        using var searcher = new ManagementObjectSearcher("SELECT * FROM Win32_Process");
        using var results = searcher.Get();

        foreach (ManagementObject process in results)
        {
            var executablePath = process["ExecutablePath"]?.ToString();

            if (!string.IsNullOrEmpty(executablePath) &&
                string.Equals(executablePath, filePath, StringComparison.OrdinalIgnoreCase))
            {
                var processInfo = new ProcessInfo
                {
                    Id = (uint)process["ProcessId"],
                    Name = process["Name"]?.ToString(),
                    Path = executablePath
                };

                collection.Add(processInfo);
            }
        }

        return collection;
    }

    public void KillProcess()
    {
        if (Processes.SelectedItems.Count == 0)
            return;

        foreach (ProcessInfo item in Processes.SelectedItems)
        {
            if (!File.Exists(item.Path)) continue;

            var process = Process.GetProcessById(Convert.ToInt32(item.Id));

            process.Kill();
            process.WaitForExit();
        }

        UpdateProcesses();
    }

    public void KillAllProcesses()
    {
        if (Processes.Items.Count == 0)
            return;

        foreach (ProcessInfo item in Processes.Items)
        {
            if (!File.Exists(item.Path)) continue;

            var process = Process.GetProcessById(Convert.ToInt32(item.Id));

            process.Kill();
            process.WaitForExit();
        }

        UpdateProcesses();
    }
}