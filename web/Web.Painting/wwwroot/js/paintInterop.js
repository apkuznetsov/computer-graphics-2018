export function show(canvasId, width, height, rgba) {
    const canvas = document.getElementById(canvasId);
    if (!canvas) return;
    canvas.width = width;
    canvas.height = height;
    const ctx = canvas.getContext('2d');
    const img = new ImageData(new Uint8ClampedArray(rgba), width, height);
    ctx.putImageData(img, 0, 0);
}

export function downloadPng(canvasId, name) {
    const canvas = document.getElementById(canvasId);
    if (!canvas) return;
    canvas.toBlob(function (b) {
        const a = document.createElement('a');
        a.href = URL.createObjectURL(b);
        a.download = name;
        a.click();
        URL.revokeObjectURL(a.href);
    }, 'image/png');
}
