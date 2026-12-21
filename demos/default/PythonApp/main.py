"""Read the conveyor speed echoed by the broker. / 컨베이어 속도를 발행하고 수신값을 확인합니다."""
import ctypes as ct
import time
import reallink as rl

api = rl.load_client()
topic = b"equipment/demo/PythonApp/speed"


@rl.REQUEST
def reply(name, data, size, response_topic, ticket, client):
    # Use the request's ticket while this callback is running.
    # 요청 콜백 안에서 수신한 티켓으로 회신합니다.
    if name == b"PythonApp/request":
        api.rl2_mqtt_reply_json(client, response_topic, b'{"from":"PythonApp","online":true}', ticket, 1, 0)


def start(client):
    if not api.rl2_mqtt_connect(client):
        return 0
    deadline = time.monotonic() + 5
    while not api.rl2_mqtt_is_connected(client):
        if time.monotonic() >= deadline:
            return 0
        time.sleep(0.01)

    # NoLocal = 0 lets us see our own publication through the broker.
    # 마지막 인자 0은 자신이 발행한 값도 브로커를 통해 수신한다는 뜻입니다.
    if not api.rl2_mqtt_subscribe(client, topic, 1, 0):
        return 0
    if not api.rl2_mqtt_subscribe(client, b"PythonApp/request", 1, 0):
        return 0
    if not api.rl2_mqtt_publish_json(client, topic, b"12.5", 1, 0):
        return 0

    speed = ct.c_double()
    deadline = time.monotonic() + 5
    while not api.rl2_mqtt_try_read(client, topic, 5000, ct.byref(speed)):
        if time.monotonic() >= deadline:
            return 0
        time.sleep(0.01)
    print("{} = {} mm/s".format(topic.decode(), speed.value), flush=True)
    api.rl2_log(2, 101, b"Conveyor speed received")

    # Optional one-shot query. No service response is needed to monitor speed.
    # 서비스가 없어도 속도 감시는 계속됩니다. 이 조회는 최대 300 ms 기다립니다.
    size = ct.c_int()
    answer = api.rl2_mqtt_request_json(client, b"serviceApp/request", b'{"operation":"GetStatus"}',
                                       None, 300, 1, 0, ct.byref(size))
    if answer:
        print(ct.string_at(answer, size.value).decode(), flush=True)
    return 1


@rl.ACTION
def on_module(action, client):
    try:
        if action == rl.START:
            return start(client)
        if action == rl.STOP:
            return api.rl2_mqtt_disconnect(client)
        if action == rl.CONNECTED_STATE:
            return api.rl2_mqtt_is_connected(client)
        return 1
    except Exception as error:
        api.rl2_log(4, 102, str(error).encode())
        return 0


def main():
    config = rl.ModuleConfig(b"PythonApp", b"127.0.0.1", 1883, 0, b"reallink2", 1)
    info = rl.ModuleInfo(b"default", None, None, b"Monitor conveyor speed in mm/s.", config.client_id)
    client = api.rl2_module_create(ct.byref(config))
    if not client:
        raise RuntimeError("Cannot create PythonApp")
    try:
        handlers = rl.Handlers(request=reply, context=client)
        if not api.rl2_mqtt_set_handlers(client, ct.byref(handlers)):
            raise RuntimeError("Cannot install handlers")
        if not api.rl2_module_run_callback(ct.byref(info), on_module, client, None):
            raise RuntimeError("Module host failed")
    finally:
        api.rl2_mqtt_destroy(client)


if __name__ == "__main__":
    main()
