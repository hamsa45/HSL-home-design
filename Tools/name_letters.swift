// Raised 3D letters for the signs.   Run in the project folder:   swift Tools/name_letters.swift
import Foundation
import AppKit
import SceneKit
import SceneKit.ModelIO
import ModelIO
// raised letters as a plain OBJ: centred, front face towards +Z, 1 unit = 1 unit of font size/100
func make(_ s: String, _ fontName: String, _ path: String, depth: CGFloat, spacing: CGFloat) {
    let p = NSMutableParagraphStyle(); p.alignment = .center; p.lineHeightMultiple = spacing
    let f = NSFont(name: fontName, size: 100)!
    let t = SCNText(string: NSAttributedString(string: s, attributes: [.font: f, .paragraphStyle: p, .kern: 2]), extrusionDepth: depth)
    t.containerFrame = CGRect(x: 0, y: 0, width: 4000, height: 1000); t.isWrapped = true; t.alignmentMode = CATextLayerAlignmentMode.center.rawValue
    t.flatness = 0.9; t.chamferRadius = 1.2;
    let g = SCNGeometry(mdlMesh: MDLMesh(scnGeometry: t))
    var V: [SIMD3<Float>] = [], N: [SIMD3<Float>] = []
    func read(_ src: SCNGeometrySource) -> [SIMD3<Float>] {
        (0..<src.vectorCount).map { i in src.data.withUnsafeBytes { b in
            let o = src.dataOffset + i * src.dataStride
            return SIMD3(b.loadUnaligned(fromByteOffset: o, as: Float.self), b.loadUnaligned(fromByteOffset: o + 4, as: Float.self), b.loadUnaligned(fromByteOffset: o + 8, as: Float.self)) } }
    }
    V = read(g.sources(for: .vertex)[0]); N = read(g.sources(for: .normal)[0])
    var lo = V[0], hi = V[0]; for v in V { lo = simd_min(lo, v); hi = simd_max(hi, v) }
    let c = (lo + hi) / 2; var out = "# \(s.replacingOccurrences(of: "\n", with: " / "))\no name\n"
    for v in V { let q = (v - SIMD3(c.x, c.y, lo.z)) / 100; out += String(format: "v %.5f %.5f %.5f\n", q.x, q.y, q.z) }
    var tris = 0, faces = ""
    for e in g.elements {
        let size = e.bytesPerIndex
        func at(_ i: Int) -> Int { e.data.withUnsafeBytes { b in size == 2 ? Int(b.loadUnaligned(fromByteOffset: i * 2, as: UInt16.self)) : Int(b.loadUnaligned(fromByteOffset: i * 4, as: UInt32.self)) } + 1 }
        func tri(_ a: Int, _ b: Int, _ c: Int) { if a != b && b != c && a != c { faces += "f \(a)//\(a) \(b)//\(b) \(c)//\(c)\n"; tris += 1; for i in [a, b, c] where !N[i - 1].x.isFinite || !N[i - 1].y.isFinite { N[i - 1] = simd_normalize(simd_cross(V[b - 1] - V[a - 1], V[c - 1] - V[a - 1])) } } }   // a corner without a direction flares in the sun
        switch e.primitiveType {
        case .triangles: for k in 0..<e.primitiveCount { tri(at(3*k), at(3*k+1), at(3*k+2)) }
        case .triangleStrip: for k in 0..<e.primitiveCount { k % 2 == 0 ? tri(at(k), at(k+1), at(k+2)) : tri(at(k+1), at(k), at(k+2)) }
        default: print("unknown element type", e.primitiveType.rawValue)
        }
    }
    for n in N { out += String(format: "vn %.4f %.4f %.4f\n", n.x, n.y, n.z) }
    out += faces
    try! out.write(toFile: path, atomically: true, encoding: .utf8)
    print(path, "verts", V.count, "tris", tris, "size", (hi - lo) / 100)
}
let dir = "Assets/House/Meshes/", bold = "TeluguSangamMN-Bold"
make("హంస సాంబలక్ష్మి నిలయం", bold, dir + "te_name_front.obj", depth: 9, spacing: 1.0)
make("హంస\nసాంబ\nలక్ష్మి\nనిలయం", bold, dir + "te_name_gate.obj", depth: 5, spacing: 1.0)
make("ఓం", bold, dir + "te_om.obj", depth: 9, spacing: 1.0)
make("స్వాగతం", bold, dir + "te_welcome.obj", depth: 4, spacing: 1.0)
make("డిజైన్-1\nచూడండి", bold, dir + "te_sign_first.obj", depth: 5, spacing: 1.0)
make("డిజైన్-2\nచూడండి", bold, dir + "te_sign_new.obj", depth: 5, spacing: 1.0)
make("డిజైన్-3\nచూడండి", bold, dir + "te_sign_third.obj", depth: 5, spacing: 1.0)
