import AppKit
import Foundation
// usage: sheet <out.png> <signsDir> id|name ...   (15 items per sheet, 5 across)
let args = CommandLine.arguments
let out = args[1], dir = args[2]
let items = Array(args[3...])
let cols = 5, cw = 250, ch = 205
let rows = (items.count + cols - 1) / cols
let W = cols * cw, H = rows * ch
let rep = NSBitmapImageRep(bitmapDataPlanes: nil, pixelsWide: W, pixelsHigh: H, bitsPerSample: 8, samplesPerPixel: 4, hasAlpha: true, isPlanar: false, colorSpaceName: .deviceRGB, bytesPerRow: 0, bitsPerPixel: 0)!
NSGraphicsContext.saveGraphicsState()
NSGraphicsContext.current = NSGraphicsContext(bitmapImageRep: rep)
NSColor(white: 0.93, alpha: 1).setFill(); NSRect(x: 0, y: 0, width: W, height: H).fill()
let attrs: [NSAttributedString.Key: Any] = [.font: NSFont.systemFont(ofSize: 13, weight: .semibold), .foregroundColor: NSColor.black]
for (i, it) in items.enumerated() {
    let parts = it.components(separatedBy: "|")
    let file = parts[0], name = parts[1]
    let col = i % cols, row = i / cols
    let x = col * cw, y = H - (row + 1) * ch
    if let img = NSImage(contentsOfFile: "\(dir)/\(file)") {
        let s = img.size; let k = min(200 / s.width, 150 / s.height)
        let w = s.width * k, h = s.height * k
        img.draw(in: NSRect(x: CGFloat(x) + (CGFloat(cw) - w) / 2, y: CGFloat(y) + 55 + (150 - h) / 2, width: w, height: h))
    }
    (name as NSString).draw(in: NSRect(x: x + 6, y: y + 2, width: cw - 12, height: 50), withAttributes: attrs)
}
NSGraphicsContext.restoreGraphicsState()
let data = rep.representation(using: .png, properties: [:])!
try! data.write(to: URL(fileURLWithPath: out))
