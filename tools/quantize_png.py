#!/usr/bin/env python3
"""Shrink flat-colour sign PNGs to a 64-colour palette PNG (same size in pixels). Needs numpy; uses macOS sips to read the picture.
Usage: python3 tools/quantize_png.py file.png [file2.png ...]"""
import os, struct, subprocess, sys, tempfile, zlib
import numpy as np

def read_bmp(path):
    b = open(path, "rb").read()
    off = struct.unpack_from("<I", b, 10)[0]
    w, h, _planes, bpp = struct.unpack_from("<iiHH", b, 18)
    flip = h > 0; h = abs(h); bpp //= 8
    stride = (w * bpp + 3) // 4 * 4
    a = np.frombuffer(b, dtype=np.uint8, count=stride * h, offset=off).reshape(h, stride)[:, : w * bpp].reshape(h, w, bpp)
    a = a[::-1] if flip else a
    return a[:, :, [2, 1, 0]].copy()  # BGR -> RGB

def quantize(rgb, colours=64):
    q = (rgb >> 4).astype(np.int32)
    key = (q[:, :, 0] << 8) | (q[:, :, 1] << 4) | q[:, :, 2]
    uniq, counts = np.unique(key, return_counts=True)
    top = uniq[np.argsort(-counts)[:colours]]
    pal = np.stack([((top >> 8) & 15) * 17, ((top >> 4) & 15) * 17, (top & 15) * 17], axis=1).astype(np.int32)
    # Pure white and black are kept exact (they carry most signs).
    flat = rgb.reshape(-1, 3).astype(np.int32)
    idx = np.empty(len(flat), dtype=np.uint8)
    for s in range(0, len(flat), 65536):
        d = ((flat[s:s + 65536, None, :] - pal[None, :, :]) ** 2).sum(axis=2)
        idx[s:s + 65536] = d.argmin(axis=1)
    return pal.astype(np.uint8), idx.reshape(rgb.shape[0], rgb.shape[1])

def write_png(path, pal, idx):
    h, w = idx.shape
    raw = b"".join(b"\x00" + idx[y].tobytes() for y in range(h))
    def chunk(t, d): return struct.pack(">I", len(d)) + t + d + struct.pack(">I", zlib.crc32(t + d) & 0xFFFFFFFF)
    png = b"\x89PNG\r\n\x1a\n" + chunk(b"IHDR", struct.pack(">IIBBBBB", w, h, 8, 3, 0, 0, 0)) + chunk(b"PLTE", pal.tobytes()) + chunk(b"IDAT", zlib.compress(raw, 9)) + chunk(b"IEND", b"")
    open(path, "wb").write(png)

for f in sys.argv[1:]:
    with tempfile.TemporaryDirectory() as t:
        bmp = os.path.join(t, "x.bmp")
        subprocess.run(["sips", "-s", "format", "bmp", f, "--out", bmp], check=True, capture_output=True)
        pal, idx = quantize(read_bmp(bmp))
        write_png(f, pal, idx)
