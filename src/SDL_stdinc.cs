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

using System.Runtime.InteropServices;

namespace SDL3;

public static partial class SDL
{
    /// <summary>
    /// Define a four character code as a Uint32.
    /// </summary>
    /// <param name="A">The first ASCII character.</param>
    /// <param name="B">The second ASCII character.</param>
    /// <param name="C">The third ASCII character.</param>
    /// <param name="D">The fourth ASCII character.</param>
    /// <returns>The four characters converted into a Uint32, one character per-byte.</returns>
    /// <remarks>This macro is available since SDL 3.2.0.</remarks>
    public static uint SDL_FOURCC(byte A, byte B, byte C, byte D)
    {
        return (uint)(A | (B << 8) | (C << 16) | (D << 24));
    }

    /// <summary>
    /// Allocate uninitialized memory.
    /// The allocated memory returned by this function must be freed with
    /// SDL_free().
    /// If `size` is 0, it will be set to 1.
    /// If the allocation is successful, the returned pointer is guaranteed to be
    /// aligned to either the* fundamental alignment* (`alignof(max_align_t)` in
    /// C11 and later) or `2 * sizeof(void*)`, whichever is smaller.Use
    /// SDL_aligned_alloc() if you need to allocate memory aligned to an alignment
    /// greater than this guarantee.
    /// </summary>
    /// <param name="size">The size to allocate.</param>
    /// <returns>A pointer to the allocated memory, or NULL if allocation failed.</returns>
    /// <remarks>This function is available since SDL 3.2.0.</remarks>
    /// <seealso cref="SDL_free(nint)"/>
    [DllImport(nativeLibName, CallingConvention = CallingConvention.Cdecl)]
    public static extern nint SDL_malloc(nint size);

    /// <summary>
    /// Free allocated memory.
    /// The pointer is no longer valid after this call and cannot be dereferenced
    /// anymore.
    /// If `mem` is NULL, this function does nothing.
    /// </summary>
    /// <param name="mem">A pointer to allocated memory, or NULL.</param>
    /// <remarks>This function is available since SDL 3.2.0.</remarks>
    [DllImport(nativeLibName, CallingConvention = CallingConvention.Cdecl)]
    public static extern void SDL_free(nint mem);

    /// <summary>
    /// Copy non-overlapping memory.
    /// The memory regions must not overlap. If they do, use SDL_memmove() instead.
    /// </summary>
    /// <param name="dst">The destination memory region. Must not be NULL, and must not overlap with `src`</param>
    /// <param name="src">The source memory region. Must not be NULL, and must not overlap with `dst`.</param>
    /// <param name="len">The length in bytes of both `dst` and `src`.</param>
    /// <returns>`dst`.</returns>
    /// <remarks>This function is available since SDL 3.2.0.</remarks>
    [DllImport(nativeLibName, CallingConvention = CallingConvention.Cdecl)]
    public static extern nint SDL_memcpy(nint dst, nint src, nint len);
}
