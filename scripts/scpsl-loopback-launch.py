#!/usr/bin/env python3
"""Fail closed unless LocalAdmin is in a fresh Linux loopback-only namespace."""

import errno
import fcntl
import os
from pathlib import Path
import socket
import struct
import sys


# Linux netdevice(7): ifreq name and flags, and room for the rest of the union.
SIOCGIFFLAGS = 0x8913
SIOCSIFFLAGS = 0x8914
IFF_UP = 0x1
IFF_LOOPBACK = 0x8


def network_interfaces():
    # The process-specific proc view works without netlink socket access.
    return {
        line.split(":", 1)[0].strip()
        for line in Path("/proc/self/net/dev").read_text().splitlines()[2:]
    }


def assert_unrouted(family, destination):
    try:
        udp = socket.socket(family, socket.SOCK_DGRAM)
    except OSError as error:
        if family == socket.AF_INET6 and error.errno == errno.EAFNOSUPPORT:
            return
        raise

    with udp:
        try:
            # UDP connect tests routing without transmitting a datagram.
            udp.connect(destination)
        except OSError as error:
            if error.errno == errno.ENETUNREACH:
                return
            raise
    raise RuntimeError("a non-loopback address has a route")


def launch(outer_netns, outer_userns, authorization):
    if authorization not in {"0", "1"}:
        raise RuntimeError("invalid SCP:SL test authorization flag")
    if (os.readlink("/proc/self/ns/net") == outer_netns
            or os.readlink("/proc/self/ns/user") == outer_userns):
        raise RuntimeError("the process is not in fresh user and network namespaces")
    if network_interfaces() != {"lo"}:
        raise RuntimeError("the namespace does not contain exactly the loopback interface")

    with socket.socket(socket.AF_INET, socket.SOCK_DGRAM) as control:
        request = struct.pack("16sH22x", b"lo", 0)
        flags = struct.unpack_from("H", fcntl.ioctl(control, SIOCGIFFLAGS, request), 16)[0]
        if not flags & IFF_LOOPBACK:
            raise RuntimeError("lo is not a loopback interface")
        fcntl.ioctl(control, SIOCSIFFLAGS, struct.pack("16sH22x", b"lo", flags | IFF_UP))
        control.bind(("127.0.0.1", 0))

    ipv4 = Path("/proc/self/net/route").read_text().splitlines()[1:]
    ipv6_path = Path("/proc/self/net/ipv6_route")
    ipv6 = ipv6_path.read_text().splitlines() if ipv6_path.exists() else []
    if (network_interfaces() != {"lo"}
            or any(route.split()[0] != "lo" for route in ipv4 if route.strip())
            or any(route.split()[-1] != "lo" for route in ipv6 if route.strip())):
        raise RuntimeError("the namespace has non-loopback interfaces or routes")
    assert_unrouted(socket.AF_INET, ("192.0.2.1", 9))
    assert_unrouted(socket.AF_INET6, ("2001:db8::1", 9))

    env = os.environ.copy()
    env.pop("ACCEPT_SCPSL_EULA", None)
    if authorization == "1":
        env["ACCEPT_SCPSL_EULA"] = "TRUE"
    print("SCP:SL launch verified a fresh loopback-only network namespace.", flush=True)
    # --useDefault only makes the separate first-launch config wizard noninteractive.
    os.execve("./LocalAdmin", ["./LocalAdmin", "7777", "--useDefault"], env)


if __name__ == "__main__":
    try:
        launch(*sys.argv[1:])
    except (OSError, TypeError, RuntimeError) as error:
        print(f"Required SCP:SL isolation failed: {error}", file=sys.stderr)
        sys.exit(1)
