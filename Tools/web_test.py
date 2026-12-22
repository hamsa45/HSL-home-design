# Opens the web app on this computer only: python3 Tools/web_test.py  then http://localhost:8123
# Sends the files the way Firebase does: plain on disk, compressed (gzip) on the way to the browser.
import functools, gzip, http.server, os
ROOT = os.path.join(os.path.dirname(os.path.abspath(__file__)), "..", "WebApp", "public")
KINDS = {".wasm": "application/wasm", ".js": "text/javascript; charset=utf-8", ".data": "application/octet-stream", ".html": "text/html; charset=utf-8"}

@functools.lru_cache(8)
def packed(path, changed):
    with open(path, "rb") as f: return gzip.compress(f.read(), 1)

class Page(http.server.SimpleHTTPRequestHandler):
    protocol_version = "HTTP/1.1"
    def do_GET(self):
        path = self.translate_path(self.path); path = os.path.join(path, "index.html") if os.path.isdir(path) else path; kind = KINDS.get(os.path.splitext(path)[1])
        if not kind or not os.path.isfile(path): return super().do_GET()
        body = packed(path, os.path.getmtime(path)); self.send_response(200)
        for k, v in (("Content-Type", kind), ("Content-Encoding", "gzip"), ("Content-Length", str(len(body)))): self.send_header(k, v)
        self.end_headers(); self.wfile.write(body)
    def end_headers(self):
        self.send_header("Cache-Control", "public, max-age=31536000, immutable" if "/Build/" in self.path else "no-cache"); super().end_headers()
    def log_message(self, *a): pass

port = int(os.environ.get("PORT", 8123)); print(f"http://localhost:{port}", flush=True)
http.server.ThreadingHTTPServer(("127.0.0.1", port), functools.partial(Page, directory=ROOT)).serve_forever()
