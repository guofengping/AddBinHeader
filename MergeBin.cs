using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace AddBinHeader
{
    class MergeBin
    {
        //static string bin_file_name = "Deity_Connect_Pocket_Wireless_Pro_TX_Update";//Default
        static string bin_file_name = "Deity_Connect_Pocket_Wireless_Pro_CB_Boot_Update";//Default

        public static bool download_firmware = false;

        static string pathStringMergeBin = "";
        public static BinHeader c_bin_header = new BinHeader();

        static byte[] FileToByteArray(string fileName)
        {
            byte[] buff = null;
            FileStream fs = new FileStream(fileName,
                                           FileMode.Open,
                                           FileAccess.Read);
            BinaryReader br = new BinaryReader(fs);
            long numBytes = new FileInfo(fileName).Length;
            buff = br.ReadBytes((int)numBytes);

            fs.Close();
            return buff;
        }
        public static void setBinFilepath(string iFolderpath)
        {
            pathStringMergeBin = Path.Combine(iFolderpath, bin_file_name);
            pathStringMergeBin += ".bin";
        }
        public static void setBinFilepath(string bin_name, string iFolderpath)
        {
            bin_file_name = bin_name;
            pathStringMergeBin = Path.Combine(iFolderpath, bin_file_name);
            pathStringMergeBin += ".bin";
        }

        public static bool MergeBinHeaderAndBody()
        {
            byte[] bin_header;
            byte[] bin_body;
            byte[] bin_body_aligend;

            bool ret = false;
            uint i = 0;

            if (File.Exists(pathStringMergeBin))
            {
                bin_body = FileToByteArray(pathStringMergeBin);

                //Bin file 128 byte aligned
                if (bin_body.Length % 128 == 0)
                {
                    bin_body_aligend = bin_body;
                }
                else
                {
                    bin_body_aligend = new byte[bin_body.Length + 128 - bin_body.Length % 128];

                    Array.Copy(bin_body, bin_body_aligend, bin_body.Length);

                    for (i = 0; i < 128 - bin_body.Length % 128; i++)
                    {
                        bin_body_aligend[bin_body.Length + i] = (byte)255;
                    }
                }

                c_bin_header.SetBinSize((uint)bin_body_aligend.Length);
                c_bin_header.SetBinCRC32(crc32.UpdateCRC32(0xffffffff, bin_body_aligend, bin_body_aligend.Length));
                c_bin_header.SetBinHeaderCRC32(crc32.UpdateCRC32(0xffffffff, c_bin_header.GetBinHeader(), BinHeader.LENGHT-sizeof(uint)));

                //Get bin_body_aligend header byte array and Calculate bin_body_aligend header CRC32
                bin_header = c_bin_header.GetBinHeader();

                // Check that the file doesn't already exist. If it doesn't exist, create
                // DANGER: System.IO.File.Create will overwrite the file if it already exists.
                if (File.Exists(pathStringMergeBin))
                {
                    Console.WriteLine("File \"{0}\" already exists.Auto delet", pathStringMergeBin);
                    File.Delete(pathStringMergeBin);
                }

                FileStream fs = new FileStream(pathStringMergeBin,
                        FileMode.CreateNew,
                        FileAccess.Write);

                using (BinaryWriter binFileWriter = new BinaryWriter(fs))
                {
                    //Save bin_body_aligend header 
                    binFileWriter.Write(bin_header);
                    //Save bin_body_aligend body
                    binFileWriter.Write(bin_body_aligend);

                    binFileWriter.Flush();
                    binFileWriter.Close();
                }
                fs.Close();

                ret = true;
            }
            else
            {
                Console.WriteLine("File \"{0}\" not exists", pathStringMergeBin);
            }
            return ret;
        }
    }
}
