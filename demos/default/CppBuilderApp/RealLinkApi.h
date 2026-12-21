#ifndef RealLinkApiH
#define RealLinkApiH

#include <windows.h>
#include "..\..\..\SpiralLab.RealLink2.CApi\include\reallink2_c.h"

// Use the C calling convention on both platforms. No MSVC import library is needed.
// 두 플랫폼에서 C 호출 규약으로 함수를 불러옵니다. MSVC용 LIB는 필요 없습니다.
struct RealLinkApi
{
    int (__cdecl *log)(rl2_log_level, int, const char *);
    rl2_mqtt_client *(__cdecl *create)(const rl2_config *);
    void (__cdecl *destroy)(rl2_mqtt_client *);
    int (__cdecl *set_handlers)(rl2_mqtt_client *, const rl2_mqtt_callbacks *);
    int (__cdecl *connect)(rl2_mqtt_client *);
    int (__cdecl *is_connected)(rl2_mqtt_client *);
    int (__cdecl *subscribe)(rl2_mqtt_client *, const char *, int, int);
    int (__cdecl *disconnect)(rl2_mqtt_client *);
    int (__cdecl *publish_json)(rl2_mqtt_client *, const char *, const char *, int, int);
    const char *(__cdecl *request_json)(rl2_mqtt_client *, const char *, const char *, const char *, int, int, int, int *);
    int (__cdecl *reply_json)(rl2_mqtt_client *, const char *, const char *, void *, int, int);
    int (__cdecl *try_read)(rl2_mqtt_client *, const char *, int, double *);
    int (__cdecl *json_encode)(const void *, size_t, const rl2_json_field *, size_t, char *, size_t);
    int (__cdecl *json_decode)(void *, size_t, const rl2_json_field *, size_t, const void *, int);

    bool load(HMODULE dll)
    {
        return dll != NULL &&
            bind(dll, "rl2_log", log) &&
            bind(dll, "rl2_mqtt_create", create) &&
            bind(dll, "rl2_mqtt_destroy", destroy) &&
            bind(dll, "rl2_mqtt_set_handlers", set_handlers) &&
            bind(dll, "rl2_mqtt_connect", connect) &&
            bind(dll, "rl2_mqtt_is_connected", is_connected) &&
            bind(dll, "rl2_mqtt_subscribe", subscribe) &&
            bind(dll, "rl2_mqtt_disconnect", disconnect) &&
            bind(dll, "rl2_mqtt_publish_json", publish_json) &&
            bind(dll, "rl2_mqtt_request_json", request_json) &&
            bind(dll, "rl2_mqtt_reply_json", reply_json) &&
            bind(dll, "rl2_mqtt_try_read", try_read) &&
            bind(dll, "rl2_mqtt_json_encode", json_encode) &&
            bind(dll, "rl2_mqtt_json_decode", json_decode);
    }

private:
    template<class T>
    static bool bind(HMODULE dll, const char *name, T &function)
    {
        function = reinterpret_cast<T>(GetProcAddress(dll, name));
        return function != NULL;
    }
};
#endif
