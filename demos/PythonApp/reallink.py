import ctypes as ct
from pathlib import Path
import threading
import sys


CONNECTED = ct.CFUNCTYPE(None, ct.c_void_p)
MESSAGE = ct.CFUNCTYPE(None, ct.c_char_p, ct.c_void_p, ct.c_int, ct.c_void_p)


# Match rl2_module_info and rl2_module_action in reallink2_c.h.
# C 헤더와 같은 순서로 모듈 정보를 전달하고 동작 코드를 받습니다.
class ModuleInfo(ct.Structure):
    _fields_ = [(field, ct.c_char_p) for field in ("project", "reserved1", "reserved2", "description", "client_id")]


INITIALIZE, START, STOP, RESET, CONNECTED_STATE, RELEASE = range(6)
ACTION = ct.CFUNCTYPE(ct.c_int, ct.c_int, ct.c_void_p)


class ModuleConfig(ct.Structure):
    _fields_ = [("client_id", ct.c_char_p), ("ip_address", ct.c_char_p),
                ("port_no", ct.c_int), ("is_use_shared_memory", ct.c_int),
                ("shared_memory_name", ct.c_char_p), ("is_auto_reconnect", ct.c_int)]


def load_client():
    # Match the Python process, including when running 32-bit Python on x64 Windows.
    # Windows가 64비트여도 Python 프로세스의 비트 수에 맞는 DLL을 사용합니다.
    platform, suffix = ("x64", "") if ct.sizeof(ct.c_void_p) == 8 else ("Win32", "32")
    source = Path(__file__).resolve()
    library = source.with_name(f"SpiralLab.RealLink2.CApi{suffix}.dll")
    if not library.is_file():
        library = source.parents[2] / "SpiralLab.RealLink2.CApi" / "lib" / platform / library.name
    dll = ct.CDLL(str(library))
    handle, text, number = ct.c_void_p, ct.c_char_p, ct.c_int
    dll.rl2_module_create.argtypes = [ct.POINTER(ModuleConfig)]
    dll.rl2_module_create.restype = handle
    dll.rl2_mqtt_set_callbacks.argtypes = [handle, CONNECTED, MESSAGE, handle]
    dll.rl2_log.argtypes = [number, number, text]
    dll.rl2_module_run_callback.argtypes = [ct.POINTER(ModuleInfo), ACTION, handle, handle]
    dll.rl2_mqtt_disconnect.argtypes = [handle]
    dll.rl2_mqtt_is_connected.argtypes = [handle]
    dll.rl2_mqtt_connect.argtypes = [handle]
    dll.rl2_mqtt_subscribe.argtypes = [handle, text, number, number]
    dll.rl2_mqtt_publish.argtypes = [handle, text, handle, number, number, number]
    dll.rl2_mqtt_destroy.argtypes = [handle]
    dll.rl2_mqtt_destroy.restype = None
    return dll


class Client:
    """Minimal wrapper for this console demo. / 콘솔 데모에 필요한 DLL 함수만 감쌉니다."""

    def __init__(self, client_id, port, on_message):
        self.api = load_client()
        self.client_id = client_id.encode()
        self.ready = threading.Event()
        self.on_message = on_message
        # Keep the callbacks alive until close returns.
        # DLL의 작업 스레드가 종료될 때까지 콜백을 유지합니다.
        self.connected_callback = CONNECTED(self._connected)
        self.message_callback = MESSAGE(self._received)
        config = ModuleConfig(client_id=self.client_id, port_no=port, is_auto_reconnect=1)
        # config.is_use_shared_memory = 1
        self.handle = self.api.rl2_module_create(ct.byref(config))
        if not self.handle:
            raise RuntimeError("Cannot create client")

        if not self.api.rl2_mqtt_set_callbacks(self.handle, self.connected_callback, self.message_callback, None):
            self.close()
            raise RuntimeError("Cannot register callbacks")

    def _connected(self, context):
        self.ready.set()

    def _received(self, topic, data, size, context):
        self.on_message(topic.decode(), ct.string_at(data, size))

    def connect(self):
        self.ready.clear()
        if not self.api.rl2_mqtt_connect(self.handle) or not self.ready.wait(5):
            raise RuntimeError("Connect failed")
        self.api.rl2_log(2, 101, b"Python client connected")

    def subscribe(self, topic_filter):
        if not self.api.rl2_mqtt_subscribe(self.handle, topic_filter.encode(), 1, 0):
            raise RuntimeError("Subscribe failed")
        self.api.rl2_log(2, 102, b"Speed subscription registered")

    def publish(self, topic, text):
        data = text.encode()
        if not self.api.rl2_mqtt_publish(self.handle, topic.encode(), data, len(data), 1, 0):
            self.api.rl2_log(3, 104, b"Speed publish failed")
            raise RuntimeError("Publish failed")

    def close(self):
        if self.handle:
            self.api.rl2_mqtt_destroy(self.handle)
            self.handle = None

    def run_module(self, start, once):
        """The DLL owns the command loop. Keep all callbacks alive until it returns."""
        kernel = ct.WinDLL("kernel32")
        kernel.CreateEventW.restype = ct.c_void_p
        stop = ct.c_void_p(kernel.CreateEventW(None, True, False, None))
        if not stop:
            raise ct.WinError()
        info = ModuleInfo(b"default", None, None, b"Read a speed sample", self.client_id)
        errors = []

        # Ctrl+C requests a clean stop even while the main thread waits in the DLL.
        # 메인 스레드가 DLL에서 대기 중일 때도 Ctrl+C로 정상 종료를 요청합니다.
        @ct.WINFUNCTYPE(ct.c_int, ct.c_ulong)
        def cancel(reason):
            return kernel.SetEvent(stop) if reason in (0, 1) else 0

        @ACTION
        def dispatch(action, context):
            try:
                if action == START:
                    start()
                elif action == STOP:
                    return self.api.rl2_mqtt_disconnect(self.handle)
                elif action == CONNECTED_STATE:
                    return self.api.rl2_mqtt_is_connected(self.handle)
                return 1
            except Exception as error:
                # Never let an exception cross a C callback boundary.
                # Python 예외를 DLL 밖으로 전달하지 않고 실패 상태를 반환합니다.
                if once:
                    errors.append(str(error))
                print(error, file=sys.stderr)
                return 0
            finally:
                if once and action == START:
                    kernel.SetEvent(stop)

        kernel.SetConsoleCtrlHandler(cancel, True)
        try:
            if not self.api.rl2_module_run_callback(ct.byref(info), dispatch, None, stop):
                raise RuntimeError("Module host failed")
            if once and errors:
                raise RuntimeError(errors[0])
        finally:
            kernel.SetConsoleCtrlHandler(cancel, False)
            kernel.CloseHandle(stop)
