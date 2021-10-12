using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AddBinHeader
{
    class BinHeader
    {
        public const byte LENGTH = 128;
        //Struct as same as embedded code typedef struct
        private byte[] bin_name = new byte[104]; //bin name
        private uint fv; //Firmware version
        private uint hv; //Hardware version;
        private uint bin_size; //Bin Size;
        private uint bin_start_offset;
        private uint bin_crc32;  //Unencrypted firmware CRC32
        private uint bin_header_crc32;// Above 124byte CRC
        //
        private byte[] bin_header = new byte[LENGTH];

        public BinHeader()
        {
            byte i;
            //Bin name
            for (i = 0; i < bin_name.Length; i++)
            {
                bin_name[i] = (byte)0;
            }
            //Software version
            fv = 0;
            //Hardware version
            hv = 0;
            //Bin size;
            bin_size = 0;
            //Bin start offset
            bin_start_offset = 0;
            //Bin CRC32
            bin_crc32 = 0;
            //Bin header CRC32
            bin_header_crc32 = 0;
        }
        public byte[] GetBinHeader()
        {
            uint i = (uint)bin_name.Length;

            //Copy Bin name
            Array.Copy(bin_name, bin_header, i);

            //Little-Endian
            //Shitf Firmware version
            bin_header[i++] = (byte)(fv >> 0);
            bin_header[i++] = (byte)(fv >> 8);
            bin_header[i++] = (byte)(fv >> 16);
            bin_header[i++] = (byte)(fv >> 24);
            //Shitf Hardware version
            bin_header[i++] = (byte)(hv >> 0);
            bin_header[i++] = (byte)(hv >> 8);
            bin_header[i++] = (byte)(hv >> 16);
            bin_header[i++] = (byte)(hv >> 24);
            //Shitf Bin size
            bin_header[i++] = (byte)(bin_size >> 0);
            bin_header[i++] = (byte)(bin_size >> 8);
            bin_header[i++] = (byte)(bin_size >> 16);
            bin_header[i++] = (byte)(bin_size >> 24);
            //Shitf Bin start offset
            bin_header[i++] = (byte)(bin_start_offset >> 0);
            bin_header[i++] = (byte)(bin_start_offset >> 8);
            bin_header[i++] = (byte)(bin_start_offset >> 16);
            bin_header[i++] = (byte)(bin_start_offset >> 24);
            //Shitf Bin CRC32
            bin_header[i++] = (byte)(bin_crc32 >> 0);
            bin_header[i++] = (byte)(bin_crc32 >> 8);
            bin_header[i++] = (byte)(bin_crc32 >> 16);
            bin_header[i++] = (byte)(bin_crc32 >> 24);
            //Calculate bin header CRC32
            bin_header_crc32 = crc32.UpdateCRC32(0xffffffff, bin_header, bin_header.Length-sizeof(uint));
            //Shitf Bin header CRC32
            bin_header[i++] = (byte)(bin_header_crc32 >> 0);
            bin_header[i++] = (byte)(bin_header_crc32 >> 8);
            bin_header[i++] = (byte)(bin_header_crc32 >> 16);
            bin_header[i++] = (byte)(bin_header_crc32 >> 24);

            return bin_header;
        }
        public void SetBinName(string str_bin_name)
        {
            byte i;
            char[] char_array;

            char_array = str_bin_name.ToCharArray();

            if (char_array.Length < bin_name.Length)
            {
                //Save bin file name
                for (i = 0; i < char_array.Length; i++)
                {
                    bin_name[i] = (byte)char_array[i];
                }
            }
            else
            {
                Console.WriteLine("Bin name length %d too long", char_array.Length);
            }
        }
        public void SetFirmwareVersion(string str_fv)
        {
            string[] str_array_temp;

            str_array_temp = str_fv.Split('.');

            if (str_array_temp.Length == 2)
            {
                fv |= UInt32.Parse(str_array_temp[0]) << 4;
                fv |= UInt32.Parse(str_array_temp[1]) << 0;
            }
            else
            {
                Console.WriteLine("Firmware version %s invalid example:1.0", str_fv);
            }
        }
        public void SetHardwareVersion(string str_hv)
        {
            string[] str_array_temp;

            str_array_temp = str_hv.Split('.');

            if (str_array_temp.Length == 2)
            {
                hv |= UInt32.Parse(str_array_temp[0]) << 4;
                hv |= UInt32.Parse(str_array_temp[1]) << 0;
            }
            else
            {
                Console.WriteLine("Hardware version %s invalid example:1.0", str_hv);
            }
        }
        public void SetBinSize(uint ibin_size)
        {
            bin_size = ibin_size;
        }
        public void SetBinStartOffset(uint ibin_start_offset)
        {
            bin_start_offset = ibin_start_offset;
        }
        public void SetBinCRC32(uint icrc32)
        {
            bin_crc32 = icrc32;
        }
    }
}
