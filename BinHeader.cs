using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Runtime.InteropServices;

namespace AddBinHeader
{
#if false
    //C# Union
    [StructLayout(LayoutKind.Explicit, Size = 128)]
    struct BIN_HEADER
    {
        [FieldOffset(0)]
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 128)]
        byte[] array;

        [FieldOffset(0)]
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 104)]
        public byte[] bin_name;
        [FieldOffset(104)]
        public uint fv;
        [FieldOffset(108)]
        public uint hv;
        [FieldOffset(112)]
        public uint bin_size;
        [FieldOffset(116)]
        public uint bin_start_offset;
        [FieldOffset(120)]
        public uint bin_crc32;
        [FieldOffset(124)]
        public uint bin_header_crc32;
    };
#endif
    class BinHeader
    {
        public const byte LENGHT = 128;

        private const byte I_BIN_NAME = 0;//Index bin name
        private const byte I_FV = 104;//Index Software version
        private const byte I_HV = 108;//Index Hardware version
        private const byte I_BIN_SIZE = 112;//Index Bin size;
        private const byte I_BIN_START_OFFSET = 116;//Index Bin start offset
        private const byte I_BIN_CRC32 = 120;//Index Bin CRC32
        private const byte I_BIN_HEADER_CRC32 = 124;//Index Bin header CRC32

        private byte[] bin_header = new byte[LENGHT];

        public BinHeader()
        {
            byte i;
            //Clear Bin header
            for (i = 0; i < bin_header.Length; i++)
            {
                bin_header[i] = (byte)0;
            }
        }
        public BinHeader(byte [] i_bin_header)
        {
            //Copy Bin header
            Array.Copy(i_bin_header, bin_header, bin_header.Length);
        }


        //Set function
        public void SetBinHeader(byte[] i_bin_header)
        {
            //Copy Bin header
            Array.Copy(i_bin_header, bin_header, bin_header.Length);
        }
        public void SetBinName(string str_bin_name)
        {
            byte i;
            char[] char_array;

            char_array = str_bin_name.ToCharArray();

            if (char_array.Length < bin_header.Length)
            {
                //Save bin file name
                for (i = 0; i < char_array.Length; i++)
                {
                    bin_header[i] = (byte)char_array[i];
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
                bin_header[I_FV] |= (byte)(UInt32.Parse(str_array_temp[0]) << 4);
                bin_header[I_FV] |= (byte)(UInt32.Parse(str_array_temp[1]) << 0);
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
                bin_header[I_HV] |= (byte)(UInt32.Parse(str_array_temp[0]) << 4);
                bin_header[I_HV] |= (byte)(UInt32.Parse(str_array_temp[1]) << 0);
            }
            else
            {
                Console.WriteLine("Hardware version %s invalid example:1.0", str_hv);
            }
        }
        public void SetBinSize(uint ibin_size)
        {
            bin_header[I_BIN_SIZE + 0] = (byte)(ibin_size >> 0);
            bin_header[I_BIN_SIZE + 1] = (byte)(ibin_size >> 8);
            bin_header[I_BIN_SIZE + 2] = (byte)(ibin_size >> 16);
            bin_header[I_BIN_SIZE + 3] = (byte)(ibin_size >> 24);
        }
        public void SetBinStartOffset(uint ibin_start_offset)
        {
            bin_header[I_BIN_START_OFFSET + 0] = (byte)(ibin_start_offset >> 0);
            bin_header[I_BIN_START_OFFSET + 1] = (byte)(ibin_start_offset >> 8);
            bin_header[I_BIN_START_OFFSET + 2] = (byte)(ibin_start_offset >> 16);
            bin_header[I_BIN_START_OFFSET + 3] = (byte)(ibin_start_offset >> 24);
        }
        public void SetBinCRC32(uint icrc32)
        {
            bin_header[I_BIN_CRC32 + 0] = (byte)(icrc32 >> 0);
            bin_header[I_BIN_CRC32 + 1] = (byte)(icrc32 >> 8);
            bin_header[I_BIN_CRC32 + 2] = (byte)(icrc32 >> 16);
            bin_header[I_BIN_CRC32 + 3] = (byte)(icrc32 >> 24);
        }
        public void SetBinHeaderCRC32(uint icrc32)
        {
            bin_header[I_BIN_HEADER_CRC32 + 0] = (byte)(icrc32 >> 0);
            bin_header[I_BIN_HEADER_CRC32 + 1] = (byte)(icrc32 >> 8);
            bin_header[I_BIN_HEADER_CRC32 + 2] = (byte)(icrc32 >> 16);
            bin_header[I_BIN_HEADER_CRC32 + 3] = (byte)(icrc32 >> 24);
        }
        //Get funtion
        public byte[] GetBinHeader()
        {
            return bin_header;
        }
        public string GetBinName()
        {
            byte i;
            string ret;

            char[] temp = new char[105];

            //Save bin file name
            for (i = 0; i < I_FV; i++)
            {
                temp[i] = (char)bin_header[i];
                if (temp[i] == (char)0)
                {
                    break;
                }
            }
            temp[i] = (char)0;
            char[] new_char = new char[i];

            Array.Copy(temp,new_char,i);
            ret = new string((char[])new_char);

            return ret;
        }
        public string GetFirmwareVersion()
        {
            string str_temp;

            str_temp = (bin_header[I_FV] >> 4).ToString() + "." + (bin_header[I_FV] & 0x0f).ToString();
            return str_temp;
        }
        public string GetHardwareVersion()
        {
            string str_temp;

            str_temp = (bin_header[I_HV] >> 4).ToString() + "." + (bin_header[I_HV] & 0x0f).ToString();
            return str_temp;
        }
        public uint GetBinSize()
        {
            uint ret = 0;

            ret |= (uint)(bin_header[I_BIN_SIZE + 0] << 0);
            ret |= (uint)(bin_header[I_BIN_SIZE + 1] << 8);
            ret |= (uint)(bin_header[I_BIN_SIZE + 2] << 16);
            ret |= (uint)(bin_header[I_BIN_SIZE + 3] << 24);

            return ret;
        }
        public uint GetBinStartOffset()
        {
            uint ret = 0;

            ret |= (uint)(bin_header[I_BIN_START_OFFSET + 0] << 0);
            ret |= (uint)(bin_header[I_BIN_START_OFFSET + 1] << 8);
            ret |= (uint)(bin_header[I_BIN_START_OFFSET + 2] << 16);
            ret |= (uint)(bin_header[I_BIN_START_OFFSET + 3] << 24);

            return ret;
        }
        public uint GetBinCRC32()
        {
            uint ret = 0;

            ret |= (uint)(bin_header[I_BIN_CRC32 + 0] << 0);
            ret |= (uint)(bin_header[I_BIN_CRC32 + 1] << 8);
            ret |= (uint)(bin_header[I_BIN_CRC32 + 2] << 16);
            ret |= (uint)(bin_header[I_BIN_CRC32 + 3] << 24);

            return ret;
        }
        public uint GetBinHeaderCRC32()
        {
            uint ret = 0;

            ret |= (uint)(bin_header[I_BIN_HEADER_CRC32 + 0] << 0);
            ret |= (uint)(bin_header[I_BIN_HEADER_CRC32 + 1] << 8);
            ret |= (uint)(bin_header[I_BIN_HEADER_CRC32 + 2] << 16);
            ret |= (uint)(bin_header[I_BIN_HEADER_CRC32 + 3] << 24);

            return ret;
        }
    }
}
