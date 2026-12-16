"""Sends a file to the console over the debug server: net.receive listens there, so nothing has to reach the PC."""

import os
import socket
import threading
import time

from debugclient import DebugClient

PORT = 4620


def send(t, data, path, timeout=600):
    """Writes bytes, or a local file given by its path, to path on the console's drives."""
    size = os.path.getsize(data) if isinstance(data, str) else len(data)
    answer = {}

    def receive():
        try:
            with DebugClient(t.host, t.port, timeout=timeout) as other:
                answer['result'] = other.call('net.receive', PORT, path, 0, 30)
        except Exception as e:  # Told to the test below.
            answer['error'] = e

    thread = threading.Thread(target=receive, daemon=True)
    thread.start()
    peer = None
    for _ in range(100):
        time.sleep(0.1)
        try:
            peer = socket.create_connection((t.host, PORT), timeout=timeout)
            break
        except OSError:
            if 'error' in answer:
                break
    if peer is None:
        raise answer.get('error') or ConnectionError('%s:%d took no connection' % (t.host, PORT))
    with peer:
        if isinstance(data, str):
            with open(data, 'rb') as f:
                peer.sendfile(f)
        else:
            peer.sendall(data)
        peer.shutdown(socket.SHUT_WR)
        thread.join(timeout)
    if 'error' in answer:
        raise answer['error']
    t.equal(answer.get('result', {}).get('bytes'), size, 'bytes written to %s' % path)


def app_folder(t):
    """The dashboard's own folder, where it can be written; skips elsewhere (a run from a disc, or in xenia)."""
    location = t.call('app.location')
    if not location['path'] or not location['writable']:
        t.skip("the dashboard's folder can't be written")
    return location['path']
