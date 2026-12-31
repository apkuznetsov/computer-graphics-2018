export async function decode(fileBytes, mime) {
    const blob = new Blob([fileBytes], { type: mime });
    const bitmap = await createImageBitmap(blob);
    const canvas = document.createElement('canvas');
    canvas.width = bitmap.width;
    canvas.height = bitmap.height;
    const ctx = canvas.getContext('2d', { willReadFrequently: true });
    ctx.drawImage(bitmap, 0, 0);
    const data = ctx.getImageData(0, 0, canvas.width, canvas.height);
    bitmap.close();
    return { width: canvas.width, height: canvas.height, rgba: new Uint8Array(data.data.buffer) };
}

export function pickImage() {
    return new Promise(function (resolve) {
        const input = document.createElement('input');
        input.type = 'file';
        input.accept = 'image/*';
        input.onchange = async function () {
            const f = input.files[0];
            if (!f) { resolve(null); return; }
            if (f.size > 12 * 1024 * 1024) { resolve({ tooLarge: true }); return; }
            const bytes = new Uint8Array(await f.arrayBuffer());
            const img = await decode(bytes, f.type || 'image/jpeg');
            img.tooLarge = false;
            resolve(img);
        };
        input.click();
    });
}

export function show(canvasId, width, height, rgba) {
    const canvas = document.getElementById(canvasId);
    if (!canvas) return;
    canvas.width = width;
    canvas.height = height;
    const ctx = canvas.getContext('2d');
    const img = new ImageData(new Uint8ClampedArray(rgba), width, height);
    ctx.putImageData(img, 0, 0);
}

export function downloadJpeg(canvasId, name) {
    const canvas = document.getElementById(canvasId);
    if (!canvas) return;
    canvas.toBlob(function (b) {
        const a = document.createElement('a');
        a.href = URL.createObjectURL(b);
        a.download = name;
        a.click();
        URL.revokeObjectURL(a.href);
    }, 'image/jpeg', 0.92);
}
