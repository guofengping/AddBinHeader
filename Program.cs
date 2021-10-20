using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace AddBinHeader
{
    class Program
    {
        static string Folderpath;
        static void Main(string[] args)
        {
            Folderpath = Path.GetDirectoryName(System.Reflection.Assembly.GetEntryAssembly().Location);

            if (args.Length <= 3)
            {
                if (args.Length == 3)
                {
                    MergeBin.setBinFilepath(args[0], Folderpath);
                    MergeBin.c_bin_header.SetBinName(args[0]);
                    MergeBin.c_bin_header.SetHardwareVersion(args[1]);
                    MergeBin.c_bin_header.SetFirmwareVersion(args[2]);

                    Console.WriteLine("Bin file name:" + args[0]);
                    Console.WriteLine("Hardware Version:" + args[1]);
                    Console.WriteLine("Firmware Version:" + args[2]);
                }
                if (args.Length == 2)
                {
                    MergeBin.setBinFilepath(args[0], Folderpath);
                    MergeBin.c_bin_header.SetBinName(args[0]);
                    MergeBin.c_bin_header.SetHardwareVersion(args[1]);

                    Console.WriteLine("Bin file name:" + args[0]);
                    Console.WriteLine("Hardware Version:" + args[1]);
                }
                else if (args.Length == 1)
                {
                    MergeBin.setBinFilepath(args[0], Folderpath);
                    MergeBin.c_bin_header.SetBinName(args[0]);

                    Console.WriteLine("Bin file name:" + args[0]);
                }
                else
                {
                    MergeBin.setBinFilepath(Folderpath);
                    Console.WriteLine("Default: file name");
                }

                if (MergeBin.MergeBinHeaderAndBody() == true)
                {
                    Console.WriteLine("Completed");
                }
            }
            else if (args.Length > 2)
            {
                Console.WriteLine("First bin name Example:Deity_Pocket_Wireless_Pro_CB_App_Update");
                Console.WriteLine("Second hardware version Example:1.0");
                Console.WriteLine("Argument must one two or zero");
            }
        }
    }
}
