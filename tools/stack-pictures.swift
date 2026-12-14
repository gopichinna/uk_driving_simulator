import AppKit
// usage: stack <out.png> <top.jpg> <bottom.jpg>  (puts the bottom picture under the top one, same width, 512 px wide)
let a = CommandLine.arguments
guard a.count == 4, let top = NSImage(contentsOfFile: a[2]), let bottom = NSImage(contentsOfFile: a[3]) else { exit(1) }
var w: CGFloat = 512
var ht = top.size.height * w / top.size.width, hb = bottom.size.height * (w * 0.8) / bottom.size.width
let k = 512 / (ht + hb + 6)   // the long side is exactly 512 px
w *= k; ht *= k; hb *= k
let H = 512; w = w.rounded()
let rep = NSBitmapImageRep(bitmapDataPlanes: nil, pixelsWide: Int(w), pixelsHigh: H, bitsPerSample: 8, samplesPerPixel: 4, hasAlpha: true, isPlanar: false, colorSpaceName: .deviceRGB, bytesPerRow: 0, bitsPerPixel: 0)!
NSGraphicsContext.saveGraphicsState(); NSGraphicsContext.current = NSGraphicsContext(bitmapImageRep: rep)
NSColor.white.setFill(); NSRect(x: 0, y: 0, width: w, height: CGFloat(H)).fill()
bottom.draw(in: NSRect(x: w * 0.1, y: 0, width: w * 0.8, height: hb))
top.draw(in: NSRect(x: 0, y: hb + 6, width: w, height: ht))
NSGraphicsContext.restoreGraphicsState()
try! rep.representation(using: .png, properties: [:])!.write(to: URL(fileURLWithPath: a[1]))
