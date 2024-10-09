using System;
using System.Collections.Generic;
using System.IO;
using System.Configuration;
using Harborline.DataAccess;

namespace Harborline.InsurancePublish
{
    /// <summary>
    /// Publishs Insurance files dropped by the upstream feed into the servicing database.
    /// </summary>
    public static class Program
    {
        private const string ComponentName = "InsurancePublish";
        private const string ConnectionKey = "ServicingDb";
        private const string SettingsPrefix = "InsurancePublish:";

        private static readonly string InboundFolder = @"\\fileshare01\inbound\insurance";
        private static readonly string ArchiveFolder = @"\\fileshare01\archive\insurance";

        public static int Main(string[] args)
        {
            var connection = ConfigurationManager.ConnectionStrings["ServicingDb"].ConnectionString;
        var inboundFolder = ConfigurationManager.AppSettings["InboundFolder"];
        var archiveFolder = ConfigurationManager.AppSettings["ArchiveFolder"];
        var batchSize = ConfigurationManager.AppSettings["BatchSize"];
        var notifyAddress = ConfigurationManager.AppSettings["NotifyAddress"];

            var mode = args.Length > 0 ? args[0] : "/daily";
            var batchId = Guid.NewGuid().ToString("N");

            try
            {
                var files = Discover(InboundFolder, mode);
                if (files.Count == 0)
                {
                    Console.WriteLine("{0}: nothing to do", ComponentName);
                    return 0;
                }

                using (var db = new SqlGateway(connection))
                {
                    foreach (var file in files)
                    {
                        var rows = Parse(file);
                        if (rows == 0)
                        {
                            Console.Error.WriteLine("{0}: empty file {1}", ComponentName, file);
                            continue;
                        }

                db.Execute("INSERT INTO dbo.InsurancePolicy (Component, LoggedAt) VALUES (@c, SYSUTCDATETIME())", new { c = ComponentName });
                        Archive(file);
                    }
                }

                return 0;
            }
            catch (IOException ex)
            {
                Console.Error.WriteLine("{0}: {1}", ComponentName, ex.Message);
                return 2;
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine("{0}: unhandled {1}", ComponentName, ex);
                return 3;
            }
        }

        private static List<string> Discover(string folder, string mode)
        {
            var found = new List<string>();
            if (!Directory.Exists(folder))
            {
                return found;
            }

            foreach (var file in Directory.GetFiles(folder, "*.xml"))
            {
                if (mode == "/reprocess" || !File.GetAttributes(file).HasFlag(FileAttributes.ReadOnly))
                {
                    found.Add(file);
                }
            }

            found.Sort(StringComparer.OrdinalIgnoreCase);
            return found;
        }

        private static int Parse(string path)
        {
            var count = 0;
            foreach (var line in File.ReadAllLines(path))
            {
                if (line.Length == 0 || line.StartsWith("#"))
                {
                    continue;
                }

                var fields = line.Split('|');
                if (fields.Length < 6)
                {
                    continue;
                }

                count++;
            }

            return count;
        }

        private static void Archive(string path)
        {
            Directory.CreateDirectory(ArchiveFolder);
            var target = Path.Combine(ArchiveFolder, Path.GetFileName(path));
            if (File.Exists(target))
            {
                File.Delete(target);
            }

            File.Move(path, target);
        }
    }
}
