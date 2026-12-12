#!/usr/bin/env node
/**
 * Deterministic Pixel-Art Sprite & Prop Generator for Ghost God Go: The Bureau Desk.
 * Zero external dependencies — encodes crisp RGBA PNGs using node:zlib + node:fs.
 *
 * Output:
 *   game/desk/sprites/*.png
 *   game/desk/sprites/manifest.js
 */

import { mkdirSync, writeFileSync } from 'node:fs';
import { dirname, join } from 'node:path';
import { fileURLToPath } from 'node:url';
import { deflateSync } from 'node:zlib';

const __dirname = dirname(fileURLToPath(import.meta.url));
const ROOT = join(__dirname, '..');
const OUT_DIR = join(ROOT, 'game', 'unity', 'Assets', 'Resources', 'Sprites');
const MANIFEST_PATH = join(ROOT, 'game', 'unity', 'Assets', 'Resources', 'Data', 'SpriteManifest.json');

// ---------------------------------------------------------------------------
// 1. Cohesive Meiji Woodblock-meets-Pixel-Bureau Palette
// ---------------------------------------------------------------------------

function hex(str, a = 255) {
  const s = str.replace('#', '');
  return [
    parseInt(s.slice(0, 2), 16),
    parseInt(s.slice(2, 4), 16),
    parseInt(s.slice(4, 6), 16),
    a,
  ];
}

const P = {
  CLEAR: [0, 0, 0, 0],
  SHADOW_SOFT: [23, 28, 34, 70],
  SHADOW_MED: [23, 28, 34, 125],

  // Sumi & outline
  SUMI: hex('#171c22'),
  SUMI_SOFT: hex('#232a33'),

  // Mahogany wood
  WOOD_XD: hex('#281611'),
  WOOD_D: hex('#3b231b'),
  WOOD_M: hex('#5a3828'),
  WOOD_L: hex('#784e38'),
  WOOD_H: hex('#996b4f'),

  // Slate
  SLATE_XD: hex('#1b252c'),
  SLATE_D: hex('#26343d'),
  SLATE_M: hex('#3c4e59'),
  SLATE_L: hex('#5a707d'),
  SLATE_H: hex('#8297a3'),

  // Olive blotter
  OLIVE_D: hex('#394231'),
  OLIVE_M: hex('#4e5a44'),
  OLIVE_L: hex('#6c7b5e'),

  // Washi cream
  WASHI_H: hex('#f2ecd9'),
  WASHI_L: hex('#e5dec9'),
  WASHI_M: hex('#cfc5aa'),
  WASHI_D: hex('#b0a487'),
  WASHI_S: hex('#8c7f65'),

  // Vermilion
  VERM_XD: hex('#591b15'),
  VERM_D: hex('#78251d'),
  VERM_M: hex('#9e342b'),
  VERM_B: hex('#b83b2e'),
  VERM_L: hex('#c94a38'),
  VERM_H: hex('#e3705b'),

  // Indigo
  IND_XD: hex('#152636'),
  IND_D: hex('#25445e'),
  IND_B: hex('#2d587a'),
  IND_M: hex('#3e6787'),
  IND_L: hex('#628ba8'),
  IND_H: hex('#8fb3cc'),

  // Ochre / Brass
  OCHRE_XD: hex('#63461a'),
  OCHRE_D: hex('#8c6526'),
  OCHRE_B: hex('#b88635'),
  OCHRE_M: hex('#c49a52'),
  OCHRE_L: hex('#e2be73'),
  OCHRE_H: hex('#f2d99b'),

  // Jade / Sage
  JADE_XD: hex('#1e382e'),
  JADE_D: hex('#2d5243'),
  JADE_B: hex('#3a6b54'),
  JADE_M: hex('#3e6b58'),
  JADE_L: hex('#6f9680'),
  JADE_H: hex('#9cbca8'),

  // Skin tones (standard, fair, sun-weathered)
  SKIN_H: hex('#f2d6ba'),
  SKIN_L: hex('#e6c2a0'),
  SKIN_M: hex('#cfa07e'),
  SKIN_D: hex('#a67458'),
  SKIN_S: hex('#7c513c'),
  BLUSH: hex('#d99382'),

  TAN_H: hex('#dfb68e'),
  TAN_L: hex('#cfa07e'),
  TAN_M: hex('#b58462'),
  TAN_D: hex('#8f6043'),
  TAN_S: hex('#6b442f'),

  // Hair & silver
  HAIR_D: hex('#1f1d24'),
  HAIR_M: hex('#36333f'),
  HAIR_L: hex('#555263'),
  GRAY_D: hex('#5f636b'),
  GRAY_M: hex('#8f9399'),
  GRAY_L: hex('#b8bcc2'),
  GRAY_H: hex('#dcdfe3'),

  // Rural cotton & kimono warm grays
  COTTON_D: hex('#523825'),
  COTTON_M: hex('#785538'),
  COTTON_L: hex('#9e744e'),
  COTTON_H: hex('#bf9467'),

  KIMONO_D: hex('#5f5c54'),
  KIMONO_M: hex('#858175'),
  KIMONO_L: hex('#aca89b'),

  // White sclera / sweat
  WHITE: hex('#f6f2e8'),
  SWEAT_L: hex('#a8d4e6'),
  SWEAT_D: hex('#5b8fa8'),
};

// ---------------------------------------------------------------------------
// 2. Minimal Pure-Node RGBA PNG Encoder
// ---------------------------------------------------------------------------

const CRC_TABLE = new Uint32Array(256);
for (let n = 0; n < 256; n++) {
  let c = n;
  for (let k = 0; k < 8; k++) {
    c = (c & 1) ? (0xedb88320 ^ (c >>> 1)) : (c >>> 1);
  }
  CRC_TABLE[n] = c >>> 0;
}

function crc32(buf) {
  let c = 0xffffffff;
  for (let i = 0; i < buf.length; i++) {
    c = CRC_TABLE[(c ^ buf[i]) & 0xff] ^ (c >>> 8);
  }
  return (c ^ 0xffffffff) >>> 0;
}

function pngChunk(type, data) {
  const typeBytes = Buffer.from(type, 'ascii');
  const len = Buffer.alloc(4);
  len.writeUInt32BE(data.length, 0);
  const body = Buffer.concat([typeBytes, data]);
  const crc = Buffer.alloc(4);
  crc.writeUInt32BE(crc32(body), 0);
  return Buffer.concat([len, body, crc]);
}

function encodePNG(width, height, rgba) {
  const sig = Buffer.from([137, 80, 78, 71, 13, 10, 26, 10]);
  const ihdr = Buffer.alloc(13);
  ihdr.writeUInt32BE(width, 0);
  ihdr.writeUInt32BE(height, 4);
  ihdr[8] = 8; // bit depth
  ihdr[9] = 6; // RGBA
  ihdr[10] = 0; // deflate
  ihdr[11] = 0; // adaptive filter
  ihdr[12] = 0; // non-interlaced

  const stride = width * 4;
  const raw = Buffer.alloc((stride + 1) * height);
  for (let y = 0; y < height; y++) {
    const rowOff = y * (stride + 1);
    raw[rowOff] = 0; // filter None
    const srcOff = y * stride;
    raw.set(rgba.subarray(srcOff, srcOff + stride), rowOff + 1);
  }
  const compressed = deflateSync(raw, { level: 9 });
  return Buffer.concat([
    sig,
    pngChunk('IHDR', ihdr),
    pngChunk('IDAT', compressed),
    pngChunk('IEND', Buffer.alloc(0)),
  ]);
}

// ---------------------------------------------------------------------------
// 3. Pixel-Art Drawing Canvas
// ---------------------------------------------------------------------------

class PixelCanvas {
  constructor(width, height) {
    this.w = width;
    this.h = height;
    this.data = new Uint8Array(width * height * 4);
  }

  inBounds(x, y) {
    return x >= 0 && y >= 0 && x < this.w && y < this.h;
  }

  set(x, y, col) {
    x = Math.round(x);
    y = Math.round(y);
    if (!this.inBounds(x, y) || !col) return;
    const idx = (y * this.w + x) * 4;
    const a = col[3] ?? 255;
    if (a === 0) return;
    if (a === 255 || this.data[idx + 3] === 0) {
      this.data[idx] = col[0];
      this.data[idx + 1] = col[1];
      this.data[idx + 2] = col[2];
      this.data[idx + 3] = a;
      return;
    }
    // Alpha composite
    const sa = a / 255;
    const da = this.data[idx + 3] / 255;
    const outA = sa + da * (1 - sa);
    this.data[idx] = Math.round((col[0] * sa + this.data[idx] * da * (1 - sa)) / outA);
    this.data[idx + 1] = Math.round((col[1] * sa + this.data[idx + 1] * da * (1 - sa)) / outA);
    this.data[idx + 2] = Math.round((col[2] * sa + this.data[idx + 2] * da * (1 - sa)) / outA);
    this.data[idx + 3] = Math.round(outA * 255);
  }

  clearPx(x, y) {
    x = Math.round(x);
    y = Math.round(y);
    if (!this.inBounds(x, y)) return;
    const idx = (y * this.w + x) * 4;
    this.data[idx] = 0;
    this.data[idx + 1] = 0;
    this.data[idx + 2] = 0;
    this.data[idx + 3] = 0;
  }

  alphaAt(x, y) {
    if (!this.inBounds(x, y)) return 0;
    return this.data[(y * this.w + x) * 4 + 3];
  }

  fillRect(x, y, w, h, col) {
    const x0 = Math.round(x);
    const y0 = Math.round(y);
    for (let py = y0; py < y0 + h; py++) {
      for (let px = x0; px < x0 + w; px++) {
        this.set(px, py, col);
      }
    }
  }

  ditherRect(x, y, w, h, c1, c2, step = 2) {
    const x0 = Math.round(x);
    const y0 = Math.round(y);
    for (let py = y0; py < y0 + h; py++) {
      for (let px = x0; px < x0 + w; px++) {
        const alt = ((px + py) % step) === 0;
        this.set(px, py, alt ? c2 : c1);
      }
    }
  }

  strokeRect(x, y, w, h, col) {
    this.hline(x, x + w - 1, y, col);
    this.hline(x, x + w - 1, y + h - 1, col);
    this.vline(x, y, y + h - 1, col);
    this.vline(x + w - 1, y, y + h - 1, col);
  }

  hline(x1, x2, y, col) {
    const a = Math.min(Math.round(x1), Math.round(x2));
    const b = Math.max(Math.round(x1), Math.round(x2));
    const py = Math.round(y);
    for (let px = a; px <= b; px++) this.set(px, py, col);
  }

  vline(x, y1, y2, col) {
    const a = Math.min(Math.round(y1), Math.round(y2));
    const b = Math.max(Math.round(y1), Math.round(y2));
    const px = Math.round(x);
    for (let py = a; py <= b; py++) this.set(px, py, col);
  }

  line(x0, y0, x1, y1, col) {
    x0 = Math.round(x0);
    y0 = Math.round(y0);
    x1 = Math.round(x1);
    y1 = Math.round(y1);
    const dx = Math.abs(x1 - x0);
    const dy = Math.abs(y1 - y0);
    const sx = x0 < x1 ? 1 : -1;
    const sy = y0 < y1 ? 1 : -1;
    let err = dx - dy;
    while (true) {
      this.set(x0, y0, col);
      if (x0 === x1 && y0 === y1) break;
      const e2 = 2 * err;
      if (e2 > -dy) { err -= dy; x0 += sx; }
      if (e2 < dx) { err += dx; y0 += sy; }
    }
  }

  fillEllipse(cx, cy, rx, ry, col) {
    const x0 = Math.floor(cx - rx - 1);
    const x1 = Math.ceil(cx + rx + 1);
    const y0 = Math.floor(cy - ry - 1);
    const y1 = Math.ceil(cy + ry + 1);
    for (let y = y0; y <= y1; y++) {
      for (let x = x0; x <= x1; x++) {
        const nx = (x - cx) / rx;
        const ny = (y - cy) / ry;
        if (nx * nx + ny * ny <= 1.0) this.set(x, y, col);
      }
    }
  }

  strokeEllipse(cx, cy, rx, ry, col) {
    const x0 = Math.floor(cx - rx - 1);
    const x1 = Math.ceil(cx + rx + 1);
    const y0 = Math.floor(cy - ry - 1);
    const y1 = Math.ceil(cy + ry + 1);
    for (let y = y0; y <= y1; y++) {
      for (let x = x0; x <= x1; x++) {
        const nx = (x - cx) / rx;
        const ny = (y - cy) / ry;
        const d = nx * nx + ny * ny;
        if (d <= 1.0 && d >= 0.68) this.set(x, y, col);
      }
    }
  }

  fillPolygon(pts, col) {
    if (pts.length < 3) return;
    let minY = Infinity;
    let maxY = -Infinity;
    for (const [, y] of pts) {
      if (y < minY) minY = y;
      if (y > maxY) maxY = y;
    }
    minY = Math.max(0, Math.floor(minY));
    maxY = Math.min(this.h - 1, Math.ceil(maxY));
    for (let y = minY; y <= maxY; y++) {
      const scanY = y + 0.5;
      const xs = [];
      for (let i = 0; i < pts.length; i++) {
        const [x1, y1] = pts[i];
        const [x2, y2] = pts[(i + 1) % pts.length];
        if ((y1 <= scanY && y2 > scanY) || (y2 <= scanY && y1 > scanY)) {
          const t = (scanY - y1) / (y2 - y1);
          xs.push(x1 + t * (x2 - x1));
        }
      }
      xs.sort((a, b) => a - b);
      for (let i = 0; i + 1 < xs.length; i += 2) {
        const startX = Math.max(0, Math.floor(xs[i]));
        const endX = Math.min(this.w - 1, Math.ceil(xs[i + 1] - 0.01));
        for (let x = startX; x <= endX; x++) this.set(x, y, col);
      }
    }
  }

  drawBitmap(ox, oy, rows, map) {
    for (let r = 0; r < rows.length; r++) {
      const line = rows[r];
      for (let c = 0; c < line.length; c++) {
        const ch = line[c];
        if (ch === '.' || ch === ' ') continue;
        const col = map[ch];
        if (col) this.set(ox + c, oy + r, col);
      }
    }
  }

  /** Add a crisp 1px outer silhouette outline around opaque pixels. */
  autoOutline(col = P.SUMI, { skipBottomEdge = false } = {}) {
    const toDraw = [];
    for (let y = 0; y < this.h; y++) {
      if (skipBottomEdge && y === this.h - 1) continue;
      for (let x = 0; x < this.w; x++) {
        if (this.alphaAt(x, y) > 200) continue;
        const n = this.alphaAt(x, y - 1) > 200;
        const s = this.alphaAt(x, y + 1) > 200;
        const w = this.alphaAt(x - 1, y) > 200;
        const e = this.alphaAt(x + 1, y) > 200;
        if (n || s || w || e) {
          toDraw.push([x, y]);
        }
      }
    }
    for (const [x, y] of toDraw) this.set(x, y, col);
  }

  blit(src, dx, dy) {
    for (let y = 0; y < src.h; y++) {
      for (let x = 0; x < src.w; x++) {
        const idx = (y * src.w + x) * 4;
        const a = src.data[idx + 3];
        if (a === 0) continue;
        this.set(dx + x, dy + y, [
          src.data[idx],
          src.data[idx + 1],
          src.data[idx + 2],
          a,
        ]);
      }
    }
  }

  toPNG() {
    return encodePNG(this.w, this.h, this.data);
  }
}

// Deterministic hash for subtle vintage woodblock/ink texture
function hash2(x, y, seed = 17) {
  let n = (x * 374761393 + y * 668265263 + seed * 1442695041) | 0;
  n = (n ^ (n >>> 13)) * 1274126177;
  return ((n ^ (n >>> 16)) >>> 0) / 4294967295;
}

// ---------------------------------------------------------------------------
// 4. Character Bust Sprite Strips (384x64 = 6 frames of 64x64)
//    Frames: 0:idle1, 1:idle2 (1px breath), 2:blink, 3:talk, 4:shocked, 5:pleased
// ---------------------------------------------------------------------------

const FRAMES = ['idle1', 'idle2', 'blink', 'talk', 'shocked', 'pleased'];

/**
 * Shared head/neck/face foundation that each character customizes with
 * unique jaw shape, skin palette, eyebrows, eyes, expressions, hair, and outfit.
 */
function drawBaseFace(c, opts) {
  const {
    cx, headY, rx, ry,
    skinH, skinL, skinM, skinD, skinS,
    neckW = 8,
    jawNarrow = 0,
    elderLines = false,
    warmCheeks = false,
    expr = 'idle1',
  } = opts;

  // Neck
  const neckTop = headY + ry - 3;
  const neckH = 10;
  c.fillRect(cx - Math.floor(neckW / 2), neckTop, neckW, neckH, skinM);
  c.fillRect(cx - Math.floor(neckW / 2) + 1, neckTop + 2, neckW - 2, neckH - 2, skinL);
  // Chin shadow on neck
  c.hline(cx - Math.floor(neckW / 2), cx + Math.floor(neckW / 2) - 1, neckTop + 1, skinD);
  c.hline(cx - Math.floor(neckW / 2) + 1, cx + Math.floor(neckW / 2) - 2, neckTop + 2, skinD);

  // Ears
  const earY = headY + 1;
  c.fillEllipse(cx - rx, earY, 2.3, 3.3, skinM);
  c.set(cx - rx, earY, skinD);
  c.set(cx - rx - 1, earY - 1, skinL);
  c.fillEllipse(cx + rx, earY, 2.3, 3.3, skinM);
  c.set(cx + rx, earY, skinD);

  // Head silhouette (slightly tapered jaw)
  c.fillEllipse(cx, headY - 1, rx, ry - 0.5, skinL);
  c.fillEllipse(cx, headY + 2, rx - jawNarrow, ry - 1.5, skinL);

  // Sculpted pixel shading: light from upper-left, shadow on right & under chin
  for (let y = headY - ry; y <= headY + ry + 2; y++) {
    for (let x = cx - rx - 1; x <= cx + rx + 1; x++) {
      if (c.alphaAt(x, y) < 200) continue;
      // Only shade face pixels (avoid overwriting neck/ears outside ellipse)
      const dx = (x - cx) / rx;
      const dy = (y - headY) / ry;
      if (dx * dx + dy * dy > 1.05) continue;
      if (dx > 0.52 || (dx > 0.32 && dy > 0.48)) {
        c.set(x, y, skinM);
      }
      if (dx > 0.78 && dy > 0.1) {
        c.set(x, y, skinD);
      }
      if (dy > 0.78) {
        c.set(x, y, skinM);
      }
      if (dx < -0.2 && dx > -0.75 && dy < -0.15 && dy > -0.75) {
        c.set(x, y, skinH);
      }
    }
  }

  // Cheek warmth / blush
  const blushY = headY + 3;
  if (warmCheeks || expr === 'pleased') {
    c.hline(cx - 6, cx - 5, blushY, P.BLUSH);
    c.hline(cx + 5, cx + 6, blushY, P.BLUSH);
  }

  // Subtle nose (tiny shadow pixel + bridge highlight)
  c.set(cx, headY + 1, skinH);
  c.set(cx, headY + 2, skinM);
  c.set(cx + 1, headY + 2, skinD);

  // Elder subtle lines (crow's feet & laugh/cheek creases)
  if (elderLines) {
    c.set(cx - 8, headY + 1, skinD);
    c.set(cx + 8, headY + 1, skinD);
    c.set(cx - 5, headY + 4, skinM);
    c.set(cx + 5, headY + 4, skinM);
  }
}

function drawEyesAndBrows(c, opts) {
  const {
    cx, eyeY,
    browColor = P.HAIR_D,
    irisColor = P.SUMI,
    browStyle = 'normal', // 'stern', 'worried', 'kind', 'thick', 'normal'
    eyeSize = 'normal',   // 'large', 'normal', 'narrow'
    expr = 'idle1',
    skinM = P.SKIN_M,
    skinD = P.SKIN_D,
  } = opts;

  const lx = cx - 4;
  const rx = cx + 4;

  // Eyebrows
  const browLift = expr === 'shocked' ? -2 : expr === 'pleased' ? -1 : 0;
  const by = eyeY - 3 + browLift;

  if (expr === 'shocked') {
    // High arched surprised brows
    c.hline(lx - 2, lx + 1, by, browColor);
    c.set(lx - 2, by + 1, browColor);
    c.hline(rx - 1, rx + 2, by, browColor);
    c.set(rx + 2, by + 1, browColor);
  } else if (expr === 'pleased') {
    c.hline(lx - 1, lx + 1, by, browColor);
    c.set(lx - 2, by + 1, browColor);
    c.hline(rx - 1, rx + 1, by, browColor);
    c.set(rx + 2, by + 1, browColor);
  } else if (browStyle === 'stern') {
    c.hline(lx - 2, lx, by, browColor);
    c.set(lx + 1, by + 1, browColor);
    c.hline(rx, rx + 2, by, browColor);
    c.set(rx - 1, by + 1, browColor);
  } else if (browStyle === 'worried') {
    c.set(lx - 2, by + 1, browColor);
    c.hline(lx - 1, lx + 1, by, browColor);
    c.hline(rx - 1, rx + 1, by, browColor);
    c.set(rx + 2, by + 1, browColor);
  } else if (browStyle === 'thick') {
    c.fillRect(lx - 2, by, 4, 2, browColor);
    c.fillRect(rx - 1, by, 4, 2, browColor);
  } else if (browStyle === 'kind') {
    c.hline(lx - 2, lx + 1, by + 1, browColor);
    c.set(lx, by, browColor);
    c.hline(rx - 1, rx + 2, by + 1, browColor);
    c.set(rx, by, browColor);
  } else {
    c.hline(lx - 2, lx + 1, by, browColor);
    c.hline(rx - 1, rx + 2, by, browColor);
  }

  // Eyes by expression
  if (expr === 'blink') {
    c.hline(lx - 1, lx + 1, eyeY + 1, P.SUMI);
    c.hline(lx - 1, lx + 1, eyeY, skinM);
    c.hline(rx - 1, rx + 1, eyeY + 1, P.SUMI);
    c.hline(rx - 1, rx + 1, eyeY, skinM);
    return;
  }

  if (expr === 'pleased') {
    // Happy curved ^ ^ eyes
    c.set(lx - 1, eyeY + 1, P.SUMI);
    c.set(lx, eyeY, P.SUMI);
    c.set(lx + 1, eyeY + 1, P.SUMI);
    c.set(rx - 1, eyeY + 1, P.SUMI);
    c.set(rx, eyeY, P.SUMI);
    c.set(rx + 1, eyeY + 1, P.SUMI);
    return;
  }

  if (expr === 'shocked') {
    // Wide startled eyes with white sclera + pinpoint pupil
    for (const ex of [lx, rx]) {
      c.fillRect(ex - 1, eyeY - 1, 3, 3, P.WHITE);
      c.hline(ex - 1, ex + 1, eyeY - 1, P.SUMI);
      c.set(ex, eyeY, P.SUMI);
      c.set(ex, eyeY + 1, P.SUMI);
    }
    return;
  }

  // Standard open eyes (idle1, idle2, talk)
  for (const ex of [lx, rx]) {
    if (eyeSize === 'large') {
      c.fillRect(ex - 1, eyeY, 3, 2, P.WHITE);
      c.hline(ex - 1, ex + 1, eyeY - 1, P.SUMI);
      c.fillRect(ex, eyeY, 2, 2, irisColor);
      c.set(ex, eyeY, P.WHITE); // bright eye glint
    } else if (eyeSize === 'narrow') {
      c.set(ex - 1, eyeY, P.WHITE);
      c.set(ex, eyeY, irisColor);
      c.set(ex + 1, eyeY, irisColor);
      c.hline(ex - 1, ex + 1, eyeY - 1, P.SUMI);
      c.set(ex, eyeY + 1, skinD);
    } else {
      c.fillRect(ex - 1, eyeY, 3, 2, P.WHITE);
      c.hline(ex - 1, ex + 1, eyeY - 1, P.SUMI);
      c.set(ex, eyeY, irisColor);
      c.set(ex, eyeY + 1, irisColor);
      c.set(ex + 1, eyeY, irisColor);
      c.set(ex - 1, eyeY, P.WHITE);
    }
  }
}

function drawMouth(c, cx, mouthY, expr, style = 'neutral') {
  if (expr === 'talk') {
    // Open speaking mouth
    c.fillRect(cx - 2, mouthY, 5, 3, P.SUMI);
    c.hline(cx - 1, cx + 1, mouthY + 1, P.VERM_M);
    c.hline(cx - 1, cx + 1, mouthY, P.WHITE);
    return;
  }
  if (expr === 'shocked') {
    // Surprised open O/gasp mouth
    c.fillRect(cx - 2, mouthY - 1, 4, 4, P.SUMI);
    c.fillRect(cx - 1, mouthY, 2, 2, P.VERM_D);
    return;
  }
  if (expr === 'pleased') {
    c.hline(cx - 2, cx + 2, mouthY + 1, P.SUMI);
    c.set(cx - 3, mouthY, P.SUMI);
    c.set(cx + 3, mouthY, P.SUMI);
    return;
  }
  if (style === 'stern') {
    c.hline(cx - 2, cx + 2, mouthY, P.SUMI);
    c.set(cx - 3, mouthY + 1, P.SKIN_D);
    c.set(cx + 3, mouthY + 1, P.SKIN_D);
  } else if (style === 'worried') {
    c.hline(cx - 1, cx + 1, mouthY, P.SUMI);
    c.set(cx - 2, mouthY + 1, P.SUMI);
    c.set(cx + 2, mouthY + 1, P.SUMI);
  } else if (style === 'gentle') {
    c.hline(cx - 2, cx + 2, mouthY, P.SUMI);
    c.set(cx - 2, mouthY, P.SKIN_D);
    c.set(cx + 2, mouthY, P.SKIN_D);
  } else {
    c.hline(cx - 2, cx + 2, mouthY, P.SUMI);
  }
}

function drawShockMarks(c, x, y) {
  // Crisp blue/white pixel sweat drop + 2 shock lines on temple
  c.set(x, y, P.SUMI);
  c.set(x - 1, y + 1, P.SUMI);
  c.set(x, y + 1, P.SWEAT_L);
  c.set(x + 1, y + 1, P.SUMI);
  c.set(x - 1, y + 2, P.SUMI);
  c.set(x, y + 2, P.SWEAT_L);
  c.set(x + 1, y + 2, P.SWEAT_D);
  c.set(x + 2, y + 2, P.SUMI);
  c.set(x - 1, y + 3, P.SUMI);
  c.set(x, y + 3, P.WHITE);
  c.set(x + 1, y + 3, P.SWEAT_D);
  c.set(x + 2, y + 3, P.SUMI);
  c.hline(x, x + 1, y + 4, P.SUMI);

  // Subtle vertical shock ticks near top-left
  c.line(x - 35, y - 5, x - 33, y - 2, P.VERM_L);
  c.line(x - 37, y - 1, x - 34, y, P.VERM_L);
}

function drawKimonoShoulders(c, opts) {
  const {
    cx, topY, halfW,
    haoriD, haoriM, haoriL,
    innerD, innerM, innerL,
    collarCol = P.WASHI_L,
    collarShadow = P.WASHI_M,
    striped = false,
    kasuri = false,
    dithered = false,
  } = opts;

  // Main torso trapezoid down to y = 63
  c.fillPolygon([
    [cx - halfW + 4, topY],
    [cx + halfW - 4, topY],
    [cx + halfW + 2, topY + 7],
    [cx + halfW + 3, 64],
    [cx - halfW - 3, 64],
    [cx - halfW - 2, topY + 7],
  ], haoriM);

  // Shoulder & sleeve shading
  for (let y = topY; y < 64; y++) {
    for (let x = cx - halfW - 3; x <= cx + halfW + 3; x++) {
      if (c.alphaAt(x, y) < 200) continue;
      if (x > cx + halfW - 6) c.set(x, y, haoriD);
      else if (x < cx - halfW + 6 && y < topY + 12) c.set(x, y, haoriL);
      else if (dithered && ((x + y) % 3 === 0)) c.set(x, y, haoriD);
    }
  }

  // Inner kimono V-chest opening
  c.fillPolygon([
    [cx - 8, topY],
    [cx + 8, topY],
    [cx + 5, 64],
    [cx - 5, 64],
  ], innerM);

  // Optional vertical stripes (bookseller) or kasuri cross-flecks (O-Haru)
  if (striped) {
    for (let y = topY + 1; y < 64; y++) {
      for (let x = cx - halfW + 1; x <= cx + halfW - 1; x++) {
        if (c.alphaAt(x, y) < 200) continue;
        if (Math.abs(x - cx) < 9) {
          if (x % 3 === 0) c.set(x, y, innerD);
          else if (x % 3 === 1) c.set(x, y, innerL);
        } else {
          if (x % 4 === 0) c.set(x, y, haoriL);
          else if (x % 4 === 2) c.set(x, y, haoriD);
        }
      }
    }
  } else if (kasuri) {
    for (let y = topY + 2; y < 63; y++) {
      for (let x = cx - halfW; x <= cx + halfW; x++) {
        if (c.alphaAt(x, y) < 200) continue;
        if ((y % 6 === 0 && x % 6 === 0) || (y % 6 === 3 && x % 6 === 3)) {
          c.set(x, y, P.WASHI_L);
          c.set(x + 1, y, P.WASHI_M);
          c.set(x, y + 1, P.IND_H);
        }
      }
    }
  }

  // Kimono cross-collar (left over right: Japanese standard hidari-mae is for deceased, migi-mae/left-over-right for living!)
  // Viewer's left side overlaps viewer's right side -> line from (cx-6, topY) down-right to (cx+3, topY+15)
  // First draw right-side collar underneath
  c.line(cx + 6, topY, cx - 1, topY + 11, collarShadow);
  c.line(cx + 7, topY, cx, topY + 11, collarCol);
  c.line(cx + 8, topY, cx + 1, topY + 11, innerD);
  // Then draw left-side collar overlapping on top
  c.line(cx - 6, topY, cx + 3, topY + 14, collarCol);
  c.line(cx - 5, topY, cx + 4, topY + 14, collarCol);
  c.line(cx - 7, topY, cx + 2, topY + 14, innerD);
  c.line(cx - 4, topY, cx + 4, topY + 12, collarShadow);

  // Haori vertical front lapels flanking the kimono opening
  c.fillRect(cx - 10, topY + 1, 3, 64 - topY, haoriL);
  c.vline(cx - 7, topY + 1, 63, P.SUMI_SOFT);
  c.fillRect(cx + 7, topY + 1, 3, 64 - topY, haoriD);
  c.vline(cx + 7, topY + 1, 63, P.SUMI_SOFT);

  // Subtle sleeve crease folds
  c.line(cx - halfW + 5, topY + 11, cx - halfW + 7, 63, haoriD);
  c.line(cx + halfW - 5, topY + 11, cx + halfW - 7, 63, P.SUMI_SOFT);
}

// --- Character 1: Section Chief Nakamura ---
function renderNakamuraFrame(expr) {
  const c = new PixelCanvas(64, 64);
  const breathY = expr === 'idle2' ? 1 : 0;
  const shockY = expr === 'shocked' ? -1 : 0;
  const cx = 32;
  const headY = 23 + breathY + shockY;
  const topY = 39 + breathY;

  // Shoulders & formal Meiji dark indigo haori over stiff stand collar
  drawKimonoShoulders(c, {
    cx, topY, halfW: 21,
    haoriD: P.IND_XD, haoriM: P.IND_D, haoriL: P.IND_M,
    innerD: P.SLATE_XD, innerM: P.SLATE_D, innerL: P.SLATE_M,
    collarCol: P.WASHI_H, collarShadow: P.WASHI_M,
  });

  // Stiff Meiji Western-style white stand collar & dark cravat/vest
  c.fillRect(cx - 6, topY - 2, 12, 6, P.WASHI_H);
  c.hline(cx - 6, cx + 5, topY - 2, P.SUMI_SOFT);
  c.hline(cx - 5, cx + 4, topY + 3, P.WASHI_M);
  c.fillRect(cx - 2, topY + 3, 4, 10, P.SLATE_XD);
  c.vline(cx, topY + 3, topY + 12, P.IND_M);

  // Brass haori collar clasp & braided cord across chest
  c.hline(cx - 8, cx + 8, topY + 11, P.OCHRE_D);
  c.hline(cx - 8, cx + 8, topY + 12, P.OCHRE_M);
  c.fillRect(cx - 3, topY + 10, 6, 4, P.OCHRE_D);
  c.fillRect(cx - 2, topY + 11, 4, 2, P.OCHRE_L);
  c.set(cx - 1, topY + 11, P.OCHRE_H); // specular gleam
  // Small brass lapel pins
  c.fillRect(cx - 9, topY + 10, 2, 3, P.OCHRE_L);
  c.fillRect(cx + 8, topY + 10, 2, 3, P.OCHRE_M);

  // Face
  drawBaseFace(c, {
    cx, headY, rx: 10.2, ry: 11.5,
    skinH: P.SKIN_H, skinL: P.SKIN_L, skinM: P.SKIN_M, skinD: P.SKIN_D, skinS: P.SKIN_S,
    neckW: 9, jawNarrow: 0.4, elderLines: true, expr,
  });

  // Parted graying hair (dark slate-black with silver temple streaks)
  c.fillEllipse(cx, headY - 10, 10.8, 4.4, P.HAIR_D);
  c.fillRect(cx - 11, headY - 9, 3, 9, P.HAIR_D);
  c.fillRect(cx + 9, headY - 9, 3, 9, P.HAIR_D);
  // Crisp hairline curve above forehead
  c.fillRect(cx - 8, headY - 7, 16, 4, P.SKIN_L);
  c.fillRect(cx - 7, headY - 7, 6, 2, P.SKIN_H);
  c.fillRect(cx + 5, headY - 7, 3, 4, P.SKIN_M);
  // Side part on viewer's left
  c.line(cx - 5, headY - 14, cx - 3, headY - 9, P.SKIN_M);
  // Swept hair sheen & graying streaks
  c.hline(cx - 2, cx + 6, headY - 13, P.HAIR_M);
  c.hline(cx - 1, cx + 5, headY - 12, P.GRAY_M);
  c.hline(cx - 8, cx - 5, headY - 11, P.HAIR_M);
  // Distinguished silver temples
  c.vline(cx - 10, headY - 6, headY - 1, P.GRAY_M);
  c.vline(cx - 9, headY - 5, headY - 2, P.GRAY_L);
  c.vline(cx + 10, headY - 6, headY - 1, P.GRAY_D);
  c.vline(cx + 9, headY - 5, headY - 2, P.GRAY_M);

  // Eyes & stern brows
  drawEyesAndBrows(c, {
    cx, eyeY: headY - 1,
    browColor: P.GRAY_D,
    irisColor: P.SUMI,
    browStyle: 'stern',
    eyeSize: 'narrow',
    expr,
    skinM: P.SKIN_M,
    skinD: P.SKIN_D,
  });

  // Mouth (drawn underneath mustache so talk/shocked still reads crisply!)
  drawMouth(c, cx, headY + 6, expr, 'stern');

  // Neat graying Meiji walrus mustache
  const my = headY + 4;
  c.fillPolygon([
    [cx - 6, my + 2],
    [cx - 4, my],
    [cx, my - 0.5],
    [cx + 4, my],
    [cx + 6, my + 2],
    [cx + 5, my + 3],
    [cx + 2, my + 2],
    [cx - 2, my + 2],
    [cx - 5, my + 3],
  ], P.GRAY_D);
  c.hline(cx - 4, cx + 4, my, P.GRAY_M);
  c.hline(cx - 3, cx + 2, my, P.GRAY_L);
  c.set(cx - 5, my + 1, P.GRAY_M);
  c.set(cx + 5, my + 1, P.HAIR_D);

  if (expr === 'shocked') drawShockMarks(c, cx + 14, headY - 6);

  c.autoOutline(P.SUMI, { skipBottomEdge: true });
  return c;
}

// --- Character 2: Player's Junior Clerk ---
function renderClerkFrame(expr) {
  const c = new PixelCanvas(64, 64);
  const breathY = expr === 'idle2' ? 1 : 0;
  const shockY = expr === 'shocked' ? -1 : 0;
  const cx = 32;
  const headY = 23 + breathY + shockY;
  const topY = 39 + breathY;

  // Dark indigo haori over warm gray kimono
  drawKimonoShoulders(c, {
    cx, topY, halfW: 19,
    haoriD: P.IND_XD, haoriM: P.IND_D, haoriL: P.IND_M,
    innerD: P.KIMONO_D, innerM: P.KIMONO_M, innerL: P.KIMONO_L,
    collarCol: P.WASHI_H, collarShadow: P.WASHI_M,
  });

  // Vermilion ledger held on viewer's left chest
  const lx = 15;
  const ly = 45 + breathY;
  c.fillRect(lx, ly, 13, 19, P.VERM_M);
  c.fillRect(lx + 1, ly + 1, 10, 17, P.VERM_L);
  c.vline(lx + 11, ly + 1, ly + 18, P.VERM_D);
  // White title slip (daisen) on ledger cover
  c.fillRect(lx + 3, ly + 3, 3, 10, P.WASHI_H);
  c.vline(lx + 4, ly + 4, ly + 11, P.SUMI_SOFT);
  // Stitched binding on left edge of ledger
  c.vline(lx + 1, ly + 2, ly + 17, P.VERM_XD);
  for (let sy = ly + 3; sy < ly + 17; sy += 4) {
    c.hline(lx, lx + 2, sy, P.WASHI_M);
  }
  c.strokeRect(lx, ly, 13, 19, P.SUMI);
  // Left hand fingers wrapping ledger edge
  c.fillRect(lx + 10, ly + 7, 4, 6, P.SKIN_L);
  c.hline(lx + 10, lx + 13, ly + 9, P.SKIN_D);
  c.hline(lx + 10, lx + 13, ly + 11, P.SKIN_D);
  c.strokeRect(lx + 10, ly + 7, 4, 6, P.SUMI_SOFT);

  // Right hand holding bamboo calligraphy brush
  const bx = 45;
  const by = 43 + breathY;
  // Brush shaft tilted up-right
  for (let i = 0; i < 16; i++) {
    c.set(bx - 3 + Math.floor(i * 0.5), by + 13 - i, P.OCHRE_M);
    c.set(bx - 2 + Math.floor(i * 0.5), by + 13 - i, P.OCHRE_L);
  }
  // Ink-dipped bristle tip at upper end
  c.fillRect(bx + 4, by - 5, 3, 4, P.WASHI_L);
  c.fillRect(bx + 5, by - 7, 2, 3, P.SUMI);
  // Hand gripping brush
  c.fillRect(bx - 3, by + 4, 6, 6, P.SKIN_L);
  c.fillRect(bx - 2, by + 8, 5, 2, P.SKIN_M);
  c.strokeRect(bx - 3, by + 4, 6, 6, P.SUMI_SOFT);

  // Face
  drawBaseFace(c, {
    cx, headY, rx: 9.5, ry: 11,
    skinH: P.SKIN_H, skinL: P.SKIN_L, skinM: P.SKIN_M, skinD: P.SKIN_D, skinS: P.SKIN_S,
    neckW: 8, jawNarrow: 0.7, expr,
  });

  // Neat black side-parted hair (kept high enough so eyebrows read clearly!)
  c.fillEllipse(cx, headY - 10, 10.6, 4.6, P.HAIR_D);
  c.fillRect(cx - 10, headY - 9, 3, 8, P.HAIR_D);
  c.fillRect(cx + 8, headY - 9, 3, 8, P.HAIR_D);
  // Clean side-parted bangs sweeping right above forehead
  c.fillPolygon([
    [cx - 9, headY - 11],
    [cx + 9, headY - 11],
    [cx + 8, headY - 7],
    [cx + 1, headY - 8],
    [cx - 4, headY - 6],
    [cx - 9, headY - 7],
  ], P.HAIR_D);
  // Crisp hair sheen highlights
  c.hline(cx - 2, cx + 5, headY - 13, P.HAIR_M);
  c.hline(cx, cx + 4, headY - 12, P.HAIR_L);
  c.hline(cx - 7, cx - 5, headY - 11, P.HAIR_M);

  // Eyes & brows
  drawEyesAndBrows(c, {
    cx, eyeY: headY - 1,
    browColor: P.HAIR_D,
    irisColor: P.SUMI,
    browStyle: 'normal',
    eyeSize: 'normal',
    expr,
    skinM: P.SKIN_M,
    skinD: P.SKIN_D,
  });

  // Thin round bronze spectacles (drawn neatly around both eyes!)
  const ey = headY - 1;
  for (const gx of [cx - 4, cx + 4]) {
    c.hline(gx - 2, gx + 2, ey - 2, P.OCHRE_M);
    c.hline(gx - 2, gx + 2, ey + 2, P.OCHRE_D);
    c.vline(gx - 3, ey - 1, ey + 1, P.OCHRE_M);
    c.vline(gx + 3, ey - 1, ey + 1, P.OCHRE_D);
    c.set(gx - 2, ey - 1, P.OCHRE_H); // bronze/glass catchlight
  }
  c.hline(cx - 1, cx + 1, ey, P.OCHRE_M); // nose bridge
  c.hline(cx - 9, cx - 7, ey - 1, P.OCHRE_D); // left temple
  c.hline(cx + 7, cx + 9, ey - 1, P.OCHRE_D); // right temple

  drawMouth(c, cx, headY + 6, expr, 'neutral');
  if (expr === 'shocked') drawShockMarks(c, cx + 14, headY - 6);

  c.autoOutline(P.SUMI, { skipBottomEdge: true });
  return c;
}

// --- Character 3: Kiyo (Satsuma Family Elder) ---
function renderKiyoFrame(expr) {
  const c = new PixelCanvas(64, 64);
  const breathY = expr === 'idle2' ? 1 : 0;
  const shockY = expr === 'shocked' ? -1 : 0;
  const cx = 32;
  const headY = 24 + breathY + shockY;
  const topY = 40 + breathY;

  // Silver hair bun (mage) peeking behind crown before head
  c.fillEllipse(cx, headY - 13, 5.5, 4.2, P.GRAY_M);
  c.fillEllipse(cx - 1, headY - 14, 3.8, 2.5, P.GRAY_L);
  c.hline(cx - 2, cx + 1, headY - 15, P.GRAY_H);
  // Wooden hairpin (kanzashi) tucked through bun
  c.line(cx - 8, headY - 11, cx + 8, headY - 15, P.WOOD_M);
  c.set(cx + 8, headY - 15, P.OCHRE_M);

  // Plain indigo-gray kimono & dark sober haori
  drawKimonoShoulders(c, {
    cx, topY, halfW: 18,
    haoriD: P.SLATE_XD, haoriM: P.SLATE_D, haoriL: P.SLATE_M,
    innerD: P.SLATE_M, innerM: P.SLATE_L, innerL: P.WASHI_M,
    collarCol: P.WASHI_M, collarShadow: P.WASHI_D,
  });

  // Wrapped wooden mortuary tablet (ihai) in cloth furoshiki held at chest height
  const tx = cx - 10;
  const ty = 48 + breathY;
  c.fillRect(tx, ty, 20, 14, P.JADE_D);
  c.fillRect(tx + 1, ty + 1, 18, 11, P.JADE_M);
  // Diagonal cloth wrap folds
  c.line(tx + 1, ty + 2, tx + 18, ty + 11, P.JADE_XD);
  c.line(tx + 1, ty + 10, tx + 18, ty + 2, P.JADE_L);
  // Small tied cloth knot at top-center
  c.fillRect(cx - 3, ty - 2, 6, 3, P.JADE_M);
  c.hline(cx - 2, cx + 1, ty - 2, P.JADE_L);
  // Hint of pale lacquered wooden box edge inside fold
  c.fillRect(tx + 13, ty + 1, 5, 3, P.WOOD_L);
  c.strokeRect(tx, ty, 20, 14, P.SUMI);

  // Elder hands cradling both sides of the wrapped tablet
  c.fillRect(tx - 3, ty + 3, 5, 7, P.SKIN_L);
  c.hline(tx - 2, tx + 1, ty + 5, P.SKIN_D);
  c.hline(tx - 2, tx + 1, ty + 7, P.SKIN_D);
  c.strokeRect(tx - 3, ty + 3, 5, 7, P.SUMI_SOFT);

  c.fillRect(tx + 18, ty + 3, 5, 7, P.SKIN_L);
  c.hline(tx + 18, tx + 21, ty + 5, P.SKIN_D);
  c.hline(tx + 18, tx + 21, ty + 7, P.SKIN_D);
  c.strokeRect(tx + 18, ty + 3, 5, 7, P.SUMI_SOFT);

  // Weathered dignified elder face
  drawBaseFace(c, {
    cx, headY, rx: 9.2, ry: 10.8,
    skinH: P.SKIN_H, skinL: P.SKIN_L, skinM: P.SKIN_M, skinD: P.SKIN_D, skinS: P.SKIN_S,
    neckW: 7, jawNarrow: 0.9, elderLines: true, expr,
  });

  // Silver parted hair pulled smoothly back
  c.fillEllipse(cx, headY - 8, 10.2, 5.2, P.GRAY_M);
  c.fillRect(cx - 10, headY - 7, 3, 9, P.GRAY_M);
  c.fillRect(cx + 8, headY - 7, 3, 9, P.GRAY_D);
  // Soft center part & silver sheen
  c.vline(cx, headY - 12, headY - 8, P.GRAY_D);
  c.hline(cx - 7, cx - 2, headY - 10, P.GRAY_L);
  c.hline(cx + 2, cx + 7, headY - 10, P.GRAY_L);
  c.hline(cx - 5, cx - 2, headY - 11, P.GRAY_H);
  c.hline(cx + 2, cx + 5, headY - 11, P.GRAY_H);
  // Expose serene forehead
  c.fillEllipse(cx, headY - 5, 7.5, 2.5, P.SKIN_L);

  drawEyesAndBrows(c, {
    cx, eyeY: headY - 1,
    browColor: P.GRAY_D,
    irisColor: P.SUMI,
    browStyle: 'kind',
    eyeSize: 'narrow',
    expr,
    skinM: P.SKIN_M,
    skinD: P.SKIN_D,
  });

  drawMouth(c, cx, headY + 6, expr, 'gentle');
  if (expr === 'shocked') drawShockMarks(c, cx + 14, headY - 5);

  c.autoOutline(P.SUMI, { skipBottomEdge: true });
  return c;
}

// --- Character 4: Genji (Hiratsuka Petitioner) ---
function renderGenjiFrame(expr) {
  const c = new PixelCanvas(64, 64);
  const breathY = expr === 'idle2' ? 1 : 0;
  const shockY = expr === 'shocked' ? -1 : 0;
  const cx = 32;
  const headY = 23 + breathY + shockY;
  const topY = 39 + breathY;

  // Woven straw sedge hat (sugegasa) slung behind shoulders!
  c.fillEllipse(cx, topY + 7, 25, 10, P.OCHRE_D);
  c.fillEllipse(cx, topY + 6, 23, 8, P.OCHRE_M);
  // Subtle woven concentric rings on hat rim
  for (let x = cx - 22; x <= cx + 22; x += 3) {
    c.vline(x, topY + 1, topY + 10, P.OCHRE_D);
  }
  c.hline(cx - 21, cx + 21, topY + 3, P.OCHRE_L);

  // Sturdy brown/ochre cotton haori over coarse indigo rural kimono
  drawKimonoShoulders(c, {
    cx, topY, halfW: 21,
    haoriD: P.COTTON_D, haoriM: P.COTTON_M, haoriL: P.COTTON_L,
    innerD: P.IND_XD, innerM: P.IND_D, innerL: P.IND_M,
    collarCol: P.WASHI_M, collarShadow: P.WASHI_D,
    dithered: true,
  });

  // Straw-hat cord looped around neck and tied at collarbone
  c.line(cx - 9, topY - 1, cx - 3, topY + 7, P.OCHRE_L);
  c.line(cx - 8, topY - 1, cx - 2, topY + 7, P.OCHRE_M);
  c.line(cx + 9, topY - 1, cx + 3, topY + 7, P.OCHRE_L);
  c.line(cx + 8, topY - 1, cx + 2, topY + 7, P.OCHRE_M);
  // Cord knot + hanging tassels
  c.fillRect(cx - 2, topY + 6, 5, 3, P.OCHRE_L);
  c.strokeRect(cx - 2, topY + 6, 5, 3, P.OCHRE_XD);
  c.line(cx - 1, topY + 9, cx - 3, topY + 15, P.OCHRE_M);
  c.line(cx + 1, topY + 9, cx + 3, topY + 16, P.OCHRE_L);

  // Sun-weathered sturdy face
  drawBaseFace(c, {
    cx, headY, rx: 10.4, ry: 11.2,
    skinH: P.TAN_H, skinL: P.TAN_L, skinM: P.TAN_M, skinD: P.TAN_D, skinS: P.TAN_S,
    neckW: 10, jawNarrow: 0.2, elderLines: true, expr,
  });

  // Short dark rural hair with wind-tousled stray locks (brows cleanly visible)
  c.fillEllipse(cx, headY - 10, 11.0, 4.6, P.HAIR_D);
  c.fillRect(cx - 11, headY - 9, 3, 8, P.HAIR_D);
  c.fillRect(cx + 9, headY - 9, 3, 8, P.HAIR_D);
  // Stray locks at crown and forehead
  c.line(cx - 5, headY - 14, cx - 7, headY - 17, P.HAIR_D);
  c.line(cx - 4, headY - 14, cx - 5, headY - 16, P.HAIR_M);
  c.line(cx + 2, headY - 14, cx + 5, headY - 17, P.HAIR_D);
  c.line(cx + 9, headY - 10, cx + 12, headY - 12, P.HAIR_D);
  // Jagged short bangs high on forehead
  c.fillPolygon([
    [cx - 9, headY - 10],
    [cx + 9, headY - 10],
    [cx + 8, headY - 7],
    [cx + 4, headY - 8],
    [cx + 1, headY - 6],
    [cx - 3, headY - 8],
    [cx - 6, headY - 7],
    [cx - 9, headY - 7],
  ], P.HAIR_D);
  c.hline(cx - 4, cx + 4, headY - 13, P.HAIR_M);

  // Thick determined eyebrows & resolute gaze
  drawEyesAndBrows(c, {
    cx, eyeY: headY - 1,
    browColor: P.HAIR_D,
    irisColor: P.SUMI,
    browStyle: 'thick',
    eyeSize: 'normal',
    expr,
    skinM: P.TAN_M,
    skinD: P.TAN_D,
  });

  drawMouth(c, cx, headY + 6, expr, 'stern');
  if (expr === 'shocked') drawShockMarks(c, cx + 15, headY - 6);

  c.autoOutline(P.SUMI, { skipBottomEdge: true });
  return c;
}

// --- Character 5: O-Haru (Shimane Relative) ---
function renderOharuFrame(expr) {
  const c = new PixelCanvas(64, 64);
  const breathY = expr === 'idle2' ? 1 : 0;
  const shockY = expr === 'shocked' ? -1 : 0;
  const cx = 32;
  const headY = 24 + breathY + shockY;
  const topY = 40 + breathY;

  // Back chignon of traditional tied-back hair
  c.fillEllipse(cx + 6, headY - 9, 6.2, 5.2, P.HAIR_D);
  c.fillEllipse(cx - 6, headY - 9, 5.5, 4.8, P.HAIR_D);
  // Warm wooden comb (kushi) tucked into upper-left coiffure
  c.fillPolygon([
    [cx - 10, headY - 13],
    [cx - 3, headY - 15],
    [cx - 2, headY - 12],
    [cx - 9, headY - 10],
  ], P.OCHRE_M);
  c.line(cx - 9, headY - 13, cx - 3, headY - 14, P.OCHRE_H);

  // Blue-white kasuri striped kimono (no dark haori — traditional rural cotton kimono)
  drawKimonoShoulders(c, {
    cx, topY, halfW: 17,
    haoriD: P.IND_D, haoriM: P.IND_M, haoriL: P.IND_L,
    innerD: P.IND_D, innerM: P.IND_M, innerL: P.IND_L,
    collarCol: P.WASHI_H, collarShadow: P.WASHI_M,
    kasuri: true,
  });
  // Soft vermilion/russet obi peeking at very bottom
  c.fillRect(cx - 13, 58 + breathY, 26, 6, P.VERM_D);
  c.hline(cx - 12, cx + 12, 59 + breathY, P.VERM_M);
  c.hline(cx - 11, cx + 11, 61 + breathY, P.OCHRE_M); // obijime cord

  // Anxious hand raised gently near collar
  const hx = cx + 2;
  const hy = topY + 6;
  c.fillEllipse(hx + 3, hy + 4, 3.8, 3.2, P.SKIN_L);
  c.fillRect(hx, hy, 5, 4, P.SKIN_L);
  c.hline(hx + 1, hx + 4, hy + 2, P.SKIN_M);
  c.vline(hx + 2, hy, hy + 3, P.SKIN_D);
  c.vline(hx + 4, hy, hy + 3, P.SKIN_D);
  c.strokeRect(hx, hy, 6, 6, P.SUMI_SOFT);

  // Fair young worried face
  drawBaseFace(c, {
    cx, headY, rx: 9.0, ry: 10.6,
    skinH: P.SKIN_H, skinL: P.SKIN_L, skinM: P.SKIN_M, skinD: P.SKIN_D, skinS: P.SKIN_S,
    neckW: 7, jawNarrow: 1.0, warmCheeks: true, expr,
  });

  // Soft Meiji front pompadour / side-swept lobes (hisashigami / bin)
  c.fillEllipse(cx, headY - 9, 10.5, 5.2, P.HAIR_D);
  c.fillEllipse(cx - 9, headY - 4, 3.2, 5.5, P.HAIR_D);
  c.fillEllipse(cx + 9, headY - 4, 3.2, 5.5, P.HAIR_D);
  // Hair shine arc
  c.hline(cx - 5, cx + 5, headY - 12, P.HAIR_M);
  c.hline(cx - 3, cx + 3, headY - 11, P.HAIR_L);
  c.vline(cx - 10, headY - 6, headY - 2, P.HAIR_M);
  // Subtle forehead hairline
  c.fillEllipse(cx, headY - 5, 7.2, 2.2, P.SKIN_H);
  c.set(cx - 3, headY - 7, P.HAIR_D);
  c.set(cx + 3, headY - 7, P.HAIR_D);

  // Anxious brow & expressive large eyes
  drawEyesAndBrows(c, {
    cx, eyeY: headY - 1,
    browColor: P.HAIR_D,
    irisColor: P.SUMI,
    browStyle: 'worried',
    eyeSize: 'large',
    expr,
    skinM: P.SKIN_M,
    skinD: P.SKIN_D,
  });

  drawMouth(c, cx, headY + 6, expr, 'worried');
  if (expr === 'shocked') drawShockMarks(c, cx + 14, headY - 6);

  c.autoOutline(P.SUMI, { skipBottomEdge: true });
  return c;
}

// --- Character 6: Kankichi (Tokyo Bookseller) ---
function renderBooksellerFrame(expr) {
  const c = new PixelCanvas(64, 64);
  const breathY = expr === 'idle2' ? 1 : 0;
  const shockY = expr === 'shocked' ? -1 : 0;
  const cx = 32;
  const headY = 23 + breathY + shockY;
  const topY = 39 + breathY;

  // Edo merchant striped kimono
  drawKimonoShoulders(c, {
    cx, topY, halfW: 20,
    haoriD: P.SLATE_D, haoriM: P.SLATE_M, haoriL: P.WASHI_M,
    innerD: P.IND_D, innerM: P.SLATE_M, innerL: P.WASHI_L,
    collarCol: P.WASHI_L, collarShadow: P.WASHI_D,
    striped: true,
  });

  // Dark indigo shopkeeper's apron (maekake) over lower chest/waist
  c.fillRect(cx - 13, 52 + breathY, 26, 12, P.IND_XD);
  c.fillRect(cx - 12, 53 + breathY, 24, 11, P.IND_D);
  // Ochre waist cord tying the maekake
  c.hline(cx - 14, cx + 14, 52 + breathY, P.OCHRE_M);
  c.hline(cx - 14, cx + 14, 53 + breathY, P.OCHRE_D);
  // Small white shop crest circle on apron
  c.strokeEllipse(cx, 58 + breathY, 3, 2.8, P.WASHI_L);
  c.set(cx, 58 + breathY, P.WASHI_L);

  // Blue string-bound woodblock booklet (wahon) held on viewer's right
  const bx = 42;
  const by = 43 + breathY;
  c.fillRect(bx, by, 14, 19, P.IND_B);
  c.fillRect(bx + 1, by + 1, 11, 17, P.IND_M);
  // White vertical title slip (daisen) on left of cover
  c.fillRect(bx + 2, by + 3, 3, 10, P.WASHI_H);
  c.vline(bx + 3, by + 4, by + 11, P.SUMI);
  // Traditional 4-hole white stitched spine on right edge
  c.vline(bx + 12, by + 1, by + 18, P.IND_XD);
  for (let sy = by + 3; sy < by + 18; sy += 4) {
    c.hline(bx + 11, bx + 13, sy, P.WASHI_H);
  }
  c.strokeRect(bx, by, 14, 19, P.SUMI);
  // Merchant's fingers gripping bottom-left of booklet
  c.fillRect(bx - 2, by + 9, 5, 6, P.SKIN_L);
  c.hline(bx - 1, bx + 2, by + 11, P.SKIN_D);
  c.hline(bx - 1, bx + 2, by + 13, P.SKIN_D);
  c.strokeRect(bx - 2, by + 9, 5, 6, P.SUMI_SOFT);

  // Older shrewd merchant face
  drawBaseFace(c, {
    cx, headY, rx: 10.2, ry: 11.2,
    skinH: P.SKIN_H, skinL: P.SKIN_L, skinM: P.SKIN_M, skinD: P.SKIN_D, skinS: P.SKIN_S,
    neckW: 9, jawNarrow: 0.3, elderLines: true, warmCheeks: true, expr,
  });

  // Receding/high Edo-merchant crown with neat gray-black tufts along sides
  c.fillEllipse(cx, headY - 9, 9.6, 3.8, P.SKIN_H); // shiny balding forehead crown
  c.fillEllipse(cx - 9, headY - 5, 3.4, 5.5, P.HAIR_D);
  c.fillEllipse(cx + 9, headY - 5, 3.4, 5.5, P.HAIR_D);
  c.fillRect(cx - 11, headY - 7, 3, 8, P.GRAY_D);
  c.fillRect(cx + 9, headY - 7, 3, 8, P.GRAY_D);
  c.vline(cx - 10, headY - 5, headY - 1, P.GRAY_L);
  c.vline(cx + 10, headY - 5, headY - 1, P.GRAY_M);
  // Thin wispy top fringe
  c.hline(cx - 6, cx + 6, headY - 12, P.GRAY_D);
  c.hline(cx - 4, cx + 3, headY - 11, P.GRAY_M);

  // Eyes & kindly shrewd brows
  drawEyesAndBrows(c, {
    cx, eyeY: headY - 1,
    browColor: P.GRAY_D,
    irisColor: P.SUMI,
    browStyle: 'kind',
    eyeSize: 'normal',
    expr,
    skinM: P.SKIN_M,
    skinD: P.SKIN_D,
  });

  // Small round spectacles perched neatly on nose
  const ey = headY;
  for (const gx of [cx - 4, cx + 4]) {
    c.hline(gx - 2, gx + 2, ey - 2, P.SLATE_D);
    c.hline(gx - 2, gx + 2, ey + 2, P.SLATE_D);
    c.vline(gx - 3, ey - 1, ey + 1, P.SLATE_D);
    c.vline(gx + 3, ey - 1, ey + 1, P.SLATE_D);
    c.set(gx - 2, ey - 1, P.WHITE); // bright lens glint
  }
  c.hline(cx - 1, cx + 1, ey, P.SLATE_M);

  drawMouth(c, cx, headY + 6, expr, 'gentle');
  if (expr === 'shocked') drawShockMarks(c, cx + 15, headY - 6);

  c.autoOutline(P.SUMI, { skipBottomEdge: true });
  return c;
}

function buildCharacterStrip(renderFrameFn) {
  const strip = new PixelCanvas(384, 64);
  for (let i = 0; i < FRAMES.length; i++) {
    const frame = renderFrameFn(FRAMES[i]);
    strip.blit(frame, i * 64, 0);
  }
  return strip;
}

// ---------------------------------------------------------------------------
// 5. Four Carved Wooden Hanko Stamps (48x48, transparent bg)
// ---------------------------------------------------------------------------

function buildHankoStamp(bandColors) {
  const { dark, base, light, hi } = bandColors;
  const c = new PixelCanvas(48, 48);

  // Soft cast shadow at very bottom base
  c.fillEllipse(24, 42, 18, 4.2, P.SHADOW_SOFT);

  // Carved wooden block base (three-quarter view)
  // Ink-stained seal pad rim at bottom
  c.fillRect(8, 37, 32, 5, dark);
  c.fillRect(9, 38, 30, 3, base);
  c.hline(9, 38, 41, P.SUMI);

  // Colored painted ink band wrapping middle of wooden block
  c.fillRect(7, 30, 34, 8, base);
  c.fillRect(8, 31, 32, 3, light);
  c.fillRect(28, 30, 13, 8, dark); // right-side shading
  c.hline(8, 25, 31, hi); // crisp catchlight
  // Small white/cream engraved notch emblem at center-front of band
  c.fillRect(21, 32, 6, 4, P.WASHI_L);
  c.fillRect(22, 33, 4, 2, dark);

  // Upper beveled wooden shoulders of stamp block
  c.fillPolygon([
    [10, 23],
    [38, 23],
    [41, 30],
    [7, 30],
  ], P.WOOD_M);
  c.fillPolygon([
    [11, 24],
    [37, 24],
    [39, 29],
    [9, 29],
  ], P.WOOD_L);
  // Right-side bevel shade
  c.fillPolygon([
    [28, 23],
    [38, 23],
    [41, 30],
    [29, 30],
  ], P.WOOD_D);
  // Subtle wood grain & top edge highlight
  c.hline(11, 27, 24, P.WOOD_H);
  c.hline(8, 40, 29, P.WOOD_XD);

  // Cast shadow of the handle onto top wooden face
  c.fillEllipse(25, 26, 7.5, 2.5, P.WOOD_XD);

  // Turned wooden stem / neck
  c.fillRect(20, 15, 8, 11, P.WOOD_M);
  c.fillRect(20, 15, 3, 11, P.WOOD_L);
  c.fillRect(25, 15, 3, 11, P.WOOD_D);
  c.hline(20, 27, 16, P.WOOD_XD); // shadow under knob

  // Round turned wooden top knob with smooth diagonal 3D shading
  c.fillEllipse(24, 11, 9.5, 7.5, P.WOOD_M);
  for (let y = 3; y <= 19; y++) {
    for (let x = 14; x <= 34; x++) {
      const dx = (x - 24) / 9.5;
      const dy = (y - 11) / 7.5;
      if (dx * dx + dy * dy > 1.0) continue;
      if (dx + dy > 0.55) {
        c.set(x, y, P.WOOD_D);
      } else if (dx + dy < -0.35) {
        c.set(x, y, P.WOOD_L);
      }
      if (dx + dy < -0.78) {
        c.set(x, y, P.WOOD_H);
      }
    }
  }
  // Brass cap button on very crown of knob
  c.fillEllipse(24, 7, 3.2, 1.8, P.OCHRE_M);
  c.hline(22, 24, 6, P.OCHRE_H);

  // Crisp internal wood-seam lines
  c.hline(7, 40, 30, P.SUMI_SOFT);
  c.hline(8, 39, 37, P.SUMI_SOFT);

  c.autoOutline(P.SUMI);
  return c;
}

// ---------------------------------------------------------------------------
// 6. Four Pixelated Kanji Ink-Seal Imprints (64x44, transparent bg)
//    Hand-crafted 20x24 pixel kanji glyphs for crisp legibility
// ---------------------------------------------------------------------------

const KANJI_GLYPHS = {
  // 迷 (superstition - left)
  mei: [
    '....................',
    '..##........##......',
    '...##......#..#.....',
    '....#...#..##...#...',
    '.........#.##..#....',
    '..........###.#.....',
    '.####..###########..',
    '...##......##.......',
    '...#......####......',
    '..##.....##.##......',
    '..###...##..###.....',
    '....#..##...####....',
    '....#.##....##.##...',
    '...##.#.....##..##..',
    '...##.......##......',
    '..###.......##......',
    '.##.##......##......',
    '.#...####...##......',
    '.......###########..',
    '..........########..',
    '....................',
    '....................',
    '....................',
    '....................',
  ],
  // 信 (superstition - right)
  shin: [
    '....................',
    '....##.....##.......',
    '...##......###......',
    '...##.......##......',
    '..##...###########..',
    '..###...............',
    '.####....#######....',
    '#.##................',
    '..##.....#######....',
    '..##................',
    '..##.....#######....',
    '..##................',
    '..##....#########...',
    '..##....##.....##...',
    '..##....##.....##...',
    '..##....##.....##...',
    '..##....##.....##...',
    '..##....#########...',
    '..##....##.....##...',
    '..##................',
    '....................',
    '....................',
    '....................',
    '....................',
  ],
  // 宗 (religion - left)
  shu: [
    '....................',
    '.........##.........',
    '.........##.........',
    '..################..',
    '..##............##..',
    '..##............##..',
    '..#....######....#..',
    '....................',
    '....................',
    '....############....',
    '.........##.........',
    '.........##.........',
    '.....#...##...#.....',
    '....##...##...##....',
    '...##....##....##...',
    '..##.....##.....##..',
    '.##......##......##.',
    '........###.........',
    '.......###..........',
    '....................',
    '....................',
    '....................',
    '....................',
    '....................',
  ],
  // 教 (religion - right)
  kyo: [
    '....................',
    '.....##.......##....',
    '.....##......##.....',
    '..#######....##.....',
    '.....##.##..#######.',
    '.....####...##..##..',
    '.#########.##...##..',
    '......##...#....##..',
    '....###........##...',
    '..######....#..##...',
    '......##....##.##...',
    '.....##......###....',
    '.#########...###....',
    '.....##.....####....',
    '.....##....##..##...',
    '.....##...##...##...',
    '....###..##.....##..',
    '...###..##.......##.',
    '....................',
    '....................',
    '....................',
    '....................',
    '....................',
    '....................',
  ],
  // 国 (state - left)
  koku: [
    '....................',
    '..################..',
    '..##............##..',
    '..##............##..',
    '..##..########..##..',
    '..##.....##.....##..',
    '..##.....##.....##..',
    '..##.....##.....##..',
    '..##...######...##..',
    '..##.....##.....##..',
    '..##.....##.##..##..',
    '..##.....##..##.##..',
    '..##.....##..##.##..',
    '..##.....##.....##..',
    '..##.##########.##..',
    '..##............##..',
    '..##............##..',
    '..################..',
    '..##............##..',
    '....................',
    '....................',
    '....................',
    '....................',
    '....................',
  ],
  // 祭 (state - right)
  sai: [
    '....................',
    '.....##.............',
    '....######..######..',
    '...##...##.....##...',
    '..##.##.##..#.##....',
    '.##...###....###....',
    '....###....###.##...',
    '..###....###....##..',
    '.##...#######....##.',
    '....................',
    '....############....',
    '.........##.........',
    '.........##.........',
    '.....#...##...#.....',
    '....##...##...##....',
    '...##....##....##...',
    '..##.....##.....##..',
    '........###.........',
    '.......###..........',
    '....................',
    '....................',
    '....................',
    '....................',
    '....................',
  ],
  // 民 (folklore - left)
  min: [
    '....................',
    '...#############....',
    '...##.........##....',
    '...##.........##....',
    '...##.........##....',
    '...#############....',
    '...##....##.........',
    '...##....##.........',
    '...##....##.........',
    '...##.###########...',
    '...##.....##........',
    '...##.....###.......',
    '...##......##.......',
    '...##.......##......',
    '...##........##.....',
    '...##...##....##.##.',
    '...##..##......###..',
    '...#####........##..',
    '...###..............',
    '....................',
    '....................',
    '....................',
    '....................',
    '....................',
  ],
  // 俗 (folklore - right)
  zoku: [
    '....................',
    '....##..............',
    '...##....#.....#....',
    '...##...##......##..',
    '..##...##........##.',
    '..###....##..##.....',
    '.####.....####......',
    '#.##.....##..##.....',
    '..##....##....##....',
    '..##...##......##...',
    '..##..##........##..',
    '..##....########....',
    '..##....##....##....',
    '..##....##....##....',
    '..##....##....##....',
    '..##....##....##....',
    '..##....########....',
    '..##....##....##....',
    '..##................',
    '....................',
    '....................',
    '....................',
    '....................',
    '....................',
  ],
};

function buildInkSeal(leftKey, rightKey, colors, seed) {
  const { main, dark, light } = colors;
  const c = new PixelCanvas(64, 44);

  // Outer 2px seal border with gently clipped corners
  for (let x = 3; x <= 60; x++) {
    c.set(x, 2, main);
    c.set(x, 3, dark);
    c.set(x, 40, dark);
    c.set(x, 41, main);
  }
  for (let y = 3; y <= 40; y++) {
    c.set(2, y, main);
    c.set(3, y, dark);
    c.set(60, y, dark);
    c.set(61, y, main);
  }
  // Inner 1px seal rule
  c.strokeRect(6, 6, 52, 32, main);
  // Subtle corner ornament dots inside double border
  c.set(4, 4, light);
  c.set(59, 4, light);
  c.set(4, 39, light);
  c.set(59, 39, light);

  // Render the two 20x24 kanji glyphs cleanly centered inside (y=11..34)
  const leftGlyph = KANJI_GLYPHS[leftKey];
  const rightGlyph = KANJI_GLYPHS[rightKey];
  c.drawBitmap(10, 12, leftGlyph, { '#': dark });
  c.drawBitmap(34, 12, rightGlyph, { '#': dark });

  // Apply subtle vintage hanko ink-bleed / paper-grain texture
  // (keeps glyph readability 100% sharp while giving tactile stamped character)
  for (let y = 2; y < 42; y++) {
    for (let x = 2; x < 62; x++) {
      if (c.alphaAt(x, y) === 0) continue;
      const h = hash2(x, y, seed);
      const isBorder = x <= 6 || x >= 57 || y <= 6 || y >= 37;
      if (isBorder && h < 0.09) {
        // Tiny ink skip along border edge
        c.clearPx(x, y);
      } else if (!isBorder && h < 0.04) {
        // Lighten single ink-grain pixels inside thick strokes
        c.set(x, y, light);
      } else if (h > 0.86) {
        c.set(x, y, main);
      }
    }
  }

  return c;
}

// ---------------------------------------------------------------------------
// 7. Desk Props & Animated Office Window
// ---------------------------------------------------------------------------

// prop-tray.png (128x36) — wooden inbox/turn-in tray with paper nameplate
function buildPropTray() {
  const c = new PixelCanvas(128, 36);

  // Soft base shadow
  c.fillRect(5, 32, 118, 3, P.SHADOW_SOFT);

  // Back wall & recessed dark tray interior
  c.fillPolygon([
    [8, 4],
    [120, 4],
    [125, 16],
    [3, 16],
  ], P.WOOD_D);
  c.fillPolygon([
    [12, 7],
    [116, 7],
    [120, 16],
    [8, 16],
  ], P.WOOD_XD);

  // Peek of neatly filed washi papers resting inside tray
  c.fillRect(16, 9, 96, 7, P.WASHI_M);
  c.fillRect(18, 11, 92, 5, P.WASHI_L);
  c.hline(18, 109, 10, P.WASHI_D);

  // Front wooden wall of tray (angled sides + thick front plank)
  c.fillRect(3, 16, 122, 16, P.WOOD_M);
  c.fillRect(5, 17, 118, 4, P.WOOD_L);
  c.hline(4, 123, 17, P.WOOD_H);
  c.fillRect(4, 28, 120, 4, P.WOOD_D);
  // Subtle wood grain streaks
  for (let y = 19; y <= 29; y += 3) {
    c.hline(8, 36, y, P.WOOD_D);
    c.hline(92, 120, y, P.WOOD_D);
  }
  // Angled side trim joints
  c.fillRect(3, 16, 5, 16, P.WOOD_L);
  c.fillRect(120, 16, 5, 16, P.WOOD_D);
  c.vline(8, 16, 31, P.WOOD_XD);
  c.vline(119, 16, 31, P.WOOD_XD);

  // Brass corner rivets
  for (const [rx, ry] of [[5, 19], [5, 28], [122, 19], [122, 28]]) {
    c.fillRect(rx, ry, 2, 2, P.OCHRE_M);
    c.set(rx, ry, P.OCHRE_H);
  }

  // Brass-framed washi paper nameplate in center front
  const nx = 40;
  const ny = 19;
  const nw = 48;
  const nh = 11;
  c.fillRect(nx - 1, ny - 1, nw + 2, nh + 2, P.OCHRE_D);
  c.strokeRect(nx - 1, ny - 1, nw + 2, nh + 2, P.OCHRE_M);
  c.fillRect(nx, ny, nw, nh, P.WASHI_H);
  c.hline(nx, nx + nw - 1, ny + nh - 1, P.WASHI_M);
  // Tiny brass tack pins holding nameplate
  c.set(nx + 2, ny + 5, P.OCHRE_D);
  c.set(nx + nw - 3, ny + 5, P.OCHRE_D);

  // Mini crisp pixel strokes reading "提出!" on nameplate
  const labelRows = [
    '.#..####...#...#..#.',
    '###.#..#..###..#..#.',
    '.#..####...#...#..#.',
    '###..##...#####...#.',
    '.#..####....#.......',
    '.#.#.#.#..#####...#.',
  ];
  c.drawBitmap(nx + 14, ny + 2, labelRows, { '#': P.VERM_M });

  c.autoOutline(P.SUMI);
  return c;
}

// prop-timecard.png (56x72) — Meiji wooden/cardboard punch timecard with punch slots
function buildPropTimecard() {
  const c = new PixelCanvas(56, 72);

  // Shadow
  c.fillRect(8, 7, 43, 62, P.SHADOW_SOFT);

  // Wooden backing board slightly visible at top & bottom lip
  c.fillRect(5, 4, 46, 64, P.WOOD_M);
  c.fillRect(6, 5, 44, 62, P.WOOD_L);
  c.fillRect(46, 5, 4, 62, P.WOOD_D);
  c.strokeRect(5, 4, 46, 64, P.WOOD_XD);

  // Stiff washi cardboard timecard inset
  const cx = 9;
  const cy = 8;
  const cw = 38;
  const ch = 56;
  c.fillRect(cx, cy, cw, ch, P.WASHI_L);
  c.fillRect(cx + 1, cy + 1, cw - 3, ch - 3, P.WASHI_H);
  c.vline(cx + cw - 1, cy, cy + ch - 1, P.WASHI_D);
  c.hline(cx, cx + cw - 1, cy + ch - 1, P.WASHI_D);

  // Top hanging brass eyelet
  c.fillEllipse(28, 12, 3.2, 3.2, P.OCHRE_M);
  c.fillEllipse(28, 12, 1.5, 1.5, P.WOOD_XD);
  c.set(26, 10, P.OCHRE_H);

  // Vermilion Meiji bureau header band
  c.fillRect(cx + 2, cy + 9, cw - 4, 7, P.VERM_M);
  c.hline(cx + 2, cx + cw - 3, cy + 9, P.VERM_L);
  // Subtle cream title ticks inside header
  for (let x = cx + 6; x <= cx + cw - 8; x += 5) {
    c.fillRect(x, cy + 11, 3, 3, P.WASHI_H);
  }

  // Ruled punch grid rows
  const gridTop = cy + 20;
  c.vline(cx + 14, gridTop, cy + ch - 8, P.WASHI_S);
  c.vline(cx + 25, gridTop, cy + ch - 8, P.WASHI_S);
  for (let r = 0; r < 6; r++) {
    const ry = gridTop + r * 5;
    c.hline(cx + 3, cx + cw - 4, ry, P.WASHI_D);
    // Tiny date ink mark in left column
    c.hline(cx + 5, cx + 11, ry + 2, P.SLATE_M);
  }

  // Punched dark slots in the first 4 rows (showing clock-in / clock-out punches!)
  const punches = [
    [cx + 17, gridTop + 1],
    [cx + 28, gridTop + 1],
    [cx + 17, gridTop + 6],
    [cx + 28, gridTop + 6],
    [cx + 17, gridTop + 11],
    [cx + 28, gridTop + 11],
    [cx + 17, gridTop + 16],
  ];
  for (const [px, py] of punches) {
    c.fillRect(px, py, 5, 3, P.SUMI);
    c.hline(px + 1, px + 4, py, P.WOOD_XD);
  }

  // Tiny round vermilion clerk seal stamped at bottom-right
  c.fillEllipse(cx + cw - 8, cy + ch - 6, 3.2, 3.2, P.VERM_B);
  c.set(cx + cw - 8, cy + ch - 6, P.WASHI_H);

  c.autoOutline(P.SUMI);
  return c;
}

// prop-stack.png (64x84) — stacked tied washi case dossiers with vermilion ribbon
function buildPropStack() {
  const c = new PixelCanvas(64, 84);

  // Soft shadow underneath bottom dossier
  c.fillRect(10, 14, 49, 67, P.SHADOW_SOFT);

  // Layered bottom sheets (4 stacked dossiers slightly staggered)
  const layers = [
    { x: 10, y: 12, col: P.WASHI_S, edge: P.WOOD_D },
    { x: 9, y: 10, col: P.WASHI_D, edge: P.WASHI_S },
    { x: 7, y: 8, col: P.WASHI_M, edge: P.WASHI_D },
    { x: 6, y: 5, col: P.WASHI_L, edge: P.WASHI_M },
  ];
  for (const l of layers) {
    c.fillRect(l.x, l.y, 46, 66, l.col);
    c.strokeRect(l.x, l.y, 46, 66, P.SUMI_SOFT);
    // Visible page edge striations at bottom
    c.hline(l.x + 1, l.x + 44, l.y + 64, l.edge);
  }

  // Top dossier cover detail (x=6..51, y=5..70)
  const tx = 6;
  const ty = 5;
  c.fillRect(tx + 1, ty + 1, 44, 63, P.WASHI_H);
  c.fillRect(tx + 38, ty + 1, 7, 63, P.WASHI_L); // subtle right shade
  c.hline(tx + 1, tx + 44, ty + 63, P.WASHI_M);

  // Traditional red-ruled Japanese bureaucratic ledger border on top dossier
  c.strokeRect(tx + 4, ty + 5, 38, 55, P.VERM_M);
  // Vertical Japanese text brush columns
  const cols = [tx + 35, tx + 30, tx + 25, tx + 18, tx + 13];
  for (let i = 0; i < cols.length; i++) {
    const x = cols[i];
    const len = 34 - (i % 3) * 7;
    for (let y = ty + 10; y < ty + 10 + len; y += 3) {
      c.fillRect(x, y, 2, 2, P.SUMI_SOFT);
    }
  }
  // Small indigo dossier seal at bottom-left
  c.strokeRect(tx + 8, ty + 46, 8, 9, P.IND_D);
  c.fillRect(tx + 10, ty + 48, 4, 5, P.IND_M);

  // Vermilion cloth ribbon wrapping stack both horizontally and vertically
  // Horizontal band
  c.fillRect(tx - 1, ty + 27, 50, 5, P.VERM_M);
  c.hline(tx - 1, tx + 48, ty + 27, P.VERM_L);
  c.hline(tx - 1, tx + 48, ty + 31, P.VERM_XD);
  // Vertical band
  c.fillRect(tx + 20, ty - 1, 5, 72, P.VERM_M);
  c.vline(tx + 20, ty - 1, ty + 70, P.VERM_L);
  c.vline(tx + 24, ty - 1, ty + 70, P.VERM_XD);

  // Crisp tied ribbon bow at intersection (cx = tx + 22, cy = ty + 29)
  const kx = tx + 22;
  const ky = ty + 29;
  // Left & right bow loops
  c.fillEllipse(kx - 5, ky - 1, 4.2, 3, P.VERM_L);
  c.fillEllipse(kx - 5, ky, 2.2, 1.3, P.VERM_D);
  c.fillEllipse(kx + 5, ky - 1, 4.2, 3, P.VERM_L);
  c.fillEllipse(kx + 5, ky, 2.2, 1.3, P.VERM_D);
  // Trailing bow tails
  c.line(kx - 1, ky + 2, kx - 5, ky + 9, P.VERM_M);
  c.line(kx - 2, ky + 2, kx - 6, ky + 8, P.VERM_L);
  c.line(kx + 1, ky + 2, kx + 6, ky + 10, P.VERM_M);
  c.line(kx + 2, ky + 2, kx + 7, ky + 9, P.VERM_D);
  // Center knot
  c.fillRect(kx - 2, ky - 2, 5, 5, P.VERM_H);
  c.strokeRect(kx - 2, ky - 2, 5, 5, P.VERM_XD);

  c.autoOutline(P.SUMI);
  return c;
}

// prop-brush.png (40x40) — bamboo sumi calligraphy brush tipped with black ink
function buildPropBrush() {
  const c = new PixelCanvas(40, 40);

  // Diagonal bamboo handle from upper-right (34, 5) down-left to ferrule (14, 25)
  for (let t = 0; t <= 20; t++) {
    const x = 34 - t;
    const y = 5 + t;
    c.set(x, y - 1, P.OCHRE_H);
    c.set(x, y, P.OCHRE_L);
    c.set(x + 1, y, P.OCHRE_M);
    c.set(x + 1, y + 1, P.OCHRE_D);
    // Bamboo node rings
    if (t === 6 || t === 14) {
      c.set(x - 1, y - 1, P.WOOD_D);
      c.set(x, y, P.WOOD_D);
      c.set(x + 1, y + 1, P.WOOD_XD);
      c.set(x + 2, y + 1, P.WOOD_D);
    }
  }
  // End cap at upper-right
  c.fillRect(34, 4, 3, 3, P.WOOD_M);
  c.set(34, 4, P.OCHRE_H);

  // Dark lacquered ferrule collar joining handle & bristles
  for (let t = 0; t < 4; t++) {
    const x = 14 - t;
    const y = 25 + t;
    c.set(x - 1, y - 1, P.SLATE_M);
    c.set(x, y, P.SLATE_D);
    c.set(x + 1, y + 1, P.SUMI_SOFT);
  }

  // Tapered brush bristle tuft: cream base -> glossy wet sumi black tip at (4, 35)
  c.fillPolygon([
    [11, 26],
    [14, 29],
    [9, 34],
    [5, 36],
    [6, 31],
  ], P.WASHI_L);
  c.fillPolygon([
    [10, 29],
    [12, 31],
    [8, 35],
    [4, 36],
    [5, 32],
  ], P.SUMI);
  // Crisp tapered wet ink point & tiny specular highlight
  c.set(4, 36, P.SUMI);
  c.set(3, 36, P.SUMI);
  c.set(6, 33, P.SLATE_L); // wet ink gleam

  c.autoOutline(P.SUMI);
  return c;
}

// prop-undo.png (48x56) — pinned scrap-paper Undo note with curved arrow
function buildPropUndo() {
  const c = new PixelCanvas(48, 56);

  // Soft shadow
  c.fillRect(9, 12, 34, 40, P.SHADOW_SOFT);

  // Slightly uneven torn scrap of washi paper
  c.fillPolygon([
    [7, 10],
    [41, 9],
    [40, 44],
    [33, 50],
    [8, 49],
  ], P.WASHI_L);
  c.fillPolygon([
    [8, 11],
    [39, 10],
    [38, 43],
    [32, 48],
    [9, 47],
  ], P.WASHI_H);

  // Dog-eared curled bottom-right corner
  c.fillPolygon([
    [32, 43],
    [40, 43],
    [33, 50],
  ], P.WASHI_D);
  c.line(32, 43, 40, 43, P.WASHI_S);
  c.line(32, 43, 32, 49, P.WASHI_S);

  // Subtle horizontal notebook rules
  for (let y = 18; y <= 42; y += 6) {
    c.hline(11, 36, y, P.WASHI_M);
  }

  // Round brass/vermilion pushpin at top-center
  c.fillEllipse(24, 9, 4.2, 4.2, P.VERM_D);
  c.fillEllipse(24, 8, 3.6, 3.6, P.VERM_L);
  c.set(22, 7, P.OCHRE_H); // specular pin dot
  c.set(24, 13, P.SUMI_SOFT); // tiny pin shadow

  // Bold, unmistakable curved Undo arrow (↩) in sumi ink
  const arrowRows = [
    '.....##.............',
    '....###.............',
    '...####.............',
    '..#############.....',
    '.###############....',
    '..####........###...',
    '...###.........###..',
    '....##..........##..',
    '................##..',
    '................##..',
    '...............###..',
    '......###########...',
    '......##########....',
  ];
  c.drawBitmap(14, 21, arrowRows, { '#': P.SUMI });
  // Small vermilion seal dot at bottom-left
  c.fillRect(12, 42, 4, 4, P.VERM_M);
  c.set(13, 43, P.WASHI_H);

  c.autoOutline(P.SUMI);
  return c;
}

// bg-office-window.png (160x180 = two 80x180 frames side-by-side)
function renderWindowFrame(frameIdx, weather) {
  const c = new PixelCanvas(80, 180);

  // All editions share the wooden casing, pine and skyline. Four bands
  // of open sky change with the light outside the witness's counter.
  const skies = {
    rain: [P.IND_XD, P.IND_D, P.SLATE_D, P.SLATE_M, P.WOOD_M],
    evening: [P.IND_D, P.SLATE_L, P.SKIN_D, P.OCHRE_M, P.OCHRE_L],
    overcast: [P.SLATE_L, P.SLATE_H, P.JADE_H, P.WASHI_M, P.WASHI_D],
  };
  const [high, upper, middle, low, horizon] = skies[weather];
  const cuts = [41, 81, 117, 145];
  for (let y = 6; y < 174; y++) {
    const band = y < 42 ? high : y < 82 ? upper : y < 118 ? middle : y < 146 ? low : horizon;
    c.hline(6, 73, y, band);
    if (cuts.includes(y)) {
      const fleck = weather === 'rain' ? (y === 145 ? P.OCHRE_D : P.SLATE_D) : low;
      for (let x = 6; x <= 73; x += 2) c.set(x, y, fleck);
    }
  }
  const haze = weather === 'overcast' ? P.SLATE_H : P.OCHRE_D;
  c.ditherRect(6, 148, 68, 12, horizon, haze, 2);
  c.fillRect(6, 158, 68, 16, P.SLATE_XD);
  if (weather === 'evening') {
    c.fillEllipse(24, 117, 9, 9, P.OCHRE_L);
    c.fillEllipse(24, 117, 6, 6, P.OCHRE_H);
    c.hline(10, 27, 119, P.SKIN_D);
  } else if (weather === 'overcast') {
    for (const [x, y, width] of [[12, 27, 14], [28, 24, 9], [44, 75, 16], [10, 110, 9]]) {
      c.hline(x + frameIdx, x + width + frameIdx, y, P.SLATE_D);
      c.hline(x + 4 + frameIdx, x + width + 4 + frameIdx, y + 2, P.SLATE_L);
    }
  }

  // 2. Distant Meiji tiled roof silhouettes along lower pane
  c.fillPolygon([
    [6, 156],
    [24, 142],
    [42, 154],
    [42, 174],
    [6, 174],
  ], P.SLATE_XD);
  c.fillPolygon([
    [36, 152],
    [58, 138],
    [74, 148],
    [74, 174],
    [36, 174],
  ], P.SUMI_SOFT);
  // Roof ridge highlight
  c.line(6, 156, 24, 142, P.SLATE_M);
  c.line(24, 142, 42, 154, P.SLATE_D);
  c.line(36, 152, 58, 138, P.SLATE_M);
  // Warm glowing paper-lantern window on distant house (subtle flicker between frames!)
  const glow = frameIdx === 0 ? P.OCHRE_L : P.OCHRE_H;
  c.fillRect(50, 154, 6, 8, glow);
  c.fillRect(51, 155, 4, 6, P.OCHRE_H);
  c.fillRect(19, 157, 4, 5, frameIdx === 0 ? P.OCHRE_M : P.OCHRE_L);

  // 3. Gnarled Japanese pine bough sweeping in from upper-right
  // Branch wood
  c.line(74, 48, 52, 56, P.WOOD_XD);
  c.line(74, 49, 52, 57, P.WOOD_D);
  c.line(74, 50, 52, 58, P.WOOD_XD);
  c.line(54, 56, 30, 48, P.WOOD_XD);
  c.line(54, 57, 30, 49, P.WOOD_D);
  c.line(50, 57, 40, 72, P.WOOD_XD);
  c.line(64, 52, 56, 36, P.WOOD_XD);

  // Layered organic pine needle clusters (subtle 1px breeze shift on frame 1)
  const sway = frameIdx === 1 ? 1 : 0;
  const clusters = [
    [62, 34 + sway, 12, 6],
    [46, 44, 11, 5],
    [28, 46 + sway, 10, 5],
    [58, 54, 12, 6],
    [38, 70 + sway, 10, 5],
    [68, 66, 9, 5],
  ];
  for (const [px, py, rx, ry] of clusters) {
    c.fillEllipse(px, py + 1, rx, ry, P.JADE_XD);
    c.fillEllipse(px - 1, py - 1, rx - 2, ry - 1.5, P.JADE_D);
    // Organic tufted pine needle spikes along upper & outer rim
    for (let a = -rx + 1; a <= rx - 1; a += 2) {
      const tuft = (Math.abs(a * 7 + px) % 3);
      c.vline(px + a, py - ry - tuft + 1, py - ry + 2, tuft === 0 ? P.JADE_M : P.JADE_D);
      if (a % 4 === 0) c.set(px + a, py + ry + 1, P.JADE_XD);
    }
    for (let a = -rx + 3; a <= rx - 3; a += 3) {
      c.set(px + a, py - ry + 2, P.JADE_L);
    }
  }

  // 4. Diagonal raindrop streaks shifted smoothly between Frame 0 and Frame 1
  const rainDrops = [
    [14, 18], [32, 12], [58, 22], [22, 46], [44, 38], [66, 52],
    [16, 76], [36, 68], [54, 84], [26, 104], [48, 98], [68, 112],
    [14, 130], [34, 124], [58, 134], [20, 152], [44, 148], [64, 158],
    [28, 28], [62, 8], [12, 96], [40, 114], [52, 62], [18, 60],
  ];
  for (let i = 0; i < (weather === 'rain' ? rainDrops.length : 0); i++) {
    const [bx, by] = rainDrops[i];
    const rx = ((bx - frameIdx * 4 + 68) % 68) + 6;
    const ry = ((by + frameIdx * 10) % 162) + 8;
    const len = (i % 3 === 0) ? 7 : 5;
    c.line(rx, ry, rx - 2, ry + len, P.IND_H);
    c.set(rx - 2, ry + len, P.SLATE_H);
  }

  // Subtle diagonal glass pane sheen
  for (let d = 0; d < 18; d++) {
    c.set(14 + d, 28 - d, [230, 236, 240, 32]);
    c.set(15 + d, 28 - d, [230, 236, 240, 22]);
    c.set(44 + d, 108 - d, [230, 236, 240, 28]);
  }

  // 5. Meiji wooden lattice (koshi) window mullions & outer mahogany casing
  // Inner vertical center mullion
  c.fillRect(38, 6, 4, 168, P.WOOD_D);
  c.vline(38, 6, 173, P.WOOD_L);
  c.vline(41, 6, 173, P.WOOD_XD);

  // Inner horizontal wooden lattice bars (creating 4x2 traditional Meiji panes)
  const hBars = [48, 92, 136];
  for (const hy of hBars) {
    c.fillRect(6, hy, 68, 4, P.WOOD_D);
    c.hline(6, 73, hy, P.WOOD_L);
    c.hline(6, 73, hy + 3, P.WOOD_XD);
  }

  // Outer heavy wooden window frame & deep sill
  // Top casing
  c.fillRect(0, 0, 80, 8, P.WOOD_M);
  c.hline(0, 79, 0, P.SUMI);
  c.hline(1, 78, 1, P.WOOD_L);
  c.hline(6, 73, 7, P.WOOD_XD);
  // Left & right side jambs
  c.fillRect(0, 0, 7, 180, P.WOOD_M);
  c.vline(0, 0, 179, P.SUMI);
  c.vline(1, 1, 178, P.WOOD_L);
  c.vline(6, 7, 172, P.WOOD_XD);

  c.fillRect(73, 0, 7, 180, P.WOOD_D);
  c.vline(73, 7, 172, P.WOOD_M);
  c.vline(79, 0, 179, P.SUMI);

  // Bottom window sill (thick mahogany ledge with warm highlight)
  c.fillRect(0, 171, 80, 9, P.WOOD_M);
  c.hline(0, 79, 171, P.WOOD_H);
  c.hline(0, 79, 172, P.WOOD_L);
  c.fillRect(0, 176, 80, 3, P.WOOD_D);
  c.hline(0, 79, 179, P.SUMI);

  return c;
}

function buildOfficeWindow(weather) {
  const strip = new PixelCanvas(160, 180);
  strip.blit(renderWindowFrame(0, weather), 0, 0);
  strip.blit(renderWindowFrame(1, weather), 80, 0);
  return strip;
}

// ---------------------------------------------------------------------------
// 7b. Full-Scene Pixel-Art Backgrounds (The Censor's Desk Palette & Geometry)
// ---------------------------------------------------------------------------

const SCENE = {
  // Menu dither & frame
  MENU_LIGHT: hex('#525552'),
  MENU_DARK: hex('#4A4E4C'),
  MENU_SHADE: hex('#434746'),
  MENU_INNER: hex('#2D3B42'),
  MENU_BORDER: hex('#1F2D36'),

  // Top-down mahogany desk planks
  MAHOG_HI: hex('#733D36'),
  MAHOG_BASE: hex('#65342E'),
  MAHOG_MID: hex('#5F302A'),
  MAHOG_DARK: hex('#582B25'),
  MAHOG_DEEP: hex('#4E2621'),
  MAHOG_SEAM: hex('#42201C'),
  MAHOG_SHAD: hex('#361A16'),

  // Olive-green desk blotter mat
  BLOT_HI: hex('#726A38'),
  BLOT_WARM: hex('#6C6534'),
  BLOT_BASE: hex('#665F30'),
  BLOT_WEAR: hex('#5A5429'),
  BLOT_DEEP: hex('#504B24'),
  BLOT_OUTLINE: hex('#262121'),
  BLOT_INK: hex('#3E3B23'),
  BLOT_INK_D: hex('#312F1C'),
  BLOT_GHOST_V: hex('#724C30'),
  BLOT_GHOST_I: hex('#4B5239'),

  // Hearing room plaster, wood & window
  WALL_HI: hex('#B5A79D'),
  WALL_BASE: hex('#A99A90'),
  WALL_TEXT: hex('#9E8F85'),
  WALL_MOLD: hex('#8F8078'),
  WALL_SHAD: hex('#7B6E66'),

  BLIND_HI: hex('#7A673E'),
  BLIND_MID: hex('#665531'),
  BLIND_DARK: hex('#524425'),
  BLIND_DEEP: hex('#3F341C'),

  SKY_TOP: hex('#C8D0C4'),
  SKY_MID: hex('#B1BDB4'),
  SKY_LOW: hex('#8EA09B'),
  SKY_MIST: hex('#758884'),
  SKY_ROOF: hex('#5C6D6B'),
  RAIN_HI: hex('#E4ECE3'),
  RAIN_MID: hex('#CFDAD1'),

  SHELF_HI: hex('#A1854D'),
  SHELF_L: hex('#896F3C'),
  SHELF_D: hex('#70562D'),
  SHELF_DEEP: hex('#564020'),
  SHELF_BACK: hex('#433119'),

  OAK_HI: hex('#BC9A6E'),
  OAK_L: hex('#AB885D'),
  OAK_M: hex('#9B794F'),
  OAK_D: hex('#8E6D45'),
  OAK_PANEL: hex('#795B38'),
  OAK_GRAIN: hex('#6B4F30'),
  OAK_SHAD: hex('#543D24'),
  OAK_EDGE: hex('#3B2B1E'),

  // Hearing dark slate desk mat
  MAT_HI: hex('#323940'),
  MAT_TEXT: hex('#2A3036'),
  MAT_BASE: hex('#252A2F'),
  MAT_RULE: hex('#1E2328'),
  MAT_BEVEL: hex('#181C20'),
  MAT_DEEP: hex('#13161A'),
};

const BAYER4 = [
  [0, 8, 2, 10],
  [12, 4, 14, 6],
  [3, 11, 1, 9],
  [15, 7, 13, 5],
];

function bayerAt(x, y) {
  return (BAYER4[y & 3][x & 3] + 0.5) / 16;
}

// 1. bg-menu-dither.png (480x300, 1 frame)
function buildBgMenuDither() {
  const c = new PixelCanvas(480, 300);

  for (let y = 0; y < 300; y++) {
    for (let x = 0; x < 480; x++) {
      // Crisp 4px dark teal-slate outer frame (#1F2D36)
      if (x < 4 || x >= 476 || y < 4 || y >= 296) {
        c.set(x, y, SCENE.MENU_BORDER);
        continue;
      }
      // Crisp 1px inner recessed edge line
      if (x === 4 || x === 475 || y === 4 || y === 295) {
        c.set(x, y, SCENE.MENU_INNER);
        continue;
      }

      // Clean, quiet horizontal pixel scanlines (#525552 / #4A4E4C)
      const isEven = (y & 1) === 0;
      let col = isEven ? SCENE.MENU_LIGHT : SCENE.MENU_DARK;

      // Subtle 10px edge shadow hugging the frame perimeter (no oval banding)
      const edgeDist = Math.min(x - 5, 474 - x, y - 5, 294 - y);
      if (edgeDist < 10) {
        const edgeT = (10 - edgeDist) / 10;
        if (edgeT * 0.45 > bayerAt(x, y)) {
          col = isEven ? SCENE.MENU_DARK : SCENE.MENU_SHADE;
        }
      }
      c.set(x, y, col);
    }
  }

  for (const [cx, cy] of [[5, 5], [474, 5], [5, 294], [474, 294]]) {
    c.set(cx, cy, SCENE.MENU_BORDER);
  }

  return c;
}

// 2. bg-office-table.png (480x300, 1 frame)
function buildBgOfficeTable() {
  const c = new PixelCanvas(480, 300);

  // Horizontal mahogany planks spanning full 480x300 table
  const plankSeams = [0, 42, 86, 130, 174, 218, 260, 300];
  const plankTones = [
    SCENE.MAHOG_BASE,
    SCENE.MAHOG_MID,
    SCENE.MAHOG_BASE,
    SCENE.MAHOG_DARK,
    SCENE.MAHOG_BASE,
    SCENE.MAHOG_MID,
    SCENE.MAHOG_DARK,
  ];
  const buttJoints = [
    { plank: 0, x: 438 },
    { plank: 1, x: 34 },
    { plank: 3, x: 448 },
    { plank: 4, x: 26 },
    { plank: 6, x: 432 },
  ];

  // Fill mahogany wood grain & plank variations
  for (let p = 0; p < plankSeams.length - 1; p++) {
    const y0 = plankSeams[p];
    const y1 = plankSeams[p + 1];
    const baseCol = plankTones[p];
    for (let y = y0; y < y1; y++) {
      for (let x = 0; x < 480; x++) {
        // Organic horizontal pixel wood grain waves
        const wave = Math.sin(x * 0.024 + p * 1.9) * 2.0 + Math.sin(x * 0.075 - p * 0.7) * 0.6;
        const band = Math.sin((y - y0 + wave) * 0.56);
        const streak = hash2(x >> 3, y, 71 + p * 13);

        let col = baseCol;
        if (band < -0.64 || (band < -0.36 && streak < 0.30)) {
          col = SCENE.MAHOG_DARK;
        } else if (band > 0.74 && streak > 0.42) {
          col = SCENE.MAHOG_HI;
        }

        // Subtle warm lamp vignette: gently deepen outer corners
        const nx = (x - 240) / 240;
        const ny = (y - 146) / 154;
        const dist = Math.sqrt(nx * nx + ny * ny);
        if (dist > 0.96) {
          const edgeT = Math.min(1, (dist - 0.96) / 0.52);
          if (edgeT * 0.65 > bayerAt(x, y)) {
            col = col === SCENE.MAHOG_DARK ? SCENE.MAHOG_SEAM : SCENE.MAHOG_DEEP;
          }
        }

        c.set(x, y, col);
      }
    }

    // Horizontal dark plank seam line + subtle top edge highlight
    if (y0 > 0) {
      for (let x = 0; x < 480; x++) {
        c.set(x, y0 - 1, hash2(x >> 2, y0, 19) < 0.55 ? SCENE.MAHOG_DEEP : SCENE.MAHOG_DARK);
        c.set(x, y0, SCENE.MAHOG_SEAM);
        if (hash2(x >> 2, y0 + 1, 23) > 0.25) {
          c.set(x, y0 + 1, SCENE.MAHOG_HI);
        }
      }
    }
  }

  // Staggered vertical plank butt joints in visible margins
  for (const joint of buttJoints) {
    const y0 = plankSeams[joint.plank];
    const y1 = plankSeams[joint.plank + 1] - 1;
    c.vline(joint.x, y0 + 1, y1, SCENE.MAHOG_SEAM);
    c.vline(joint.x + 1, y0 + 1, y1, SCENE.MAHOG_HI);
  }

  // Tasteful pixel wood grain knots in left & right visible desk margins
  const knots = [
    [26, 64, 10, 3.6],
    [449, 108, 11, 3.8],
    [32, 196, 9, 3.3],
    [452, 240, 10, 3.5],
    [438, 22, 8, 2.8],
  ];
  for (const [kx, ky, rx, ry] of knots) {
    for (let y = Math.floor(ky - ry - 2); y <= Math.ceil(ky + ry + 2); y++) {
      for (let x = Math.floor(kx - rx - 2); x <= Math.ceil(kx + rx + 2); x++) {
        const dx = (x - kx) / rx;
        const dy = (y - ky) / ry;
        const d = Math.sqrt(dx * dx + dy * dy);
        if (d < 0.34) {
          c.set(x, y, SCENE.MAHOG_SEAM);
        } else if (d < 0.62) {
          c.set(x, y, SCENE.MAHOG_DEEP);
        } else if (d < 0.85) {
          c.set(x, y, SCENE.MAHOG_DARK);
        } else if (d < 1.05 && dy < 0) {
          c.set(x, y, SCENE.MAHOG_HI);
        }
      }
    }
  }

  // Subtle darker wooden bevel at top center where the 提出! tray rests
  const trayX0 = 166;
  const trayX1 = 313;
  const trayY1 = 22;
  for (let y = 0; y <= trayY1; y++) {
    for (let x = trayX0; x <= trayX1; x++) {
      if (y === trayY1) {
        c.set(x, y, SCENE.MAHOG_HI);
      } else if (y === trayY1 - 1 || x === trayX0 || x === trayX1) {
        c.set(x, y, SCENE.MAHOG_SEAM);
      } else if (x === trayX0 + 1 || x === trayX1 - 1 || y === trayY1 - 2) {
        c.set(x, y, SCENE.MAHOG_DEEP);
      } else {
        const streak = hash2(x >> 3, y, 307);
        c.set(x, y, streak < 0.25 ? SCENE.MAHOG_SEAM : streak < 0.72 ? SCENE.MAHOG_DEEP : SCENE.MAHOG_DARK);
      }
    }
  }

  // Large centered olive-green desk blotter mat (x: 62..414, y: 28..286)
  const bx0 = 62;
  const bx1 = 414;
  const by0 = 28;
  const by1 = 286;

  // Cast desk shadow beneath blotter mat (right & bottom 3px)
  for (let y = by0 + 3; y <= by1 + 3; y++) {
    for (let x = bx1 + 1; x <= bx1 + 3; x++) {
      c.set(x, y, x === bx1 + 1 ? SCENE.MAHOG_SHAD : SCENE.MAHOG_SEAM);
    }
  }
  for (let y = by1 + 1; y <= by1 + 3; y++) {
    for (let x = bx0 + 3; x <= bx1 + 3; x++) {
      c.set(x, y, y === by1 + 1 ? SCENE.MAHOG_SHAD : SCENE.MAHOG_SEAM);
    }
  }

  // 2px crisp dark ink outline (#262121) around blotter perimeter
  c.fillRect(bx0, by0, bx1 - bx0 + 1, by1 - by0 + 1, SCENE.BLOT_OUTLINE);

  // Blotter interior (x: 64..412, y: 30..284) — crisp clean olive felt with subtle wear
  for (let y = by0 + 2; y <= by1 - 2; y++) {
    for (let x = bx0 + 2; x <= bx1 - 2; x++) {
      if (y === by0 + 2 || x === bx0 + 2) {
        c.set(x, y, SCENE.BLOT_HI);
        continue;
      }
      if (y === by1 - 2 || x === bx1 - 2) {
        c.set(x, y, SCENE.BLOT_DEEP);
        continue;
      }

      const nx = (x - 238) / 176;
      const ny = (y - 150) / 128;
      const r2 = nx * nx + ny * ny;
      const h = hash2(x, y, 503);
      const patch = hash2(x >> 3, y >> 3, 509);

      let col = SCENE.BLOT_BASE;
      if (r2 < 0.34) {
        // Soft warm desk-lamp glow toward center
        if (bayerAt(x, y) < (0.34 - r2) * 0.95) {
          col = SCENE.BLOT_WARM;
        } else if (h > 0.965) {
          col = SCENE.BLOT_HI;
        } else if (h < 0.04) {
          col = SCENE.BLOT_WEAR;
        }
      } else if (r2 > 0.86) {
        // Gently shaded corners
        if ((r2 - 0.86) * 0.65 > bayerAt(x, y)) {
          col = SCENE.BLOT_WEAR;
        } else if (h < 0.06) {
          col = SCENE.BLOT_WEAR;
        }
      } else {
        // Subtle stippled felt wear (calm, clean surface)
        if (h < 0.045 || (patch < 0.14 && h < 0.12)) {
          col = SCENE.BLOT_WEAR;
        } else if (h > 0.955 || (patch > 0.88 && h > 0.88)) {
          col = SCENE.BLOT_HI;
        }
      }
      c.set(x, y, col);
    }
  }

  // Subtle recessed inner tooled rule (7px inside blotter outline)
  const rx0 = bx0 + 7;
  const rx1 = bx1 - 7;
  const ry0 = by0 + 7;
  const ry1 = by1 - 7;
  for (let x = rx0; x <= rx1; x++) {
    if (hash2(x, ry0, 611) > 0.08) c.set(x, ry0, SCENE.BLOT_WEAR);
    if (hash2(x, ry1, 613) > 0.08) c.set(x, ry1, SCENE.BLOT_WEAR);
  }
  for (let y = ry0; y <= ry1; y++) {
    if (hash2(rx0, y, 617) > 0.08) c.set(rx0, y, SCENE.BLOT_WEAR);
    if (hash2(rx1, y, 619) > 0.08) c.set(rx1, y, SCENE.BLOT_WEAR);
  }
  for (const [cx, cy] of [[rx0, ry0], [rx1 - 2, ry0], [rx0, ry1 - 2], [rx1 - 2, ry1 - 2]]) {
    c.strokeRect(cx, cy, 3, 3, SCENE.BLOT_DEEP);
  }

  // Faint dried ink corner marks & teacup/inkstone ring
  for (let a = 0; a < 48; a++) {
    const ang = (a / 48) * Math.PI * 2;
    const px = Math.round(86 + Math.cos(ang) * 8);
    const py = Math.round(50 + Math.sin(ang) * 8);
    if (hash2(px, py, 701) > 0.34) c.set(px, py, SCENE.BLOT_WEAR);
  }

  const inkBlots = [
    [79, 266, 3.0, 2.2],
    [88, 270, 1.8, 1.5],
    [76, 258, 1.4, 1.4],
    [392, 46, 2.2, 1.8],
    [398, 52, 1.4, 1.2],
    [384, 268, 1.8, 1.4],
  ];
  for (const [ix, iy, rx, ry] of inkBlots) {
    for (let y = Math.floor(iy - ry); y <= Math.ceil(iy + ry); y++) {
      for (let x = Math.floor(ix - rx); x <= Math.ceil(ix + rx); x++) {
        const dx = (x - ix) / rx;
        const dy = (y - iy) / ry;
        if (dx * dx + dy * dy <= 1.0 && hash2(x, y, 733) > 0.22) {
          c.set(x, y, dx * dx + dy * dy < 0.45 ? SCENE.BLOT_INK_D : SCENE.BLOT_INK);
        }
      }
    }
  }
  for (let i = 0; i < 14; i++) {
    if (hash2(i, 1, 743) > 0.25) c.set(94 + i, 264 - Math.floor(i * 0.25), SCENE.BLOT_INK);
    if (hash2(i, 2, 743) > 0.35) c.set(98 + i, 268 - Math.floor(i * 0.2), SCENE.BLOT_WEAR);
  }

  // Subtle stamp ghost impressions on blotter margins (bled-through hanko echoes)
  function drawStampGhost(ox, oy, w, h, col, seed) {
    for (let x = ox; x < ox + w; x++) {
      if (hash2(x, oy, seed) > 0.32) c.set(x, oy, col);
      if (hash2(x, oy + 1, seed) > 0.55) c.set(x, oy + 1, col);
      if (hash2(x, oy + h - 1, seed) > 0.32) c.set(x, oy + h - 1, col);
    }
    for (let y = oy; y < oy + h; y++) {
      if (hash2(ox, y, seed) > 0.32) c.set(ox, y, col);
      if (hash2(ox + w - 1, y, seed) > 0.32) c.set(ox + w - 1, y, col);
    }
    for (let y = oy + 4; y < oy + h - 4; y++) {
      for (let x = ox + 4; x < ox + w - 4; x++) {
        const cell = ((x - ox) % 6 === 2 || (y - oy) % 5 === 2);
        if (cell && hash2(x, y, seed + 17) > 0.58) c.set(x, y, col);
      }
    }
  }
  drawStampGhost(362, 68, 32, 22, SCENE.BLOT_GHOST_V, 809);
  drawStampGhost(76, 198, 28, 20, SCENE.BLOT_GHOST_I, 821);
  drawStampGhost(368, 236, 26, 18, SCENE.BLOT_DEEP, 827);

  return c;
}

// 3. bg-hearing-office.png (320x300 = 2 frames of 160x300 side-by-side)
function renderHearingOfficeFrame(frameIdx) {
  const c = new PixelCanvas(160, 300);

  // 1. Cream-taupe plaster wall (#A99A90) & upper ceiling molding
  for (let y = 0; y < 224; y++) {
    for (let x = 0; x < 160; x++) {
      const h = hash2(x, y, 907);
      let col = SCENE.WALL_BASE;
      if (h < 0.05) col = SCENE.WALL_TEXT;
      else if (h > 0.96) col = SCENE.WALL_HI;
      if ((x < 6 || x > 153) && bayerAt(x, y) < 0.35) col = SCENE.WALL_TEXT;
      c.set(x, y, col);
    }
  }

  // Ceiling dark oak crown beam (y: 0..10) & cornice shadow
  c.fillRect(0, 0, 160, 10, SCENE.SHELF_DEEP);
  c.hline(0, 159, 0, SCENE.OAK_EDGE);
  c.fillRect(0, 2, 160, 3, SCENE.SHELF_D);
  c.hline(0, 159, 6, SCENE.SHELF_L);
  c.hline(0, 159, 9, SCENE.OAK_EDGE);
  c.fillRect(0, 10, 160, 3, SCENE.WALL_MOLD);
  c.hline(0, 159, 13, SCENE.WALL_TEXT);

  // Recessed vertical plaster molding strips (#8F8078)
  const moldingXs = [6, 28, 131, 152];
  for (const mx of moldingXs) {
    c.vline(mx, 13, 166, SCENE.WALL_SHAD);
    c.vline(mx + 1, 13, 166, SCENE.WALL_MOLD);
    c.vline(mx + 2, 13, 166, SCENE.WALL_HI);
  }
  // Upper picture rail (y: 25..27)
  c.hline(0, 159, 25, SCENE.WALL_MOLD);
  c.hline(0, 159, 26, SCENE.WALL_SHAD);
  c.hline(0, 159, 27, SCENE.WALL_HI);

  // Dado rail & lower oak wainscoting behind counter (y: 165..224) — clean crisp wood paneling
  c.fillRect(0, 165, 160, 5, SCENE.SHELF_D);
  c.hline(0, 159, 165, SCENE.OAK_EDGE);
  c.hline(0, 159, 166, SCENE.SHELF_HI);
  c.hline(0, 159, 169, SCENE.OAK_EDGE);
  c.fillRect(0, 170, 160, 54, SCENE.SHELF_D);
  // Subtle crisp vertical wood grain streaks on wainscoting stiles
  for (let x = 32; x <= 128; x += 6) {
    const off = (x * 7) % 12;
    c.vline(x, 172 + off, 221, SCENE.SHELF_DEEP);
    if (x + 2 <= 128) c.vline(x + 2, 171, 218 - off, SCENE.SHELF_L);
  }
  c.hline(30, 130, 170, SCENE.SHELF_DEEP);
  c.hline(30, 130, 171, SCENE.SHELF_DEEP);
  // Crisp recessed wainscoting panels behind witness
  for (const [px0, px1] of [[38, 76], [84, 122]]) {
    c.fillRect(px0, 176, px1 - px0, 42, SCENE.SHELF_DEEP);
    // Clean subtle vertical grain lines inside panel
    for (let gx = px0 + 6; gx < px1 - 4; gx += 8) {
      c.vline(gx, 179, 214, SCENE.SHELF_BACK);
      c.vline(gx + 3, 181, 212, SCENE.SHELF_D);
    }
    c.strokeRect(px0, 176, px1 - px0, 42, SCENE.OAK_EDGE);
    c.hline(px0 + 1, px1 - 2, 177, SCENE.SHELF_BACK);
    c.vline(px0 + 1, 177, 216, SCENE.SHELF_BACK);
    c.hline(px0 + 1, px1 - 2, 216, SCENE.SHELF_L);
    c.vline(px1 - 2, 177, 216, SCENE.SHELF_L);
  }

  // 2. Tall central wooden-framed office window (x: 34..126, y: 34..156)
  const wx0 = 34;
  const wx1 = 126;
  const wy0 = 34;
  const wy1 = 156;
  const gx0 = 39;
  const gx1 = 121;
  const gy0 = 39;
  const gy1 = 150;

  // Soft wall shadow cast by window frame
  c.fillRect(wx0 + 2, wy1 + 2, wx1 - wx0 + 1, 4, SCENE.WALL_MOLD);
  c.fillRect(wx1 + 1, wy0 + 2, 2, wy1 - wy0, SCENE.WALL_MOLD);

  // Pale dusk/rain sky inside window glass (x: 39..121, y: 39..150)
  for (let y = gy0; y <= gy1; y++) {
    for (let x = gx0; x <= gx1; x++) {
      let col = SCENE.SKY_TOP;
      if (y > 122) {
        col = SCENE.SKY_LOW;
      } else if (y > 112) {
        col = ((y - 112) / 10 > bayerAt(x, y)) ? SCENE.SKY_LOW : SCENE.SKY_MID;
      } else if (y > 96) {
        col = SCENE.SKY_MID;
      } else if (y > 86) {
        col = ((y - 86) / 10 > bayerAt(x, y)) ? SCENE.SKY_MID : SCENE.SKY_TOP;
      }
      c.set(x, y, col);
    }
  }

  // Distant misty Meiji roof & pine silhouettes along bottom of glass
  c.fillPolygon([
    [gx0, 140], [56, 130], [75, 139], [75, gy1 + 1], [gx0, gy1 + 1],
  ], SCENE.SKY_MIST);
  c.fillPolygon([
    [70, 143], [96, 128], [gx1 + 1, 137], [gx1 + 1, gy1 + 1], [70, gy1 + 1],
  ], SCENE.SKY_ROOF);
  c.line(gx0, 140, 56, 130, SCENE.SKY_LOW);
  c.line(70, 143, 96, 128, SCENE.SKY_MIST);
  // Tiny distant lantern window (gentle warm flicker between frames)
  c.fillRect(92, 139, 4, 5, frameIdx === 0 ? P.OCHRE_M : P.OCHRE_L);
  c.fillRect(93, 140, 2, 3, P.OCHRE_H);

  // Subtle diagonal glass glare streaks
  for (let d = 0; d < 14; d++) {
    c.set(46 + d, 114 - d, [235, 242, 236, 38]);
    c.set(92 + d, 136 - d, [235, 242, 236, 30]);
  }

  // Shifting rain specks & short streaks in lower glass (y: 96..149)
  const rainSpecks = [
    [44, 100], [58, 108], [72, 102], [88, 106], [104, 99], [116, 110],
    [48, 118], [64, 125], [84, 120], [98, 116], [112, 127],
    [43, 136], [60, 140], [74, 133], [90, 138], [108, 142], [118, 134],
  ];
  for (let i = 0; i < rainSpecks.length; i++) {
    const [bx, by] = rainSpecks[i];
    const rx = gx0 + ((bx - gx0 - frameIdx * 3 + 82) % 82);
    const ry = 97 + ((by - 97 + frameIdx * 7) % 51);
    c.set(rx, ry, SCENE.RAIN_HI);
    if (ry + 1 <= gy1) c.set(rx, ry + 1, SCENE.RAIN_MID);
    if (i % 2 === 0 && ry + 2 <= gy1 && rx - 1 >= gx0) {
      c.set(rx - 1, ry + 2, SCENE.RAIN_MID);
    }
  }

  // Slender wooden window muntins behind the blind
  c.fillRect(79, gy0, 3, gy1 - gy0 + 1, SCENE.SHELF_D);
  c.vline(79, gy0, gy1, SCENE.SHELF_L);
  c.vline(81, gy0, gy1, SCENE.OAK_EDGE);
  c.fillRect(gx0, 121, gx1 - gx0 + 1, 3, SCENE.SHELF_D);
  c.hline(gx0, gx1, 121, SCENE.SHELF_L);
  c.hline(gx0, gx1, 123, SCENE.OAK_EDGE);

  // Rolled olive bamboo blind (sudare) across top half of window (y: 39..94)
  for (let y = gy0; y <= 88; y++) {
    const slat = (y - gy0) % 3;
    const base = slat === 0 ? SCENE.BLIND_MID : slat === 1 ? SCENE.BLIND_DARK : SCENE.BLIND_DEEP;
    for (let x = gx0; x <= gx1; x++) {
      let col = base;
      if (slat === 0 && hash2(x >> 2, y, 941) > 0.72) col = SCENE.BLIND_HI;
      if (x === 54 || x === 55 || x === 105 || x === 106) {
        col = (y & 1) === 0 ? SCENE.OAK_EDGE : SCENE.BLIND_DEEP;
      }
      c.set(x, y, col);
    }
  }
  // Rolled bottom bamboo bundle (y: 89..95)
  c.fillRect(gx0, 89, gx1 - gx0 + 1, 6, SCENE.BLIND_MID);
  c.hline(gx0, gx1, 89, SCENE.BLIND_HI);
  c.hline(gx0, gx1, 90, SCENE.BLIND_MID);
  c.hline(gx0, gx1, 92, SCENE.BLIND_DARK);
  c.hline(gx0, gx1, 93, SCENE.BLIND_DEEP);
  c.hline(gx0, gx1, 94, SCENE.OAK_EDGE);
  c.hline(gx0, gx1, 95, [59, 43, 30, 85]);
  c.hline(gx0, gx1, 96, [59, 43, 30, 40]);
  // Hanging pull cord + wooden tassel on right (subtle 1px breeze drift on frame 1)
  const cordX = 113 + (frameIdx === 1 ? 1 : 0);
  c.vline(cordX, 95, 108, SCENE.OAK_EDGE);
  c.fillRect(cordX - 1, 108, 3, 4, SCENE.BLIND_HI);
  c.strokeRect(cordX - 1, 108, 3, 4, SCENE.OAK_EDGE);

  // Outer wooden window casing (x: 34..126, y: 34..156)
  c.fillRect(wx0, wy0, wx1 - wx0 + 1, 5, SCENE.SHELF_D);
  c.hline(wx0 + 1, wx1 - 1, wy0 + 1, SCENE.SHELF_L);
  c.hline(wx0 + 5, wx1 - 5, wy0 + 4, SCENE.OAK_EDGE);
  c.fillRect(wx0, wy0, 5, wy1 - wy0 + 1, SCENE.SHELF_D);
  c.vline(wx0 + 1, wy0 + 1, wy1 - 1, SCENE.SHELF_L);
  c.vline(wx0 + 4, wy0 + 4, wy1 - 4, SCENE.OAK_EDGE);
  c.fillRect(wx1 - 4, wy0, 5, wy1 - wy0 + 1, SCENE.SHELF_D);
  c.vline(wx1 - 4, wy0 + 4, wy1 - 4, SCENE.SHELF_L);
  c.vline(wx1 - 1, wy0 + 1, wy1 - 1, SCENE.SHELF_DEEP);
  c.strokeRect(wx0, wy0, wx1 - wx0 + 1, wy1 - wy0 + 1, SCENE.OAK_EDGE);

  // Protruding oak window sill (x: 31..129, y: 151..157)
  c.fillRect(31, 151, 99, 6, SCENE.SHELF_L);
  c.hline(32, 128, 151, SCENE.OAK_HI);
  c.fillRect(31, 154, 99, 3, SCENE.SHELF_D);
  c.strokeRect(31, 151, 99, 6, SCENE.OAK_EDGE);

  // 3. Left & Right wooden shelving & filing drawers
  function drawShelfUnit(x0, w) {
    const x1 = x0 + w - 1;
    c.fillRect(x0, 76, w, 148, SCENE.SHELF_D);
    c.vline(x0 + 1, 77, 222, SCENE.SHELF_L);
    c.vline(x1 - 1, 77, 222, SCENE.SHELF_DEEP);
    c.fillRect(x0 - 1, 74, w + 2, 4, SCENE.SHELF_L);
    c.hline(x0, x1, 74, SCENE.OAK_HI);
    c.strokeRect(x0 - 1, 74, w + 2, 4, SCENE.OAK_EDGE);
    c.fillRect(x0 + 3, 81, w - 6, 31, SCENE.SHELF_BACK);
    c.fillRect(x0 + 3, 116, w - 6, 31, SCENE.SHELF_BACK);
    for (const sy of [112, 147]) {
      c.fillRect(x0 + 2, sy, w - 4, 4, SCENE.SHELF_L);
      c.hline(x0 + 2, x1 - 2, sy, SCENE.SHELF_HI);
      c.hline(x0 + 2, x1 - 2, sy + 3, SCENE.OAK_EDGE);
    }
    for (let d = 0; d < 3; d++) {
      const dy = 153 + d * 23;
      c.fillRect(x0 + 3, dy, w - 6, 20, SCENE.SHELF_L);
      c.hline(x0 + 3, x1 - 3, dy, SCENE.SHELF_HI);
      c.hline(x0 + 3, x1 - 3, dy + 19, SCENE.SHELF_DEEP);
      c.strokeRect(x0 + 3, dy, w - 6, 20, SCENE.OAK_EDGE);
      const midX = x0 + Math.floor(w / 2);
      c.fillRect(midX - 4, dy + 3, 9, 4, P.WASHI_L);
      c.hline(midX - 3, midX + 3, dy + 5, P.SLATE_M);
      c.fillRect(midX - 3, dy + 11, 7, 3, P.OCHRE_D);
      c.hline(midX - 2, midX + 2, dy + 11, P.OCHRE_L);
      c.set(midX - 2, dy + 11, P.OCHRE_H);
    }
    c.strokeRect(x0, 78, w, 146, SCENE.OAK_EDGE);
  }

  // Left cabinet (x: 1..30)
  drawShelfUnit(1, 30);
  const leftTopBooks = [
    { x: 5, w: 5, h: 25, col: P.IND_B, hi: P.IND_L },
    { x: 10, w: 4, h: 22, col: P.VERM_M, hi: P.VERM_L },
    { x: 14, w: 5, h: 26, col: P.SLATE_M, hi: P.SLATE_L },
    { x: 19, w: 4, h: 20, col: P.OCHRE_D, hi: P.OCHRE_M },
    { x: 23, w: 4, h: 24, col: P.IND_D, hi: P.IND_M },
  ];
  for (const b of leftTopBooks) {
    const by = 112 - b.h;
    c.fillRect(b.x, by, b.w, b.h, b.col);
    c.vline(b.x, by, 111, b.hi);
    c.hline(b.x, b.x + b.w - 1, by + 4, P.WASHI_M);
    c.vline(b.x + b.w - 1, by, 111, SCENE.OAK_EDGE);
  }
  for (let i = 0; i < 4; i++) {
    const sy = 143 - i * 4;
    c.fillRect(5, sy, 21, 3, i % 2 === 0 ? P.WASHI_L : P.WASHI_M);
    c.hline(5, 25, sy + 3, P.WASHI_S);
  }
  c.fillRect(14, 130, 3, 17, P.VERM_M);
  c.vline(14, 130, 146, P.VERM_L);

  // Right cabinet (x: 129..158)
  drawShelfUnit(129, 30);
  const rightTopBooks = [
    { x: 133, w: 5, h: 25, col: P.VERM_M, hi: P.VERM_L },
    { x: 138, w: 5, h: 26, col: P.VERM_D, hi: P.VERM_M },
    { x: 143, w: 4, h: 23, col: P.IND_D, hi: P.IND_M },
    { x: 147, w: 5, h: 25, col: P.IND_B, hi: P.IND_L },
    { x: 152, w: 3, h: 21, col: P.JADE_D, hi: P.JADE_M },
  ];
  for (const b of rightTopBooks) {
    const by = 112 - b.h;
    c.fillRect(b.x, by, b.w, b.h, b.col);
    c.vline(b.x, by, 111, b.hi);
    c.fillRect(b.x + 1, by + 3, 2, 7, P.WASHI_H);
    c.vline(b.x + b.w - 1, by, 111, SCENE.OAK_EDGE);
  }
  // Ceramic inkwell + brush + red/indigo books
  c.fillRect(135, 138, 7, 9, P.IND_B);
  c.fillRect(136, 139, 3, 7, P.IND_L);
  c.fillRect(137, 135, 3, 3, P.IND_D);
  c.set(136, 139, P.WASHI_H);
  c.strokeRect(135, 138, 7, 9, SCENE.OAK_EDGE);
  c.line(139, 135, 143, 127, P.OCHRE_M);
  c.set(138, 135, P.SUMI);
  c.fillRect(145, 141, 10, 6, P.IND_D);
  c.hline(145, 154, 141, P.IND_L);
  c.fillRect(146, 136, 9, 5, P.VERM_M);
  c.hline(146, 154, 136, P.VERM_L);
  c.hline(146, 154, 140, SCENE.OAK_EDGE);

  // 4. Gentle floating dust motes in window daylight shaft
  const motes = [
    [52, 168], [68, 184], [94, 174], [108, 196], [76, 206], [58, 212],
  ];
  for (let i = 0; i < motes.length; i++) {
    const [mx, my] = motes[i];
    const dx = frameIdx === 1 ? ((i & 1) ? 1 : -1) : 0;
    const dy = frameIdx === 1 ? 1 : 0;
    c.set(mx + dx, my + dy, [238, 232, 218, 135]);
  }

  // 5. Warm oak wooden office counter foreground (y: 224..300) — crisp horizontal wood planks
  c.hline(0, 159, 224, SCENE.OAK_EDGE);
  c.fillRect(0, 225, 160, 9, SCENE.OAK_L);
  c.hline(0, 159, 225, SCENE.OAK_HI);
  // Crisp horizontal oak wood-grain streaks across counter surface
  c.hline(8, 56, 227, SCENE.OAK_M);
  c.hline(72, 142, 228, SCENE.OAK_M);
  c.hline(18, 94, 230, SCENE.OAK_HI);
  c.hline(108, 152, 231, SCENE.OAK_M);
  c.hline(4, 68, 232, SCENE.OAK_M);
  // Front beveled edge of counter (y: 234..238)
  c.hline(0, 159, 234, SCENE.OAK_HI);
  c.fillRect(0, 235, 160, 3, SCENE.OAK_D);
  c.hline(0, 159, 236, SCENE.OAK_M);
  c.hline(0, 159, 238, SCENE.OAK_EDGE);

  // Lower counter front apron (y: 239..299) — clean oak frame + recessed vertical-grain panels
  c.fillRect(0, 239, 160, 61, SCENE.OAK_D);
  c.fillRect(0, 239, 160, 3, SCENE.OAK_SHAD);
  // Subtle horizontal oak rails above & below recessed panels
  c.hline(0, 156, 243, SCENE.OAK_M);
  c.hline(14, 70, 245, SCENE.OAK_PANEL);
  c.hline(88, 144, 245, SCENE.OAK_PANEL);
  c.hline(6, 152, 294, SCENE.OAK_M);
  c.hline(20, 136, 297, SCENE.OAK_PANEL);

  // Two crisp recessed oak counter front panels with clean vertical grain
  for (const [px0, px1] of [[10, 74], [84, 148]]) {
    c.fillRect(px0, 248, px1 - px0 + 1, 43, SCENE.OAK_PANEL);
    for (let gx = px0 + 7; gx < px1 - 4; gx += 9) {
      const yStart = 250 + ((gx * 5) % 6);
      const yEnd = 287 - ((gx * 3) % 5);
      c.vline(gx, yStart, yEnd, SCENE.OAK_GRAIN);
      if (gx + 3 < px1 - 3) c.vline(gx + 3, yStart + 2, yEnd - 2, SCENE.OAK_D);
    }
    c.strokeRect(px0, 248, px1 - px0 + 1, 43, SCENE.OAK_EDGE);
    c.hline(px0 + 1, px1 - 1, 249, SCENE.OAK_SHAD);
    c.vline(px0 + 1, 249, 289, SCENE.OAK_SHAD);
    c.hline(px0 + 1, px1 - 1, 289, SCENE.OAK_L);
    c.vline(px1 - 1, 249, 289, SCENE.OAK_L);
  }

  // Right-side vertical oak divider post meeting bg-hearing-mat.png seamlessly
  c.vline(157, 0, 299, SCENE.OAK_M);
  c.vline(158, 0, 299, SCENE.OAK_SHAD);
  c.vline(159, 0, 299, SCENE.OAK_EDGE);

  return c;
}

function buildBgHearingOffice() {
  const strip = new PixelCanvas(320, 300);
  strip.blit(renderHearingOfficeFrame(0), 0, 0);
  strip.blit(renderHearingOfficeFrame(1), 160, 0);
  return strip;
}

// 4. bg-hearing-mat.png (320x300, 1 frame)
function buildBgHearingMat() {
  const c = new PixelCanvas(320, 300);

  const mx0 = 16;
  const mx1 = 307;
  const my0 = 16;
  const my1 = 287;

  // Warm oak desk frame (#AB885D / #8E6D45) with grain aligned to each frame rail!
  // Horizontal grain on top & bottom rails; vertical grain on left & right rails (mitered corners).
  for (let y = 0; y < 300; y++) {
    for (let x = 0; x < 320; x++) {
      if (x >= mx0 && x <= mx1 && y >= my0 && y <= my1) continue;

      const isTop = y < my0 && x >= y && (319 - x) >= y;
      const isBottom = y > my1 && x >= (299 - y) && (319 - x) >= (299 - y);

      let col = SCENE.OAK_L;
      if (isTop || isBottom) {
        // Clean horizontal oak grain along top & bottom desk edges
        const wave = Math.sin(x * 0.032 + (isTop ? 0.5 : 2.1)) * 1.1;
        const band = Math.sin((y + wave) * 0.65);
        const streak = hash2(x >> 3, y, 1021);
        if (band < -0.52 || (band < -0.2 && streak < 0.28)) col = SCENE.OAK_D;
        else if (band < 0.05) col = SCENE.OAK_M;
        else if (band > 0.72 && streak > 0.45) col = SCENE.OAK_HI;
      } else {
        // Clean vertical oak grain along left & right desk borders (no zebra banding!)
        const wave = Math.sin(y * 0.030 + (x < mx0 ? 0.8 : 2.4)) * 1.1;
        const band = Math.sin((x + wave) * 0.68);
        const streak = hash2(x, y >> 3, 1031);
        if (band < -0.52 || (band < -0.2 && streak < 0.28)) col = SCENE.OAK_D;
        else if (band < 0.05) col = SCENE.OAK_M;
        else if (band > 0.72 && streak > 0.45) col = SCENE.OAK_HI;
      }
      c.set(x, y, col);
    }
  }

  // Crisp 45-degree mitered corner seam lines on the oak desk surround
  c.line(2, 2, mx0 - 1, my0 - 1, SCENE.OAK_GRAIN);
  c.line(317, 2, mx1 + 1, my0 - 1, SCENE.OAK_GRAIN);
  c.line(2, 297, mx0 - 1, my1 + 1, SCENE.OAK_GRAIN);
  c.line(317, 297, mx1 + 1, my1 + 1, SCENE.OAK_GRAIN);

  // Subtle joint alignment notch on left oak border at counter height (y=224, 238)
  c.hline(3, mx0 - 2, 224, SCENE.OAK_GRAIN);
  c.hline(3, mx0 - 2, 225, SCENE.OAK_HI);
  c.hline(3, mx0 - 2, 238, SCENE.OAK_GRAIN);

  // Left vertical oak partition seam joining bg-hearing-office.png cleanly
  c.vline(0, 0, 299, SCENE.OAK_EDGE);
  c.vline(1, 0, 299, SCENE.OAK_SHAD);
  c.vline(2, 0, 299, SCENE.OAK_HI);
  c.hline(0, 319, 0, SCENE.OAK_EDGE);
  c.hline(2, 318, 1, SCENE.OAK_HI);
  c.vline(319, 0, 299, SCENE.OAK_EDGE);
  c.hline(0, 319, 299, SCENE.OAK_EDGE);

  // Recessed wood bezel around slate mat
  c.hline(mx0 - 1, mx1 + 1, my0 - 1, SCENE.OAK_SHAD);
  c.vline(mx0 - 1, my0 - 1, my1 + 1, SCENE.OAK_SHAD);
  c.hline(mx0 - 1, mx1 + 1, my1 + 1, SCENE.OAK_HI);
  c.vline(mx1 + 1, my0 - 1, my1 + 1, SCENE.OAK_HI);

  // Crisp 2px dark inner bevel (#181C20)
  c.fillRect(mx0, my0, mx1 - mx0 + 1, my1 - my0 + 1, SCENE.MAT_BEVEL);
  c.hline(mx0 + 2, mx1 - 2, my0 + 2, SCENE.MAT_DEEP);
  c.vline(mx0 + 2, my0 + 2, my1 - 2, SCENE.MAT_DEEP);
  c.hline(mx0 + 2, mx1 - 2, my1 - 2, SCENE.MAT_HI);
  c.vline(mx1 - 2, my0 + 2, my1 - 2, SCENE.MAT_HI);

  // Dark slate mat surface (#252A2F with refined, subtle pixel texture #2A3036)
  for (let y = my0 + 3; y <= my1 - 3; y++) {
    for (let x = mx0 + 3; x <= mx1 - 3; x++) {
      const nx = (x - 160) / 145;
      const ny = (y - 148) / 132;
      const r2 = nx * nx + ny * ny;
      const h = hash2(x, y, 1061);
      const weave = ((x ^ y) & 1) === 0;

      let col = SCENE.MAT_BASE;
      if (r2 < 0.36) {
        if ((weave && h > 0.72) || h > 0.90) col = SCENE.MAT_TEXT;
        else if (h < 0.03) col = SCENE.MAT_RULE;
      } else if (r2 > 0.90) {
        if ((r2 - 0.90) * 0.55 > bayerAt(x, y)) col = SCENE.MAT_RULE;
        else if (h > 0.94) col = SCENE.MAT_TEXT;
      } else {
        if (h > 0.88 || (weave && h > 0.80)) col = SCENE.MAT_TEXT;
        else if (h < 0.04) col = SCENE.MAT_RULE;
      }
      c.set(x, y, col);
    }
  }

  // Subtle inlaid inner desk-mat hairline 8px inside bevel
  const ix0 = mx0 + 8;
  const ix1 = mx1 - 8;
  const iy0 = my0 + 8;
  const iy1 = my1 - 8;
  c.strokeRect(ix0, iy0, ix1 - ix0 + 1, iy1 - iy0 + 1, SCENE.MAT_RULE);
  for (const [cx, cy] of [[ix0, iy0], [ix1 - 1, iy0], [ix0, iy1 - 1], [ix1 - 1, iy1 - 1]]) {
    c.fillRect(cx, cy, 2, 2, SCENE.MAT_HI);
  }

  // Tiny discreet brush/ink specks near far-right tool margin
  for (const [sx, sy] of [[282, 242], [288, 250], [276, 258], [290, 232]]) {
    c.fillRect(sx, sy, 2, 2, SCENE.MAT_DEEP);
    c.set(sx + 1, sy, SCENE.MAT_BEVEL);
  }
  c.line(270, 266, 282, 263, SCENE.MAT_TEXT);
  c.line(274, 270, 285, 268, SCENE.MAT_RULE);

  return c;
}

// ---------------------------------------------------------------------------
// 8. Asset Build Table & Manifest Generation
// ---------------------------------------------------------------------------

function main() {
  mkdirSync(OUT_DIR, { recursive: true });

  const assets = [
    // 6 Animated Character Bust Sprite Strips (384x64, 6 frames of 64x64)
    {
      id: 'char-nakamura',
      width: 384, height: 64, frameWidth: 64, frameHeight: 64, frames: 6,
      build: () => buildCharacterStrip(renderNakamuraFrame),
    },
    {
      id: 'char-clerk',
      width: 384, height: 64, frameWidth: 64, frameHeight: 64, frames: 6,
      build: () => buildCharacterStrip(renderClerkFrame),
    },
    {
      id: 'char-kiyo',
      width: 384, height: 64, frameWidth: 64, frameHeight: 64, frames: 6,
      build: () => buildCharacterStrip(renderKiyoFrame),
    },
    {
      id: 'char-genji',
      width: 384, height: 64, frameWidth: 64, frameHeight: 64, frames: 6,
      build: () => buildCharacterStrip(renderGenjiFrame),
    },
    {
      id: 'char-oharu',
      width: 384, height: 64, frameWidth: 64, frameHeight: 64, frames: 6,
      build: () => buildCharacterStrip(renderOharuFrame),
    },
    {
      id: 'char-bookseller',
      width: 384, height: 64, frameWidth: 64, frameHeight: 64, frames: 6,
      build: () => buildCharacterStrip(renderBooksellerFrame),
    },

    // 4 Carved Wooden Hanko Stamps (48x48)
    {
      id: 'stamp-superstition',
      width: 48, height: 48, frameWidth: 48, frameHeight: 48, frames: 1,
      build: () => buildHankoStamp({
        dark: P.VERM_D, base: P.VERM_B, light: P.VERM_L, hi: P.VERM_H,
      }),
    },
    {
      id: 'stamp-religion',
      width: 48, height: 48, frameWidth: 48, frameHeight: 48, frames: 1,
      build: () => buildHankoStamp({
        dark: P.IND_XD, base: P.IND_B, light: P.IND_M, hi: P.IND_L,
      }),
    },
    {
      id: 'stamp-state',
      width: 48, height: 48, frameWidth: 48, frameHeight: 48, frames: 1,
      build: () => buildHankoStamp({
        dark: P.OCHRE_XD, base: P.OCHRE_B, light: P.OCHRE_L, hi: P.OCHRE_H,
      }),
    },
    {
      id: 'stamp-folklore',
      width: 48, height: 48, frameWidth: 48, frameHeight: 48, frames: 1,
      build: () => buildHankoStamp({
        dark: P.JADE_XD, base: P.JADE_B, light: P.JADE_L, hi: P.JADE_H,
      }),
    },

    // 4 Pixelated Kanji Ink-Seal Imprints (64x44)
    {
      id: 'ink-superstition',
      width: 64, height: 44, frameWidth: 64, frameHeight: 44, frames: 1,
      build: () => buildInkSeal('mei', 'shin', {
        dark: P.VERM_M, main: P.VERM_B, light: P.VERM_L,
      }, 101),
    },
    {
      id: 'ink-religion',
      width: 64, height: 44, frameWidth: 64, frameHeight: 44, frames: 1,
      build: () => buildInkSeal('shu', 'kyo', {
        dark: P.IND_D, main: P.IND_B, light: P.IND_M,
      }, 202),
    },
    {
      id: 'ink-state',
      width: 64, height: 44, frameWidth: 64, frameHeight: 44, frames: 1,
      build: () => buildInkSeal('koku', 'sai', {
        dark: P.OCHRE_XD, main: P.OCHRE_D, light: P.OCHRE_B,
      }, 303),
    },
    {
      id: 'ink-folklore',
      width: 64, height: 44, frameWidth: 64, frameHeight: 44, frames: 1,
      build: () => buildInkSeal('min', 'zoku', {
        dark: P.JADE_D, main: P.JADE_B, light: P.JADE_M,
      }, 404),
    },

    // 6 Desk Props & Animated Window
    {
      id: 'prop-tray',
      width: 128, height: 36, frameWidth: 128, frameHeight: 36, frames: 1,
      build: buildPropTray,
    },
    {
      id: 'prop-timecard',
      width: 56, height: 72, frameWidth: 56, frameHeight: 72, frames: 1,
      build: buildPropTimecard,
    },
    {
      id: 'prop-stack',
      width: 64, height: 84, frameWidth: 64, frameHeight: 84, frames: 1,
      build: buildPropStack,
    },
    {
      id: 'prop-brush',
      width: 40, height: 40, frameWidth: 40, frameHeight: 40, frames: 1,
      build: buildPropBrush,
    },
    {
      id: 'prop-undo',
      width: 48, height: 56, frameWidth: 48, frameHeight: 56, frames: 1,
      build: buildPropUndo,
    },
    ...[['bg-office-window', 'rain'], ['bg-office-evening', 'evening'], ['bg-office-overcast', 'overcast']]
      .map(([id, weather]) => ({
        id, width: 160, height: 180, frameWidth: 80, frameHeight: 180, frames: 2,
        build: () => buildOfficeWindow(weather),
      })),

    // 4 Full-Scene Pixel-Art Backgrounds (The Censor's Desk aesthetic)
    {
      id: 'bg-menu-dither',
      width: 480, height: 300, frameWidth: 480, frameHeight: 300, frames: 1,
      build: buildBgMenuDither,
    },
    {
      id: 'bg-office-table',
      width: 480, height: 300, frameWidth: 480, frameHeight: 300, frames: 1,
      build: buildBgOfficeTable,
    },
    {
      id: 'bg-hearing-office',
      width: 320, height: 300, frameWidth: 160, frameHeight: 300, frames: 2,
      build: buildBgHearingOffice,
    },
    {
      id: 'bg-hearing-mat',
      width: 320, height: 300, frameWidth: 320, frameHeight: 300, frames: 1,
      build: buildBgHearingMat,
    },
  ];

  const manifest = {};

  for (const asset of assets) {
    const canvas = asset.build();
    if (canvas.w !== asset.width || canvas.h !== asset.height) {
      throw new Error(
        `Dimension mismatch for ${asset.id}: got ${canvas.w}x${canvas.h}, expected ${asset.width}x${asset.height}`,
      );
    }
    const filename = `${asset.id}.png`;
    const outPath = join(OUT_DIR, filename);
    const png = canvas.toPNG();
    writeFileSync(outPath, png);

    manifest[asset.id] = {
      src: `sprites/${filename}`,
      width: asset.width,
      height: asset.height,
      frameWidth: asset.frameWidth,
      frameHeight: asset.frameHeight,
      frames: asset.frames,
      frameNames: asset.frames === 6 ? ['idle1', 'idle2', 'blink', 'talk', 'shocked', 'pleased']
        : asset.frames === 2 ? ['weather1', 'weather2'] : ['still'],
    };
    console.log(`Generated ${filename} (${asset.width}x${asset.height}, ${asset.frames}f, ${png.length} bytes)`);
  }

  mkdirSync(join(ROOT, 'game', 'unity', 'Assets', 'Resources', 'Data'), { recursive: true });
  writeFileSync(MANIFEST_PATH, JSON.stringify({ sprites: manifest }, null, 2) + '\n', 'utf8');
  console.log(`Generated SpriteManifest.json (${Object.keys(manifest).length} entries)`);
}

main();
