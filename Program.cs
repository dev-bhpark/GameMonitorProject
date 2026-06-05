using System.Diagnostics;
using System.Runtime.Versioning;
using System.Management;

[SupportedOSPlatform("windows")]

class App
{
    // Function to get the total amount of RAM
    static double GetTotalRam()
    {
        // query to get a "TotalPhysicalMemory" from "Win32_ComputerSystem" object
        string query = "SELECT TotalPhysicalMemory FROM Win32_ComputerSystem";
        /*
            ManagementObjectSearcher(string queryString);

        */
        using ManagementObjectSearcher searcher = new ManagementObjectSearcher(query);

        // for loop that loops through searcher.Get()
        foreach (ManagementObject obj in searcher.Get())
        {
            // from the loop gets "TotalPhysicalMemory"
            ulong bytes = (ulong)obj["TotalPhysicalMemory"];
            // return bytes as gigabytes.
            return bytes / 1024.0 / 1024.0 / 1024.0;
        }
        return 0;
    }
    static void Main()
    {
        // CPU counter 
        using PerformanceCounter cpuCounter = new PerformanceCounter("Processor", "% Processor Time", "_Total");
        // RAM Process counter
        using PerformanceCounter availableGB = new PerformanceCounter("Memory", "Available MBytes");
        // Get total ram
        double totalRam = GetTotalRam();

        while (true)
        {
            // Get the CPU value
            double cpuUsage = cpuCounter.NextValue();
            // Get available RAM
            double availableRam = availableGB.NextValue() / 1024;


            // Clear the console and write the data
            Console.Clear();
            Console.WriteLine($"CPU Usage: {cpuUsage:F2}%");
            Console.WriteLine($"RAM Usage: {(totalRam - availableRam) / totalRam * 100:F2}%");
            Console.WriteLine($"Available RAM: {availableRam:F2} GB");
            Console.WriteLine($"Total RAM: {totalRam:F2} GB");

            Console.WriteLine();
            Process[] processList = Process.GetProcesses();
            foreach (Process p in processList)
            {
                try
                {
                    double ramUsageMB = p.WorkingSet64 / 1024.0 / 1024.0;

                    if (ramUsageMB > 100.0)
                    {
                        Console.WriteLine($"{p.ProcessName,-50} \t| RAM Usage: {ramUsageMB:F2} MB");
                    }
                }
                catch
                {
                    continue;
                }
            }

            Thread.Sleep(1000);
        }
    }
}
