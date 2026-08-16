from __future__ import annotations

import argparse
from http.server import SimpleHTTPRequestHandler, ThreadingHTTPServer
from pathlib import Path
from urllib.parse import parse_qs, urlparse


ALLOWED_FILES = {
    "lifestyle-light.webm",
    "lifestyle-breeze.webm",
    "lifestyle-horizon.webm",
}
MAX_FILE_SIZE = 20 * 1024 * 1024


class DemoVideoHandler(SimpleHTTPRequestHandler):
    output_directory: Path

    def do_POST(self) -> None:
        request = urlparse(self.path)
        name = parse_qs(request.query).get("name", [""])[0]
        content_length = int(self.headers.get("Content-Length", "0"))

        if request.path != "/upload" or name not in ALLOWED_FILES:
            self.send_error(400, "Nome de vídeo não permitido")
            return

        if content_length <= 0 or content_length > MAX_FILE_SIZE:
            self.send_error(413, "Tamanho de vídeo inválido")
            return

        content = self.rfile.read(content_length)
        destination = self.output_directory / name
        destination.write_bytes(content)
        self.send_response(204)
        self.end_headers()
        print(f"Gerado: {destination} ({len(content)} bytes)", flush=True)


def main() -> None:
    parser = argparse.ArgumentParser(description="Recebe vídeos fictícios gerados localmente pelo navegador.")
    parser.add_argument("--output", type=Path, required=True)
    parser.add_argument("--port", type=int, default=5094)
    arguments = parser.parse_args()

    arguments.output.mkdir(parents=True, exist_ok=True)
    DemoVideoHandler.output_directory = arguments.output.resolve()
    server = ThreadingHTTPServer(("127.0.0.1", arguments.port), DemoVideoHandler)
    print(f"Gerador disponível em http://127.0.0.1:{arguments.port}/demo-video-generator.html", flush=True)
    server.serve_forever()


if __name__ == "__main__":
    main()
