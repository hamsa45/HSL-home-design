// Makes the Telugu pictures used by Assets/House/Scripts/Te.cs.   Run in the project folder:   swift Tools/telugu_text.swift
// Reads IndirammaPlan/telugu_sentences.txt (file name <tab> sentence, \n = new line) and writes the missing PNG files. White letters, clear background.
import AppKit
let LINE = 116, FONT: CGFloat = 60
let out = "Assets/House/Resources/Telugu/"
let font = NSFont(name: "KohinoorTelugu-Semibold", size: FONT) ?? NSFont(name: "KohinoorTelugu-Medium", size: FONT) ?? NSFont(name: "TeluguSangamMN-Bold", size: FONT)!
var made = 0
for row in try! String(contentsOfFile: "IndirammaPlan/telugu_sentences.txt", encoding: .utf8).split(separator: "\n") {
    let c = row.split(separator: "\t", maxSplits: 1).map(String.init); if c.count < 2 { continue }
    let path = out + c[0] + ".png"; if FileManager.default.fileExists(atPath: path) { continue }
    let lines = c[1].replacingOccurrences(of: "\\n", with: "\n").components(separatedBy: "\n").map { NSAttributedString(string: $0, attributes: [.font: font, .foregroundColor: NSColor.white]) }
    let w = (Int(ceil(lines.map { $0.size().width }.max()! + 12)) + 3) / 4 * 4, h = LINE * lines.count
    let rep = NSBitmapImageRep(bitmapDataPlanes: nil, pixelsWide: w, pixelsHigh: h, bitsPerSample: 8, samplesPerPixel: 4, hasAlpha: true, isPlanar: false, colorSpaceName: .deviceRGB, bytesPerRow: 0, bitsPerPixel: 0)!
    NSGraphicsContext.saveGraphicsState(); NSGraphicsContext.current = NSGraphicsContext(bitmapImageRep: rep)
    for (i, l) in lines.enumerated() { l.draw(at: NSPoint(x: (CGFloat(w) - l.size().width) / 2, y: CGFloat(h - (i + 1) * LINE) + (CGFloat(LINE) - l.size().height) / 2 + 5)) }
    NSGraphicsContext.restoreGraphicsState()
    try! rep.representation(using: .png, properties: [:])!.write(to: URL(fileURLWithPath: path)); made += 1
}
print("font \(font.fontName), made \(made) pictures")
