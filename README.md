# AddBinHeader

A small C# command-line utility that prepends/appends a 128-byte binary
header (with CRC32) to firmware images, and merges binaries for flashing.

## Why it exists
Embedded firmware often needs a fixed header so the bootloader can validate
size and integrity. This tool generates and attaches that header, and
verifies the CRC32 on merge.

## Usage
