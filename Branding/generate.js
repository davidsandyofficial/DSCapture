// Draws the DSCapture logo and writes every icon and image that shows it. Needs only Node.js, no packages.
// Usage: node Branding/generate.js            write the files
//        node Branding/generate.js --check    only report files that differ
// File names keep the upstream ShareX names, so upstream changes stay easy to merge.
"use strict";
const fs = require("fs"), path = require("path"), zlib = require("zlib");
const root = path.join(__dirname, "..");
const check = process.argv.includes("--check");

const navy = [20, 33, 61], teal = [14, 124, 134], white = [255, 255, 255], coral = [255, 107, 74], page = [244, 247, 250], fold = [196, 208, 219];

// Signed distances in a 256 x 256 drawing; negative is inside.
const roundRect = (x0, y0, x1, y1, r) => (x, y) => {
    const qx = Math.abs(x - (x0 + x1) / 2) - (x1 - x0) / 2 + r, qy = Math.abs(y - (y0 + y1) / 2) - (y1 - y0) / 2 + r;
    return Math.hypot(Math.max(qx, 0), Math.max(qy, 0)) + Math.min(Math.max(qx, qy), 0) - r;
};
const segment = (ax, ay, bx, by) => (x, y) => {
    const dx = bx - ax, dy = by - ay, t = Math.min(1, Math.max(0, ((x - ax) * dx + (y - ay) * dy) / (dx * dx + dy * dy)));
    return Math.hypot(x - ax - t * dx, y - ay - t * dy);
};
const halfCircle = (cx, cy, r) => (x, y) => x >= cx ? Math.abs(Math.hypot(x - cx, y - cy) - r) : Math.min(Math.hypot(x - cx, y - cy + r), Math.hypot(x - cx, y - cy - r));
const circle = (cx, cy, r) => (x, y) => Math.hypot(x - cx, y - cy) - r;
const stroke = (width, ...parts) => (x, y) => Math.min(...parts.map(p => p(x, y))) - width / 2;
const place = (shape, scale, cx, cy) => (x, y) => shape((x - cx) / scale + 128, (y - cy) / scale + 128) * scale;

const letter = width => stroke(width, segment(94, 88, 94, 168), segment(94, 88, 122, 88), segment(94, 168, 122, 168), halfCircle(122, 128, 40));
const corners = stroke(16, segment(164, 50, 206, 50), segment(206, 50, 206, 92), segment(50, 164, 50, 206), segment(50, 206, 92, 206));
const tile = roundRect(8, 8, 248, 248, 56);
const gradient = (x, y) => { const t = Math.min(1, Math.max(0, (x + y - 40) / 432)); return navy.map((c, i) => c + (teal[i] - c) * t); };
const solid = color => () => color;

// Small sizes drop the corners and use a larger, heavier letter.
const logo = small => small
    ? [[roundRect(0, 0, 256, 256, 52), gradient], [place(letter(22), 1.5, 134, 128), solid(white)], [place(circle(128, 128, 12), 1.5, 134, 128), solid(coral)]]
    : [[tile, gradient], [corners, solid(white)], [letter(20), solid(white)], [circle(124, 128, 15), solid(coral)]];
const whiteLogo = small => small
    ? [[place(letter(24), 2, 128, 128), solid(white)]]
    : [[place(corners, 1.2, 128, 128), solid(white)], [place(letter(20), 1.2, 128, 128), solid(white)], [place(circle(124, 128, 14), 1.2, 128, 128), solid(white)]];
const fileLogo = small => {
    const sheet = roundRect(36, 4, 220, 252, 16), cut = (x, y) => (x - y - 168) / Math.SQRT2;
    return [
        [(x, y) => Math.max(sheet(x, y), cut(x, y)), solid(page)],
        [(x, y) => Math.max(cut(x, y), 172 - x, y - 52), solid(fold)],
        ...logo(small).map(([shape, color]) => [place(shape, 0.56, 128, 156), (x, y) => color((x - 128) / 0.56 + 128, (y - 156) / 0.56 + 128)])];
};

// Straight RGBA pixels, with the drawing centred in a width x height image at the given size.
function render(layers, width, height = width, size = Math.min(width, height)) {
    const out = Buffer.alloc(width * height * 4), unit = 256 / size;
    for (let py = 0; py < height; py++) for (let px = 0; px < width; px++) {
        // Only pixels near an edge need more than one sample.
        const mx = (px + 0.5 - (width - size) / 2) * unit, my = (py + 0.5 - (height - size) / 2) * unit;
        const n = layers.some(([shape]) => Math.abs(shape(mx, my)) < unit * 1.5) ? 4 : 1;
        let r = 0, g = 0, b = 0, a = 0;
        for (let sy = 0; sy < n; sy++) for (let sx = 0; sx < n; sx++) {
            const x = (px + (sx + 0.5) / n - (width - size) / 2) * unit, y = (py + (sy + 0.5) / n - (height - size) / 2) * unit;
            let cr = 0, cg = 0, cb = 0, ca = 0;
            for (const [shape, color] of layers) {
                const cover = Math.min(1, Math.max(0, 0.5 - shape(x, y) / unit * n));
                if (cover > 0) { const c = color(x, y), k = 1 - cover; cr = c[0] * cover + cr * k; cg = c[1] * cover + cg * k; cb = c[2] * cover + cb * k; ca = cover + ca * k; }
            }
            r += cr; g += cg; b += cb; a += ca;
        }
        const i = (py * width + px) * 4;
        if (a > 0) { out[i] = Math.round(r / a); out[i + 1] = Math.round(g / a); out[i + 2] = Math.round(b / a); out[i + 3] = Math.round(a / (n * n) * 255); }
    }
    return { width, height, data: out };
}

const crcTable = Array.from({ length: 256 }, (_, i) => { for (let k = 0; k < 8; k++) i = i & 1 ? 0xEDB88320 ^ (i >>> 1) : i >>> 1; return i >>> 0; });
const crc = buffer => { let c = 0xFFFFFFFF; for (const v of buffer) c = crcTable[(c ^ v) & 255] ^ (c >>> 8); return (c ^ 0xFFFFFFFF) >>> 0; };
function png({ width, height, data }) {
    const chunk = (type, body) => { const c = Buffer.concat([Buffer.from(type), body]), o = Buffer.alloc(8 + c.length); o.writeUInt32BE(body.length); c.copy(o, 4); o.writeUInt32BE(crc(c), 4 + c.length); return o; };
    const header = Buffer.alloc(13); header.writeUInt32BE(width); header.writeUInt32BE(height, 4); header[8] = 8; header[9] = 6;
    const raw = Buffer.alloc(height * (width * 4 + 1));
    for (let y = 0; y < height; y++) data.copy(raw, y * (width * 4 + 1) + 1, y * width * 4, (y + 1) * width * 4);
    return Buffer.concat([Buffer.from([137, 80, 78, 71, 13, 10, 26, 10]), chunk("IHDR", header), chunk("IDAT", zlib.deflateSync(raw, { level: 9 })), chunk("IEND", Buffer.alloc(0))]);
}
function bmpFrame({ width, height, data }) {
    const maskRow = Math.ceil(width / 32) * 4, o = Buffer.alloc(40 + width * height * 4 + maskRow * height);
    o.writeUInt32LE(40); o.writeInt32LE(width, 4); o.writeInt32LE(height * 2, 8); o.writeUInt16LE(1, 12); o.writeUInt16LE(32, 14); o.writeUInt32LE(width * height * 4, 20);
    for (let y = 0; y < height; y++) for (let x = 0; x < width; x++) {
        const s = ((height - 1 - y) * width + x) * 4, d = 40 + (y * width + x) * 4;
        o[d] = data[s + 2]; o[d + 1] = data[s + 1]; o[d + 2] = data[s]; o[d + 3] = data[s + 3];
        if (data[s + 3] === 0) o[40 + width * height * 4 + y * maskRow + (x >> 3)] |= 128 >> (x & 7);
    }
    return o;
}
function ico(design, sizes) {
    const frames = sizes.map(s => { const image = render(design(s <= 24), s); return s === 256 ? png(image) : bmpFrame(image); });
    const head = Buffer.alloc(6 + 16 * sizes.length); head.writeUInt16LE(1, 2); head.writeUInt16LE(sizes.length, 4);
    let offset = head.length;
    sizes.forEach((s, i) => { const e = 6 + 16 * i; head[e] = head[e + 1] = s & 255; head.writeUInt16LE(1, e + 4); head.writeUInt16LE(32, e + 6); head.writeUInt32LE(frames[i].length, e + 8); head.writeUInt32LE(offset, e + 12); offset += frames[i].length; });
    return Buffer.concat([head, ...frames]);
}

const svg = `<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 256 256" role="img" aria-label="DSCapture">
  <defs><linearGradient id="g" gradientUnits="userSpaceOnUse" x1="20" y1="20" x2="236" y2="236"><stop stop-color="#14213D"/><stop offset="1" stop-color="#0E7C86"/></linearGradient></defs>
  <rect x="8" y="8" width="240" height="240" rx="56" fill="url(#g)"/>
  <g fill="none" stroke="#FFF" stroke-linecap="round" stroke-linejoin="round">
    <path stroke-width="16" d="M164 50h42v42M50 164v42h42"/>
    <path stroke-width="20" d="M94 88h28a40 40 0 0 1 0 80H94z"/>
  </g>
  <circle cx="124" cy="128" r="15" fill="#FF6B4A"/>
</svg>
`;

let different = 0;
function write(file, content) {
    const target = path.join(root, file);
    if (fs.existsSync(target) && fs.readFileSync(target).equals(content)) return;
    different++;
    console.log((check ? "differs " : "wrote ") + file);
    if (!check) fs.writeFileSync(target, content);
}

const icon = ico(logo, [256, 48, 32, 16]);
for (const file of ["ShareX/ShareX_Icon.ico", "ShareX.HelpersLib/Resources/ShareX_Icon.ico", "ShareX.Steam/ShareX_Icon.ico"]) write(file, icon);
write("ShareX.HelpersLib/Resources/ShareX_Icon_White.ico", ico(whiteLogo, [256, 48, 32, 16]));
write("ShareX/ShareX_File_Icon.ico", ico(fileLogo, [16, 32, 48, 256]));
write("ShareX.HelpersLib/Resources/ShareX_Logo.png", png(render(logo(false), 256)));
write("Branding/DSCapture.svg", Buffer.from(svg));

// Microsoft Store images keep their size. The logo fills the small ones and has a margin in the tiles.
const store = "ShareX.Setup/MicrosoftStore/Assets";
for (const name of fs.readdirSync(path.join(root, store)).filter(n => n.endsWith(".png"))) {
    const old = fs.readFileSync(path.join(root, store, name)), width = old.readUInt32BE(16), height = old.readUInt32BE(20), side = Math.min(width, height);
    const size = /^(Large|Small)Tile|^Square150|^Wide/.test(name) ? Math.round(side * 0.62) : side;
    write(`${store}/${name}`, png(render(logo(size <= 24), width, height, size)));
}
console.log(different ? `${different} files` : "All files are up to date");
process.exitCode = check && different ? 1 : 0;
