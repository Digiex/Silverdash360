"""A release as GitHub's API gives one, served from this PC: for trying an update before a release is public.

It answers the three requests an update makes, the way GitHub does:

  .../releases/latest   the release: its tag, its notes and its files, each with its size and its SHA-256 (digest)
  .../releases/assets/N a file, to a request that accepts application/octet-stream: sent on (302) to another address
                        whose query has percent-escapes in it, %20 among them, as GitHub's file storage has. An updater
                        that unescapes the address it's sent to asks for the wrong one, which this server turns down.
  /release-assets/...   the file itself, whole or from an offset (Range)

Every request is kept with the User-Agent it came with, which names the version that asked (Silverdash360/1.1.0).
Over plain HTTP: the dashboard reads a release from any address a test names (update.check).
"""

import hashlib
import http.server
import json
import os
import threading
import urllib.parse

REPOSITORY = '/repos/Digiex/Silverdash360/releases'


def sha256_of(path):
    digest = hashlib.sha256()
    with open(path, 'rb') as f:
        for block in iter(lambda: f.read(1 << 20), b''):
            digest.update(block)
    return digest.hexdigest()


class ReleaseServer:
    def __init__(self, bind='127.0.0.1', host=None, port=0):
        """bind is the address listened on; host is the name the console reaches this PC by, when it isn't bind."""
        self.requests = []      # (path, User-Agent), in the order they came
        self.release = None
        self.files = {}         # asset id: (name, path, size, sha256)
        self.lock = threading.Lock()
        server = self

        class Handler(http.server.BaseHTTPRequestHandler):
            def do_GET(self):
                with server.lock:
                    server.requests.append((self.path, self.headers.get('User-Agent', '')))
                try:
                    server.answer(self)
                except (ConnectionError, OSError):
                    pass    # the dashboard closed the connection

            def log_message(self, *args):
                pass

        self.server = http.server.ThreadingHTTPServer((bind, port), Handler)
        self.url = 'http://%s:%d' % (host or bind, self.server.server_port)
        self.latest = self.url + REPOSITORY + '/latest'
        threading.Thread(target=self.server.serve_forever, daemon=True).start()

    def offer(self, version, zips, notes='A release made up for the update test.'):
        """Makes the latest release one of this version with these files (paths), as GitHub lists them: by name."""
        tag, files, assets = 'v' + version, {}, []
        for number, path in enumerate(sorted(zips, key=lambda p: os.path.basename(p).lower()), 1):
            name, size = os.path.basename(path), os.path.getsize(path)
            files[number] = (name, path, size, sha256_of(path))
            assets.append({
                'id': number, 'name': name, 'size': size, 'digest': 'sha256:' + files[number][3], 'state': 'uploaded',
                'content_type': 'application/zip' if name.endswith('.zip') else 'application/octet-stream',
                'url': '%s%s/assets/%d' % (self.url, REPOSITORY, number),
                'browser_download_url': '%s/Digiex/Silverdash360/releases/download/%s/%s' % (self.url, tag, name),
            })
        release = {
            'tag_name': tag, 'name': 'Silverdash360 ' + version, 'body': notes, 'draft': False, 'prerelease': False,
            'html_url': 'https://github.com/Digiex/Silverdash360/releases/tag/' + tag, 'assets': assets,
        }
        with self.lock:
            self.release, self.files = release, files

    def asked(self, since=0):
        with self.lock:
            return list(self.requests[since:])

    def answer(self, request):
        path, _, query = request.path.partition('?')
        with self.lock:
            release, files = self.release, dict(self.files)
        if path.endswith('/latest') and release:
            return self.send(request, 200, json.dumps(release).encode(), 'application/json; charset=utf-8')
        if path.startswith(REPOSITORY + '/assets/'):
            number = path.rsplit('/', 1)[1]
            entry = files.get(int(number)) if number.isdigit() else None
            if entry is None:
                return self.send(request, 404, b'{"message":"Not Found"}', 'application/json')
            if 'application/octet-stream' not in request.headers.get('Accept', ''):
                asset = next(a for a in release['assets'] if a['id'] == int(number))
                return self.send(request, 200, json.dumps(asset).encode(), 'application/json; charset=utf-8')
            request.send_response(302)
            request.send_header('Location', self.url + self.stored(int(number), entry[0]))
            request.send_header('Content-Length', '0')
            request.end_headers()
            return None
        if path.startswith('/release-assets/'):
            number = path.rsplit('/', 1)[1]
            entry = files.get(int(number)) if number.isdigit() else None
            # The address as it was given, escapes and all: one that was unescaped on the way is another address.
            if entry is None or request.path != self.stored(int(number), entry[0]):
                return self.send(request, 400, b'Bad query', 'text/plain')
            return self.send_file(request, entry)
        return self.send(request, 404, b'{"message":"Not Found"}', 'application/json')

    @staticmethod
    def stored(number, name):
        """Where a file is sent on to: the query as GitHub's storage writes it, a space as %20."""
        return '/release-assets/%d?response-content-disposition=%s&response-content-type=application%%2Foctet-stream' % (
            number, urllib.parse.quote('attachment; filename=' + name, safe=''))

    @staticmethod
    def send(request, status, body, kind):
        request.send_response(status)
        request.send_header('Content-Type', kind)
        request.send_header('Content-Length', str(len(body)))
        request.end_headers()
        request.wfile.write(body)

    @staticmethod
    def send_file(request, entry):
        name, path, size, _ = entry
        start, wanted = 0, request.headers.get('Range', '')
        if wanted.startswith('bytes=') and wanted[6:].split('-')[0].isdigit():
            start = min(int(wanted[6:].split('-')[0]), size)
        request.send_response(206 if start else 200)
        request.send_header('Content-Type', 'application/octet-stream')
        request.send_header('Content-Disposition', 'attachment; filename=' + name)
        request.send_header('Content-Length', str(size - start))
        if start:
            request.send_header('Content-Range', 'bytes %d-%d/%d' % (start, size - 1, size))
        request.end_headers()
        with open(path, 'rb') as f:
            f.seek(start)
            for block in iter(lambda: f.read(1 << 16), b''):
                request.wfile.write(block)

    def close(self):
        self.server.shutdown()
        self.server.server_close()
