// Makes the small photos and icons of the bento menu and of the web start page.   Run in the project folder:   swift Tools/menu_pictures.swift
// Photos are cut out of IndirammaPlan/renders_E, renders_F and renders_G, so run it again after the house pictures were made new.
import AppKit
let app = "Assets/House/Resources/Menu/", web = "Assets/WebGLTemplates/Indiramma/img/", plan = "IndirammaPlan/renders_"
for d in [app, web] { try! FileManager.default.createDirectory(atPath: d, withIntermediateDirectories: true) }

func cut(_ from: String, _ to: String, _ x: Int, _ y: Int, _ w: Int, _ h: Int, _ width: Int) {
    guard let src = NSImage(contentsOfFile: plan + from + ".png")?.cgImage(forProposedRect: nil, context: nil, hints: nil), let part = src.cropping(to: CGRect(x: x, y: y, width: w, height: h)) else { print("missing", from); return }
    let W = width / 4 * 4, H = Int((Double(width) * Double(h) / Double(w)).rounded()) / 4 * 4
    let c = CGContext(data: nil, width: W, height: H, bitsPerComponent: 8, bytesPerRow: 0, space: CGColorSpace(name: CGColorSpace.sRGB)!, bitmapInfo: CGImageAlphaInfo.noneSkipLast.rawValue)!
    c.interpolationQuality = .high; c.draw(part, in: CGRect(x: 0, y: 0, width: W, height: H))
    let rep = NSBitmapImageRep(cgImage: c.makeImage()!); try! rep.representation(using: .jpeg, properties: [.compressionFactor: to.hasPrefix(web) ? 0.72 : 0.9])!.write(to: URL(fileURLWithPath: to + ".jpg"))
}
// app: rooms of each house, then the outside pictures both share. Sides are 256 or 512, only such pictures can be made small for the web
func both(_ x: Int, _ y: Int, _ w: Int, _ h: Int, _ f: String, _ e: String, _ to: String, _ width: Int) { cut("F/" + f, app + "F_" + to, x, y, w, h, width); cut("E/" + e, app + "E_" + to, x, y, w, h, width) }
both(260, 0, 900, 900, "05_Hall", "05_Hall", "Hall", 512); both(330, 40, 820, 820, "04_Plan_view", "04_Plan_view", "Plan", 512)
cut("F/06_Kitchen", app + "F_Kitchen", 80, 100, 1400, 700, 512); cut("E/06_Kitchen", app + "E_Kitchen", 0, 90, 1400, 700, 512); cut("F/07_Puja_room", app + "F_Puja", 500, 0, 700, 700, 256); cut("E/10_Puja_room", app + "E_Puja", 400, 40, 800, 800, 256)
cut("F/08_Bathroom", app + "F_Bathroom", 330, 0, 900, 900, 256); cut("E/11_Bathroom", app + "E_Bathroom", 300, 0, 900, 900, 256)
cut("F/11_Master_bedroom", app + "F_Master", 760, 0, 450, 900, 256); cut("E/07_Master_bedroom", app + "E_Master", 800, 0, 450, 900, 256); cut("F/10_Mothers_room", app + "F_Mother", 620, 0, 450, 900, 256); cut("E/08_Mothers_room", app + "E_Mother", 800, 0, 450, 900, 256)
cut("F/03_Gate", app + "Gate", 560, 0, 900, 900, 256); cut("F/14_Stairs_and_north_door", app + "Roof", 600, 40, 700, 700, 256); cut("F/02_Orbit", app + "Around", 430, 130, 760, 760, 256); cut("F/13_Front_elevation", app + "Front", 760, 30, 780, 780, 256)
// Design-3
cut("G/05_Hall", app + "G_Hall", 350, 0, 900, 900, 512); cut("G/04_Plan_view", app + "G_Plan", 330, 40, 820, 820, 512); cut("G/06_Kitchen", app + "G_Kitchen", 100, 100, 1400, 700, 512); cut("G/07_Puja_room", app + "G_Puja", 500, 0, 700, 700, 256); cut("G/08_Bathroom", app + "G_Bathroom", 300, 0, 900, 900, 256)
cut("G/11_Master_bedroom", app + "G_Master", 760, 0, 450, 900, 256); cut("G/10_Mothers_room", app + "G_Mother", 760, 0, 450, 900, 256); cut("G/12_Hall", app + "G_Dining", 350, 0, 900, 900, 256)
cut("G/03_Gate", app + "G_Gate", 450, 0, 900, 900, 256); cut("G/14_Stairs", app + "G_Roof", 380, 60, 700, 700, 256); cut("G/02_Orbit", app + "G_Around", 330, 160, 760, 760, 256); cut("G/13_Front_elevation", app + "G_Front", 640, 30, 780, 780, 256)      // another front than the first two
// web start page: the house from outside, then the rooms of each design
cut("F/13_Front_elevation", web + "front", 0, 0, 1600, 900, 1400)
cut("F/05_Hall", web + "hall_F", 280, 0, 1200, 900, 480); cut("F/06_Kitchen", web + "kitchen_F", 130, 0, 1200, 900, 480); cut("F/08_Bathroom", web + "bath_F", 200, 0, 1200, 900, 480); cut("F/07_Puja_room", web + "puja_F", 500, 0, 700, 700, 320)
cut("G/13_Front_elevation", web + "front_G", 0, 0, 1600, 900, 1400); cut("G/05_Hall", web + "hall_G", 200, 0, 1200, 900, 480); cut("G/06_Kitchen", web + "kitchen_G", 200, 0, 1200, 900, 480); cut("G/08_Bathroom", web + "bath_G", 200, 0, 1200, 900, 480); cut("G/12_Hall", web + "dining_G", 350, 0, 900, 900, 320)
cut("E/05_Hall", web + "hall_E", 280, 0, 1200, 900, 480); cut("E/06_Kitchen", web + "kitchen_E", 130, 0, 1200, 900, 480); cut("E/11_Bathroom", web + "bath_E", 200, 0, 1200, 900, 480); cut("E/10_Puja_room", web + "puja_E", 400, 40, 800, 800, 320)

// icons: white on clear, coloured by the app
func icon(_ name: String, _ draw: () -> Void) {
    let n = 128, rep = NSBitmapImageRep(bitmapDataPlanes: nil, pixelsWide: n, pixelsHigh: n, bitsPerSample: 8, samplesPerPixel: 4, hasAlpha: true, isPlanar: false, colorSpaceName: .deviceRGB, bytesPerRow: 0, bitsPerPixel: 0)!
    NSGraphicsContext.saveGraphicsState(); NSGraphicsContext.current = NSGraphicsContext(bitmapImageRep: rep); NSColor.white.set(); let s = NSAffineTransform(); s.scale(by: 128.0 / 96); s.concat(); draw(); NSGraphicsContext.restoreGraphicsState()
    try! rep.representation(using: .png, properties: [:])!.write(to: URL(fileURLWithPath: app + "icon_" + name + ".png"))
}
func line(_ p: [(Double, Double)], close: Bool = false, fill: Bool = false) {
    let b = NSBezierPath(); b.lineWidth = 9; b.lineCapStyle = .round; b.lineJoinStyle = .round; b.move(to: NSPoint(x: p[0].0, y: p[0].1)); for q in p.dropFirst() { b.line(to: NSPoint(x: q.0, y: q.1)) }
    if close { b.close() }; b.stroke(); if fill { b.fill() }
}
func dot(_ x: Double, _ y: Double, _ r: Double) { NSBezierPath(ovalIn: NSRect(x: x - r, y: y - r, width: 2 * r, height: 2 * r)).fill() }
icon("door") { line([(24, 10), (24, 86), (72, 86), (72, 10)]); line([(10, 10), (86, 10)]); dot(58, 46, 6) }
icon("door_open") { line([(24, 10), (24, 86), (72, 86), (72, 10)]); line([(10, 10), (86, 10)]); line([(28, 14), (28, 80), (50, 68), (50, 18)], close: true, fill: true) }
icon("fan") { for i in 0..<3 { let t = NSAffineTransform(); t.translateX(by: 48, yBy: 48); t.rotate(byDegrees: Double(i) * 120 + 90); let b = NSBezierPath(roundedRect: NSRect(x: 8, y: -4, width: 36, height: 15), xRadius: 7, yRadius: 7); (t as AffineTransform).transform(b).fill() }; dot(48, 48, 10) }
icon("roof_off") { line([(12, 58), (84, 58)]); line([(22, 34), (22, 10), (74, 10), (74, 34)]); line([(48, 70), (48, 90)]); line([(38, 80), (48, 90), (58, 80)]) }
icon("roof_on") { line([(12, 40), (84, 40)]); line([(22, 34), (22, 10), (74, 10), (74, 34)]); line([(48, 90), (48, 58)]); line([(38, 68), (48, 58), (58, 68)]) }
icon("close") { line([(22, 22), (74, 74)]); line([(22, 74), (74, 22)]) }
icon("up") { line([(18, 34), (48, 64), (78, 34)]) }
icon("down") { line([(18, 62), (48, 32), (78, 62)]) }
icon("left") { line([(62, 18), (32, 48), (62, 78)]) }
icon("right") { line([(34, 18), (64, 48), (34, 78)]) }
icon("empty") { line([(20, 20), (20, 76), (76, 76), (76, 20)], close: true) }
icon("plus") { line([(14, 48), (82, 48)]); line([(48, 14), (48, 82)]) }
icon("minus") { line([(14, 48), (82, 48)]) }
icon("whole") { for (x, y) in [(1.0, 1.0), (-1.0, 1.0), (1.0, -1.0), (-1.0, -1.0)] { line([(48 + x * 34, 48 + y * 14), (48 + x * 34, 48 + y * 34), (48 + x * 14, 48 + y * 34)]) } }
icon("home") { line([(10, 48), (48, 84), (86, 48)]); line([(22, 44), (22, 12), (74, 12), (74, 44)]); line([(48, 14), (48, 34)]) }
icon("tick") { line([(16, 48), (40, 24), (82, 74)]) }
icon("walk") { dot(52, 82, 10); line([(50, 62), (44, 38)]); line([(44, 38), (60, 26), (64, 8)]); line([(44, 38), (34, 22), (20, 10)]); line([(50, 62), (66, 50), (76, 52)]); line([(50, 62), (32, 56), (26, 42)]) }
icon("look") { dot(48, 62, 15); line([(26, 14), (28, 26), (40, 34), (56, 34), (68, 26), (70, 14)]); line([(16, 74), (6, 62), (16, 50)]); line([(80, 74), (90, 62), (80, 50)]) }
// a pointing hand, white with a dark edge; the tip of the finger is at 48 % from the left and 10 % from the top
do {
    let n = 256, rep = NSBitmapImageRep(bitmapDataPlanes: nil, pixelsWide: n, pixelsHigh: n, bitsPerSample: 8, samplesPerPixel: 4, hasAlpha: true, isPlanar: false, colorSpaceName: .deviceRGB, bytesPerRow: 0, bitsPerPixel: 0)!
    NSGraphicsContext.saveGraphicsState(); NSGraphicsContext.current = NSGraphicsContext(bitmapImageRep: rep); let s = NSAffineTransform(); s.scale(by: 256.0 / 192); s.concat(); let dark = NSColor(srgbRed: 0.133, green: 0.157, blue: 0.176, alpha: 1)
    func shape(_ grow: Double) { for (x, y, w, h, r) in [(78.0, 40.0, 30.0, 138.0, 15.0), (104, 50, 28, 74, 14), (127, 46, 27, 68, 13), (149, 42, 25, 58, 12), (78, 14, 96, 74, 28)] { NSBezierPath(roundedRect: NSRect(x: x - grow, y: y - grow, width: w + 2 * grow, height: h + 2 * grow), xRadius: r + grow, yRadius: r + grow).fill() }
        let t = NSBezierPath(); t.lineCapStyle = .round; t.lineWidth = 28 + 2 * grow; t.move(to: NSPoint(x: 92, y: 42)); t.line(to: NSPoint(x: 50, y: 88)); t.stroke() }
    dark.set(); shape(7); NSColor.white.set(); shape(0); dark.set(); for (x, a, b) in [(105.5, 78.0, 112.0), (129.5, 74, 104), (151.5, 70, 92)] { let l = NSBezierPath(); l.lineCapStyle = .round; l.lineWidth = 5; l.move(to: NSPoint(x: x, y: a)); l.line(to: NSPoint(x: x, y: b)); l.stroke() }
    NSGraphicsContext.restoreGraphicsState(); try! rep.representation(using: .png, properties: [:])!.write(to: URL(fileURLWithPath: app + "icon_hand.png"))
}
extension AffineTransform { func transform(_ b: NSBezierPath) -> NSBezierPath { let c = b.copy() as! NSBezierPath; c.transform(using: self); return c } }
print("done")
