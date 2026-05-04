/* SDL3# - C# Wrapper for SDL3
 *
 * Copyright (c) 2013-2024 Ethan Lee.
 * Copyright (c) 2026 Gritmaniacs
 *
 * This software is provided 'as-is', without any express or implied warranty.
 * In no event will the authors be held liable for any damages arising from
 * the use of this software.
 *
 * Permission is granted to anyone to use this software for any purpose,
 * including commercial applications, and to alter it and redistribute it
 * freely, subject to the following restrictions:
 *
 * 1. The origin of this software must not be misrepresented; you must not
 * claim that you wrote the original software. If you use this software in a
 * product, an acknowledgment in the product documentation would be
 * appreciated but is not required.
 *
 * 2. Altered source versions must be plainly marked as such, and must not be
 * misrepresented as being the original software.
 *
 * 3. This notice may not be removed or altered from any source distribution.
 *
 */

using Microsoft.VisualBasic;
using System;
using System.Dynamic;
using System.IO;
using System.Numerics;
using System.Reflection;
using System.Runtime.InteropServices;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace SDL3;

public static partial class SDL
{
    /// <summary>
    /// SDL_IOStream status, set by a read or write operation.
    /// </summary>
    /// <remarks>This enum is available since SDL 3.2.0.</remarks>
    public enum SDL_IOStatus
        : int
    {
        /// <summary>
        /// Everything is ready (no errors and not EOF).
        /// </summary>
        SDL_IO_STATUS_READY = 0,
        /// <summary>
        /// Read or write I/O error.
        /// </summary>
        SDL_IO_STATUS_ERROR = 1,
        /// <summary>
        /// End of file.
        /// </summary>
        SDL_IO_STATUS_EOF = 2,
        /// <summary>
        /// Non blocking I/O, not ready.
        /// </summary>
        SDL_IO_STATUS_NOT_READY = 3,
        /// <summary>
        /// Tried to write a read-only buffer.
        /// </summary>
        SDL_IO_STATUS_READONLY = 4,
        /// <summary>
        /// Tried to read a write-only buffer.
        /// </summary>
        SDL_IO_STATUS_WRITEONLY = 5
    }

    /// <summary>
    /// Possible `whence` values for SDL_IOStream seeking.
    /// These map to the same "whence" concept that `fseek` or `lseek` use in the
    /// standard C runtime.
    /// </summary>
    /// <remarks>This enum is available since SDL 3.2.0.</remarks>
    public enum SDL_IOWhence
        : int
    {
        /// <summary>
        /// Seek from the beginning of data.
        /// </summary>
        SDL_IO_SEEK_SET = 0,
        /// <summary>
        /// Seek relative to current read point.
        /// </summary>
        SDL_IO_SEEK_CUR = 1,
        /// <summary>
        /// Seek relative to the end of data.
        /// </summary>
        SDL_IO_SEEK_END = 2,
    }

    public const UInt32 SDL_RWOPS_UNKNOWN = 0; /* Unknown stream type */
    public const UInt32 SDL_RWOPS_WINFILE = 1; /* Win32 file */
    public const UInt32 SDL_RWOPS_STDFILE = 2; /* Stdio file */
    public const UInt32 SDL_RWOPS_JNIFILE = 3; /* Android asset */
    public const UInt32 SDL_RWOPS_MEMORY = 4; /* Memory stream */
    public const UInt32 SDL_RWOPS_MEMORY_RO = 5; /* Read-Only memory stream */

    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    public delegate long SDLIOStreamInterfaceSizeCallback(nint userdata);

    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    public delegate long SDLIOStreamInterfaceSeekCallback(
        nint userdata,
        long offset,
        SDL_IOWhence whence
    );

    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    public delegate nint SDLIOStreamInterfaceReadCallback(
        nint userdata,
        nint ptr,
        nint size,
        out SDL_IOStatus status
    );

    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    public delegate nint SDLIOStreamInterfaceWriteCallback(
        nint userdata,
        nint ptr,
        nint size,
        out SDL_IOStatus status
    );

    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    public delegate bool SDLIOStreamInterfaceFlushCallback(
        nint userdata,
        out SDL_IOStatus status
    );

    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    public delegate int SDLIOStreamInterfaceCloseCallback(
        nint userdata
    );

    /// <summary>
    /// The function pointers that drive an SDL_IOStream.
    /// Applications can provide this struct to SDL_OpenIO() to create their own
    /// implementation of SDL_IOStream.This is not necessarily required, as SDL
    /// already offers several common types of I/O streams, via functions like
    /// SDL_IOFromFile() and SDL_IOFromMem().
    /// This structure should be initialized using SDL_INIT_INTERFACE()
    /// </summary>
    /// <remarks>This struct is available since SDL 3.2.0.</remarks>
    [StructLayout(LayoutKind.Sequential)]
    public struct SDL_IOStreamInterface
    {
        /// <summary>
        /// The version of this interface.
        /// </summary>
        public int version;

        /// <summary>
        /// Return the number of bytes in this SDL_IOStream.
        /// </summary>
        public nint size;
        /// <summary>
        /// Seek to `offset` relative to `whence`, one of stdio's whence values:
        /// SDL_IO_SEEK_SET, SDL_IO_SEEK_CUR, SDL_IO_SEEK_END
        /// </summary>
        public nint seek;
        /// <summary>
        /// Read up to `size` bytes from the data stream to the area pointed
        /// at by `ptr`. `size` will always be > 0.
        /// On an incomplete read, you should set `*status` to a value from the
        /// SDL_IOStatus enum. You do not have to explicitly set this on
        /// a complete, successful read.
        /// </summary>
        public nint read;
        /// <summary>
        /// Write exactly `size` bytes from the area pointed at by `ptr`
        /// to data stream. `size` will always be > 0.
        /// On an incomplete write, you should set `*status` to a value from the
        /// SDL_IOStatus enum. You do not have to explicitly set this on
        /// a complete, successful write.
        /// </summary>
        public nint write;
        /// <summary>
        /// If the stream is buffering, make sure the data is written out.
        /// On failure, you should set `*status` to a value from the
        /// SDL_IOStatus enum. You do not have to explicitly set this on
        /// a successful flush.
        /// </summary>
        public nint flush;
        /// <summary>
        /// Close and free any allocated resources.
        /// This does not guarantee file writes will sync to physical media; they
        /// can be in the system's file cache, waiting to go to disk.
        /// The SDL_IOStream is still destroyed even if this fails, so clean up anything
        /// even if flushing buffers, etc, returns an error.
        /// </summary>
        public nint close;

        /* NOTE: This isn't the full structure since
         * the native SDL_RWops contains a hidden union full of
         * internal information and platform-specific stuff depending
         * on what conditions the native library was built with
         */
    }

    /* nint refers to an SDL_IOStream* */
    [DllImport(nativeLibName, EntryPoint = "SDL_IOFromFile", CallingConvention = CallingConvention.Cdecl)]
    private static extern unsafe nint INTERNAL_SDL_IOFromFile(
        byte* file,
        byte* mode
    );

    /// <summary>
    /// Use this function to create a new SDL_IOStream structure for reading from
    /// and/or writing to a named file.
    ///
    /// The `mode` string is treated roughly the same as in a call to the C
    /// library's fopen(), even if SDL doesn't happen to use fopen() behind the
    /// scenes.
    ///
    /// Available `mode` strings:
    ///
    /// - "r": Open a file for reading. The file must exist.
    /// - "w": Create an empty file for writing. If a file with the same name
    ///   already exists its content is erased and the file is treated as a new
    ///   empty file.
    /// - "wx": Create an empty file for writing. If a file with the same name
    ///   already exists, the call fails.
    /// - "a": Append to a file. Writing operations append data at the end of the
    ///   file. The file is created if it does not exist.
    /// - "r+": Open a file for update both reading and writing. The file must
    ///   exist.
    /// - "w+": Create an empty file for both reading and writing. If a file with
    ///   the same name already exists its content is erased and the file is
    ///   treated as a new empty file.
    /// - "w+x": Create an empty file for both reading and writing. If a file with
    ///   the same name already exists, the call fails.
    /// - "a+": Open a file for reading and appending. All writing operations are
    ///   performed at the end of the file, protecting the previous content to be
    ///   overwritten. You can reposition (fseek, rewind) the internal pointer to
    ///   anywhere in the file for reading, but writing operations will move it
    ///   back to the end of file. The file is created if it does not exist.
    /// 
    /// **NOTE**: In order to open a file as a binary file, a "b" character has to
    /// be included in the `mode` string. This additional "b" character can either
    /// be appended at the end of the string (thus making the following compound
    /// modes: "rb", "wb", "ab", "r+b", "w+b", "a+b") or be inserted between the
    /// letter and the "+" sign for the mixed modes ("rb+", "wb+", "ab+").
    /// Additional characters may follow the sequence, although they should have no
    /// effect. For example, "t" is sometimes appended to make explicit the file is
    /// a text file.
    /// 
    /// This function supports Unicode filenames, but they must be encoded in UTF-8
    /// format, regardless of the underlying operating system.
    /// 
    /// In Android, SDL_IOFromFile() can be used to open content:// URIs. As a
    /// fallback, SDL_IOFromFile() will transparently open a matching filename in
    /// the app's `assets`.
    /// 
    /// Closing the SDL_IOStream will close SDL's internal file handle.
    /// 
    /// The following properties may be set at creation time by SDL:
    /// 
    /// - `SDL_PROP_IOSTREAM_WINDOWS_HANDLE_POINTER`: a pointer, that can be cast
    ///   to a win32 `HANDLE`, that this SDL_IOStream is using to access the
    ///   filesystem. If the program isn't running on Windows, or SDL used some
    ///   other method to access the filesystem, this property will not be set.
    /// - `SDL_PROP_IOSTREAM_STDIO_FILE_POINTER`: a pointer, that can be cast to a
    ///   stdio `FILE *`, that this SDL_IOStream is using to access the filesystem.
    ///   If SDL used some other method to access the filesystem, this property
    ///   will not be set. PLEASE NOTE that if SDL is using a different C runtime
    ///   than your app, trying to use this pointer will almost certainly result in
    ///   a crash! This is mostly a problem on Windows; make sure you build SDL and
    ///   your app with the same compiler and settings to avoid it.
    /// - `SDL_PROP_IOSTREAM_FILE_DESCRIPTOR_NUMBER`: a file descriptor that this
    ///   SDL_IOStream is using to access the filesystem.
    /// - `SDL_PROP_IOSTREAM_ANDROID_AASSET_POINTER`: a pointer, that can be cast
    ///   to an Android NDK `AAsset *`, that this SDL_IOStream is using to access
    ///   the filesystem. If SDL used some other method to access the filesystem,
    ///   this property will not be set.
    /// </summary>
    /// <param name="file">A UTF-8 string representing the filename to open.</param>
    /// <param name="mode">An ASCII string representing the mode to be used for opening the file.</param>
    /// <returns>A pointer to the SDL_IOStream structure that is created or NULL on failure; call SDL_GetError() for more information.</returns>
    /// <remarks>This function is available since SDL 3.2.0.</remarks>
    public static unsafe IntPtr SDL_IOFromFile(
        string file,
        string mode
    )
    {
        byte* utf8File = Utf8EncodeHeap(file);
        byte* utf8Mode = Utf8EncodeHeap(mode);
        nint ioStream = INTERNAL_SDL_IOFromFile(
            utf8File,
            utf8Mode
        );
        Marshal.FreeHGlobal((nint)utf8Mode);
        Marshal.FreeHGlobal((nint)utf8File);
        return ioStream;
    }

    /// <summary>
    /// Use this function to prepare a read-write memory buffer for use with
    /// SDL_IOStream.
    /// 
    /// This function sets up an SDL_IOStream struct based on a memory area of a
    /// certain size, for both read and write access.
    /// 
    /// This memory buffer is not copied by the SDL_IOStream; the pointer you
    /// provide must remain valid until you close the stream.
    /// 
    /// If you need to make sure the SDL_IOStream never writes to the memory
    /// buffer, you should use SDL_IOFromConstMem() with a read-only buffer of
    /// memory instead.
    /// 
    /// The following properties will be set at creation time by SDL:
    /// 
    /// - `SDL_PROP_IOSTREAM_MEMORY_POINTER`: this will be the `mem` parameter that
    ///   was passed to this function.
    /// - `SDL_PROP_IOSTREAM_MEMORY_SIZE_NUMBER`: this will be the `size` parameter
    ///   that was passed to this function.
    /// 
    /// Additionally, the following properties are recognized:
    /// 
    /// - `SDL_PROP_IOSTREAM_MEMORY_FREE_FUNC_POINTER`: if this property is set to
    ///   a non-NULL value it will be interpreted as a function of SDL_free_func
    ///   type and called with the passed `mem` pointer when closing the stream. By
    ///   default it is unset, i.e., the memory will not be freed.
    /// </summary>
    /// <param name="mem">A pointer to a buffer to feed an SDL_IOStream stream.</param>
    /// <param name="size">The buffer size, in bytes.</param>
    /// <returns>A pointer to a new SDL_IOStream structure or NULL on failure; call SDL_GetError() for more information.</returns>
    /// <remarks>This function is available since SDL 3.2.0.</remarks>
    [DllImport(nativeLibName, CallingConvention = CallingConvention.Cdecl)]
    public static extern nint SDL_IOFromMem(nint mem, nint size);

    /// <summary>
    ///  Use this function to prepare a read-only memory buffer for use with
    ///  SDL_IOStream.
    /// 
    ///  This function sets up an SDL_IOStream struct based on a memory area of a
    ///  certain size. It assumes the memory area is not writable.
    /// 
    ///  Attempting to write to this SDL_IOStream stream will report an error
    ///  without writing to the memory buffer.
    /// 
    ///  This memory buffer is not copied by the SDL_IOStream; the pointer you
    ///  provide must remain valid until you close the stream.
    /// 
    ///  If you need to write to a memory buffer, you should use SDL_IOFromMem()
    ///  with a writable buffer of memory instead.
    /// 
    ///  The following properties will be set at creation time by SDL:
    /// 
    ///  - `SDL_PROP_IOSTREAM_MEMORY_POINTER`: this will be the `mem` parameter that
    ///    was passed to this function.
    ///  - `SDL_PROP_IOSTREAM_MEMORY_SIZE_NUMBER`: this will be the `size` parameter
    ///    that was passed to this function.
    /// 
    ///  Additionally, the following properties are recognized:
    /// 
    ///  - `SDL_PROP_IOSTREAM_MEMORY_FREE_FUNC_POINTER`: if this property is set to
    ///    a non-NULL value it will be interpreted as a function of SDL_free_func
    ///    type and called with the passed `mem` pointer when closing the stream. By
    ///    default it is unset, i.e., the memory will not be freed.
    /// </summary>
    /// <param name="mem">A pointer to a read-only buffer to feed an SDL_IOStream stream.</param>
    /// <param name="size">The buffer size, in bytes.</param>
    /// <returns>A pointer to a new SDL_IOStream structure or NULL on failure; call SDL_GetError() for more information.</returns>
    /// <remarks>This function is available since SDL 3.2.0.</remarks>
    [DllImport(nativeLibName, CallingConvention = CallingConvention.Cdecl)]
    public static extern nint SDL_IOFromConstMem(nint mem, nint size);

    /// <summary>
    /// Use this function to get the size of the data stream in an SDL_IOStream.
    /// </summary>
    /// <param name="context">The SDL_IOStream to get the size of the data stream from.</param>
    /// <returns>
    /// The size of the data stream in the SDL_IOStream on success or a
    /// negative error code on failure; call SDL_GetError() for more
    /// information.
    /// </returns>
    /// <remarks>This function is available since SDL 3.2.0.</remarks>
    [DllImport(nativeLibName, CallingConvention = CallingConvention.Cdecl)]
    public static extern long SDL_GetIOSize(nint context);

    /// <summary>
    ///  Seek within an SDL_IOStream data stream.
    /// 
    ///  This function seeks to byte `offset`, relative to `whence`.
    /// 
    ///  `whence` may be any of the following values:
    /// 
    ///  - `SDL_IO_SEEK_SET`: seek from the beginning of data
    ///  - `SDL_IO_SEEK_CUR`: seek relative to current read point
    ///  - `SDL_IO_SEEK_END`: seek relative to the end of data
    /// 
    ///  If this stream can not seek, it will return -1.
    /// </summary>
    /// <param name="context">A pointer to an SDL_IOStream structure.</param>
    /// <param name="offset">An offset in bytes, relative to `whence` location; can be negative.</param>
    /// <param name="whence">Any of `SDL_IO_SEEK_SET`, `SDL_IO_SEEK_CUR`, `SDL_IO_SEEK_END`.</param>
    /// <returns>The final offset in the data stream after the seek or -1 on failure; call SDL_GetError() for more information.</returns>
    /// <remarks>This function is available since SDL 3.2.0.</remarks>
    [DllImport(nativeLibName, CallingConvention = CallingConvention.Cdecl)]
    public static extern long SDL_SeekIO(
        nint context,
        long offset,
        SDL_IOWhence whence
    );

    /// <summary>
    /// Determine the current read/write offset in an SDL_IOStream data stream.
    /// 
    /// SDL_TellIO is actually a wrapper function that calls the SDL_IOStream's
    /// `seek` method, with an offset of 0 bytes from `SDL_IO_SEEK_CUR`, to
    /// simplify application development.
    /// </summary>
    /// <param name="context">An SDL_IOStream data stream object from which to get the current offset.</param>
    /// <returns>The current offset in the stream, or -1 if the information can not be determined.</returns>
    /// <remarks>This function is available since SDL 3.2.0.</remarks>
    [DllImport(nativeLibName, CallingConvention = CallingConvention.Cdecl)]
    public static extern long SDL_TellIO(nint context);

    [DllImport(nativeLibName, CallingConvention = CallingConvention.Cdecl)]
    public static extern nint SDL_ReadIO(
        nint context,
        nint ptr,
        nint size
    );

    /* context refers to an SDL_RWops*, ptr refers to a const void*.
     * Only available in SDL 2.0.10 or higher.
     */
    [DllImport(nativeLibName, CallingConvention = CallingConvention.Cdecl)]
    public static extern long SDL_WriteIO(
        nint context,
        nint ptr,
        nint size
    );

    /* Read endian functions */

    [DllImport(nativeLibName, CallingConvention = CallingConvention.Cdecl)]
    public static extern bool SDL_ReadU8(nint src, out byte value);

    [DllImport(nativeLibName, CallingConvention = CallingConvention.Cdecl)]
    public static extern bool SDL_ReadU16LE(nint src, out UInt16 value);

    [DllImport(nativeLibName, CallingConvention = CallingConvention.Cdecl)]
    public static extern bool SDL_ReadU16BE(nint src, out UInt16 value);

    [DllImport(nativeLibName, CallingConvention = CallingConvention.Cdecl)]
    public static extern bool SDL_ReadU32LE(nint src, out UInt32 value);

    [DllImport(nativeLibName, CallingConvention = CallingConvention.Cdecl)]
    public static extern bool SDL_ReadU32BE(nint src, out UInt32 value);

    [DllImport(nativeLibName, CallingConvention = CallingConvention.Cdecl)]
    public static extern bool SDL_ReadU64LE(nint src, out UInt64 value);

    [DllImport(nativeLibName, CallingConvention = CallingConvention.Cdecl)]
    public static extern bool SDL_ReadU64BE(nint src, out UInt64 value);

    /* Write endian functions */

    [DllImport(nativeLibName, CallingConvention = CallingConvention.Cdecl)]
    public static extern bool SDL_WriteU8(nint dst, byte value);

    [DllImport(nativeLibName, CallingConvention = CallingConvention.Cdecl)]
    public static extern bool SDL_WriteU16LE(nint dst, UInt16 value);

    [DllImport(nativeLibName, CallingConvention = CallingConvention.Cdecl)]
    public static extern bool SDL_WriteU16BE(nint dst, UInt16 value);

    [DllImport(nativeLibName, CallingConvention = CallingConvention.Cdecl)]
    public static extern bool SDL_WriteU32LE(nint dst, UInt32 value);

    [DllImport(nativeLibName, CallingConvention = CallingConvention.Cdecl)]
    public static extern bool SDL_WriteU32BE(nint dst, UInt32 value);

    [DllImport(nativeLibName, CallingConvention = CallingConvention.Cdecl)]
    public static extern bool SDL_WriteU64LE(nint dst, UInt64 value);

    [DllImport(nativeLibName, CallingConvention = CallingConvention.Cdecl)]
    public static extern bool SDL_WriteU64BE(nint dst, UInt64 value);

    /* context refers to an SDL_RWops*
     * Only available in SDL 2.0.10 or higher.
     */
    [DllImport(nativeLibName, CallingConvention = CallingConvention.Cdecl)]
    public static extern bool SDL_CloseIO(nint context);

    /* datasize refers to a size_t*
     * IntPtr refers to a void*
     * Only available in SDL 2.0.10 or higher.
     */
    [DllImport(nativeLibName, EntryPoint = "SDL_LoadFile", CallingConvention = CallingConvention.Cdecl)]
    private static extern unsafe IntPtr INTERNAL_SDL_LoadFile(byte* file, out nint datasize);
    public static unsafe nint SDL_LoadFile(string file, out nint datasize)
    {
        byte* utf8File = Utf8EncodeHeap(file);
        IntPtr result = INTERNAL_SDL_LoadFile(utf8File, out datasize);
        Marshal.FreeHGlobal((IntPtr)utf8File);
        return result;
    }
}
