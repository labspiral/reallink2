import ctypes as ct
from pathlib import Path


REQUEST = ct.CFUNCTYPE(None, ct.c_char_p, ct.c_void_p, ct.c_int, ct.c_char_p, ct.c_void_p, ct.c_void_p)


class Handlers(ct.Structure):
    _fields_ = [("connected", ct.c_void_p), ("disconnected", ct.c_void_p), ("message", ct.c_void_p),
                ("request", REQUEST), ("context", ct.c_void_p), ("message_with_retain", ct.c_void_p)]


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
    dll.rl2_mqtt_set_handlers.argtypes = [handle, ct.POINTER(Handlers)]
    dll.rl2_log.argtypes = [number, number, text]
    dll.rl2_module_run_callback.argtypes = [ct.POINTER(ModuleInfo), ACTION, handle, handle]
    dll.rl2_mqtt_disconnect.argtypes = [handle]
    dll.rl2_mqtt_is_connected.argtypes = [handle]
    dll.rl2_mqtt_connect.argtypes = [handle]
    dll.rl2_mqtt_subscribe.argtypes = [handle, text, number, number]
    dll.rl2_mqtt_publish_json.argtypes = [handle, text, text, number, number]
    dll.rl2_mqtt_try_read.argtypes = [handle, text, number, ct.POINTER(ct.c_double)]
    dll.rl2_mqtt_request_json.argtypes = [handle, text, text, text, number, number, number, ct.POINTER(number)]
    dll.rl2_mqtt_request_json.restype = handle
    dll.rl2_mqtt_reply_json.argtypes = [handle, text, text, handle, number, number]
    dll.rl2_mqtt_destroy.argtypes = [handle]
    dll.rl2_mqtt_destroy.restype = None
    return dll
