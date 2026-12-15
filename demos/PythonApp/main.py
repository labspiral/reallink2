"""Run a speed module on Windows. Press Ctrl+C for an orderly shutdown."""

import argparse
import queue

from reallink import Client


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("port", type=int, nargs="?", default=1883)
    parser.add_argument("--once", action="store_true", help="Stop after one sample")
    args = parser.parse_args()
    if not 1 <= args.port <= 65535:
        parser.error("port must be in 1-65535")

    client_id = "PythonApp"
    topic = "equipment/demo/" + client_id + "/speed"
    inbox = queue.Queue(maxsize=1)

    # Keep the MQTT callback short. Only the module's start function waits for data.
    # MQTT 콜백은 데이터를 복사해 넘기고 수신 대기는 모듈 시작 함수에서 처리합니다.
    def receive(name, payload):
        if name == topic and not inbox.full():
            inbox.put_nowait(payload)

    def start():
        # Discard the previous sample before each restart.
        # 재시작할 때 이전 수신값을 비운 뒤 구독하고 새 값을 발행합니다.
        if not inbox.empty():
            inbox.get_nowait()
        client.connect()
        client.subscribe("equipment/demo/+/speed")
        client.publish(topic, "12.5")
        try:
            speed = float(inbox.get(timeout=5))
        except queue.Empty:
            raise RuntimeError("Receive timed out")
        if speed != 12.5:
            raise RuntimeError("Unexpected speed")
        print("{} = {} mm/s".format(topic, speed), flush=True)

    client = Client(client_id, args.port, receive)
    try:
        client.run_module(start, args.once)
    finally:
        client.close()


if __name__ == "__main__":
    main()
