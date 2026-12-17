#pragma once

#include <stddef.h>

#ifdef REALLINK2CPP_LIB_EXPORTS
#define RL2_API __declspec(dllexport)
#else
#define RL2_API __declspec(dllimport)
#endif

#ifdef __cplusplus
extern "C" {
#endif

#pragma pack(push, 8)

/// <summary>
/// <para>Opaque client handle. Pass strings in UTF-8 and lengths in bytes.</para>
/// <para>클라이언트 핸들입니다. 문자열은 UTF-8, 길이는 바이트 단위로 전달하세요.</para>
/// </summary>
typedef struct rl2_mqtt_client rl2_mqtt_client;

/// <summary>
/// <para>Match each field to its C storage type. BOOL accepts a one-byte bool or a four-byte 0/1. STRING is an inline UTF-8 char array, never a pointer.</para>
/// <para>C 멤버와 같은 형식을 고르세요. BOOL은 1바이트 bool 또는 4바이트 0/1, STRING은 포인터가 아닌 구조체 안의 UTF-8 char 배열입니다.</para>
/// </summary>
typedef enum rl2_json_type {
    RL2_JSON_BOOL, RL2_JSON_INT32, RL2_JSON_UINT32, RL2_JSON_INT64, RL2_JSON_UINT64,
    RL2_JSON_FLOAT, RL2_JSON_DOUBLE, RL2_JSON_STRING
} rl2_json_type;

/// <summary>
/// <para>Describe one required property with RL2_JSON_FIELD. Use the same mapping for sending and receiving.</para>
/// <para>RL2_JSON_FIELD로 필수 속성 하나를 지정하세요. 같은 매핑을 송신과 수신에 모두 씁니다.</para>
/// </summary>
typedef struct rl2_json_field {
    /// <summary><para>Case-sensitive UTF-8 key.</para><para>대소문자를 구분하는 UTF-8 키입니다.</para></summary>
    const char *key;
    /// <summary><para>Member type.</para><para>멤버의 형식입니다.</para></summary>
    rl2_json_type type;
    /// <summary><para>Member offset in bytes.</para><para>구조체 시작점에서 멤버까지의 바이트 수입니다.</para></summary>
    size_t offset;
    /// <summary><para>Member size, including room for the final NUL in strings.</para><para>문자열의 마지막 널을 포함한 멤버 크기입니다.</para></summary>
    size_t size;
} rl2_json_field;

// Use a standard-layout C++ object or a C struct with inline scalar and char array fields.
// C 구조체 또는 표준 레이아웃 C++ 객체의 숫자, 불리언, 고정 char 배열을 매핑합니다.
#define RL2_JSON_FIELD(record, member, kind) \
    { #member, kind, offsetof(record, member), sizeof(((record *)0)->member) }
// Pass the object and the actual mapping array, not pointers to them.
// 객체와 매핑 배열 자체를 넘기세요. 포인터를 넘기면 크기가 달라집니다.
#define RL2_JSON_OBJECT(value, fields) \
    &(value), sizeof(value), (fields), sizeof(fields) / sizeof((fields)[0])

/// <summary>
/// <para>Convert a flat record to UTF-8 JSON synchronously, outside the control loop. Returns bytes excluding NUL, or 0 on failure. Pass NULL and 0 to measure. You own the buffer and need one extra byte for NUL.</para>
/// <para>제어 루프 밖에서 구조체를 UTF-8 JSON으로 동기 변환합니다. 성공하면 널을 제외한 바이트 수, 실패하면 0을 반환합니다. NULL과 0으로 길이를 구한 뒤 널 한 바이트를 더해 직접 버퍼를 준비하세요.</para>
/// <example>
/// <code>
/// typedef struct { char station[16]; int ok; } result;
/// const rl2_json_field fields[] = {
///     RL2_JSON_FIELD(result, station, RL2_JSON_STRING),
///     RL2_JSON_FIELD(result, ok, RL2_JSON_BOOL)
/// };
/// result sample = { "A", 1 };
/// char json[128];
/// int n = rl2_mqtt_json_encode(RL2_JSON_OBJECT(sample, fields), json, sizeof(json));
/// if (n) rl2_mqtt_publish_json(client, "demo/result", json, 1, 0);
/// </code>
/// </example>
/// </summary>
RL2_API int __cdecl rl2_mqtt_json_encode(const void *object, size_t object_size,
    const rl2_json_field *fields, size_t count, char *json, size_t capacity);

/// <summary>
/// <para>Read exactly bytes from a received UTF-8 object, without a final NUL. All mapped keys are required. Extra keys are ignored. Returns 1 on success or 0 without changing the object on invalid input, range or size. No network access.</para>
/// <para>수신한 UTF-8 객체에서 끝의 널을 제외하고 bytes만큼 읽습니다. 등록한 키는 모두 필요하고 나머지는 무시합니다. 성공은 1입니다. 형식, 범위 또는 길이가 맞지 않으면 기존 값을 유지하고 0을 반환합니다. 통신 없이 동기 처리합니다.</para>
/// <example>
/// <code>
/// result received = { 0 };
/// if (rl2_mqtt_json_decode(RL2_JSON_OBJECT(received, fields), data, bytes))
///     printf("%s %d", received.station, received.ok);
/// </code>
/// </example>
/// </summary>
RL2_API int __cdecl rl2_mqtt_json_decode(void *object, size_t object_size,
    const rl2_json_field *fields, size_t count, const void *payload, int bytes);

/// <summary>
/// <para>Pretty-print exactly bytes of UTF-8 JSON with two-space indentation. No MQTT or log output. Returns bytes excluding NUL. Pass NULL and 0 to measure. Invalid input or insufficient space returns 0 and leaves the output unchanged.</para>
/// <para>수신한 UTF-8 JSON을 bytes만큼 읽어 두 칸씩 들여씁니다. 통신과 로그 출력은 하지 않습니다. 널을 제외한 바이트 수를 반환하며 NULL과 0으로 길이를 구할 수 있습니다. 입력 오류나 공간 부족 시 출력 버퍼를 유지하고 0을 반환합니다.</para>
/// <example>
/// <code>
/// char view[512];
/// if (rl2_mqtt_json_dump(data, bytes, view, sizeof(view))) puts(view);
/// </code>
/// </example>
/// </summary>
RL2_API int __cdecl rl2_mqtt_json_dump(const void *payload, int bytes, char *output, size_t capacity);

/// <summary>
/// <para>Runs on the MQTT worker when the connection is ready.</para>
/// <para>연결이 준비되면 MQTT 작업 스레드에서 호출합니다.</para>
/// </summary>
typedef void (__cdecl *rl2_mqtt_connected_fn)(void *context);
/// <summary>
/// <para>Use the supplied byte count. Even JSON may have no final NUL. Copy the topic and payload before returning if you need them later.</para>
/// <para>JSON도 끝에 널 문자가 없을 수 있습니다. bytes만큼만 읽고, 나중에 쓸 토픽과 데이터는 콜백 안에서 복사하세요.</para>
/// </summary>
typedef void (__cdecl *rl2_mqtt_message_fn)(const char *topic, const void *payload, int bytes, void *context);

/// <summary>
/// <para>Use rl2_mqtt_reply_json for a JSON answer or rl2_mqtt_reply for raw bytes. Reuse the received response_topic and ticket before returning.</para>
/// <para>JSON은 rl2_mqtt_reply_json, 원본 바이트는 rl2_mqtt_reply로 답하세요. 콜백이 끝나기 전에 전달받은 response_topic과 ticket을 그대로 씁니다.</para>
/// </summary>
typedef void (__cdecl *rl2_mqtt_request_fn)(const char *topic, const void *payload, int bytes,
    const char *response_topic, void *ticket, void *context);
/// <summary>
/// <para>Receives the Retain flag together with the borrowed topic and payload.</para>
/// <para>토픽과 페이로드에 더해 Retain 플래그를 받습니다. 포인터는 콜백 안에서만 유효합니다.</para>
/// </summary>
typedef void (__cdecl *rl2_mqtt_retained_fn)(const char *topic, const void *payload, int bytes, int retained, void *context);

/// <summary>
/// <para>Initialize to zero. Choose message or message_with_retain. Pointers are borrowed during callbacks.</para>
/// <para>0으로 초기화하고 두 메시지 콜백 중 하나를 지정합니다. 수신 포인터는 콜백 안에서만 유효합니다.</para>
/// </summary>
typedef struct rl2_mqtt_callbacks {
    rl2_mqtt_connected_fn connected;
    rl2_mqtt_connected_fn disconnected;
    rl2_mqtt_message_fn message;
    rl2_mqtt_request_fn request;
    void *context;
    rl2_mqtt_retained_fn message_with_retain;
} rl2_mqtt_callbacks;

/// <summary>
/// <para>One local subscription. Copy the filter before the next snapshot on this thread.</para>
/// <para>로컬 구독 한 건입니다. 같은 스레드의 다음 조회 전에 필터 문자열을 복사하세요.</para>
/// </summary>
typedef struct rl2_mqtt_subscription {
    const char *topic;
    int qos;
    int is_no_local;
} rl2_mqtt_subscription;

/// <summary>
/// <para>Input and output names must be distinct exact topics. Positive intervals are in milliseconds.</para>
/// <para>입출력에는 중복 없는 정확한 토픽 이름을 사용합니다. 시간은 양의 밀리초 단위입니다.</para>
/// </summary>
typedef struct rl2_module_sampled_config {
    /// <summary>
    /// <para>Connect automatically subscribes to these exact input topics. Use NULL for no inputs.</para>
    /// <para>연결할 때 자동 구독할 입력 토픽 배열입니다. 입력이 없으면 NULL을 사용하세요.</para>
    /// </summary>
    const char *const *read_topics;
    /// <summary>
    /// <para>Number of entries in read_topics. Use zero for NULL.</para>
    /// <para>read_topics 배열의 원소 개수입니다. NULL이면 0을 사용하세요.</para>
    /// </summary>
    int read_topic_count;
    /// <summary>
    /// <para>Local output topics. Inputs and outputs can have different counts.</para>
    /// <para>로컬 출력 토픽 배열입니다. 입력과 출력 개수는 달라도 됩니다.</para>
    /// </summary>
    const char *const *write_topics;
    /// <summary>
    /// <para>Number of entries in write_topics. Use zero for NULL.</para>
    /// <para>write_topics 배열의 원소 개수입니다. NULL이면 0을 사용하세요.</para>
    /// </summary>
    int write_topic_count;
    /// <summary>
    /// <para>
    /// Wait between background checks for new output samples, in ms (at least 1).
    /// With checks at 0 and 10 ms, a write at 8 ms is eligible at 10 ms. A write at 9 ms replaces it.
    /// After a successful publish, the worker waits for a new write. Actual delivery time varies.
    /// </para>
    /// <para>
    /// MQTT 작업자가 새 출력 샘플을 확인하는 사이의 대기 시간입니다. 1ms 이상을 지정하세요.
    /// 0ms와 10ms에 확인한다면 8ms에 쓴 값은 10ms에 발행 대상입니다. 9ms에 다시 쓰면 새 값만 보냅니다.
    /// 발행 성공 후 새로 쓰지 않으면 반복 전송하지 않습니다. 제어 주기와 별개이며 실제 전송 간격은 달라질 수 있습니다.
    /// </para>
    /// <example>
    /// <code>
    /// samples.publish_interval_ms = 10;
    /// </code>
    /// </example>
    /// </summary>
    int publish_interval_ms;
    /// <summary>
    /// <para>
    /// Maximum age in ms (at least 1) from the latest local write to the worker's check.
    /// At 150 ms, a sample first checked after 160 ms is skipped until a fresh write.
    /// Allow time for the check interval and scheduling delays. This limit cannot recall a sent message.
    /// </para>
    /// <para>
    /// 마지막 로컬 쓰기부터 작업자가 발행 여부를 판단할 때까지 허용할 시간입니다. 1ms 이상을 지정하세요.
    /// 150ms로 설정하면 쓴 뒤 160ms에 확인한 값은 건너뛰고 새 쓰기를 기다립니다.
    /// 확인 간격과 실행 지연을 고려해 정하세요. 이미 전송한 메시지에는 적용되지 않으며 입력 유효 시간은 rl2_mqtt_try_read에서 지정합니다.
    /// </para>
    /// <example>
    /// <code>
    /// samples.max_output_age_ms = 150;
    /// </code>
    /// </example>
    /// </summary>
    int max_output_age_ms;
    /// <summary>
    /// <para>Optional exact topics for direct MQTT publishing outside the loop. Must not overlap write_topics.</para>
    /// <para>루프 밖에서 MQTT로 직접 발행할 토픽입니다. 생략할 수 있으며 write_topics와 중복될 수 없습니다.</para>
    /// </summary>
    const char *const *direct_publish_topics;
    /// <summary>
    /// <para>Number of direct_publish_topics entries. Zero disables direct publishing, not request or reply.</para>
    /// <para>직접 발행할 토픽 개수입니다. 0이면 직접 발행을 끕니다. 요청과 응답은 별개입니다.</para>
    /// </summary>
    int direct_publish_topic_count;
} rl2_module_sampled_config;

/// <summary>
/// <para>Severity values match Microsoft.Extensions.Logging.LogLevel.</para>
/// <para>.NET 로그 수준과 같은 순서입니다.</para>
/// </summary>
typedef enum rl2_log_level {
    RL2_LOG_TRACE, RL2_LOG_DEBUG, RL2_LOG_INFORMATION, RL2_LOG_WARNING, RL2_LOG_ERROR, RL2_LOG_CRITICAL
} rl2_log_level;

/// <summary>
/// <para>Receive borrowed UTF-8 text on the calling thread. Copy it before returning.</para>
/// <para>호출 스레드에서 UTF-8 문자열을 받습니다. 보관하려면 반환 전에 복사하세요.</para>
/// </summary>
typedef void (__cdecl *rl2_log_fn)(rl2_log_level level, int event_id, const char *message, void *context);

/// <summary>
/// <para>Register a local sink before starting the module. Unregister after all logging threads stop.</para>
/// <para>시작 전에 로컬 기록 함수를 지정합니다. 로그를 호출하는 모든 스레드가 끝나면 해제하세요.</para>
/// <example>
/// <code>
/// rl2_module_set_log_callback(on_log, NULL);
/// rl2_module_set_log_callback(NULL, NULL);
/// </code>
/// </example>
/// </summary>
RL2_API void __cdecl rl2_module_set_log_callback(rl2_log_fn callback, void *context);

/// <summary>
/// <para>
/// Submit UTF-8 text to the local sink and the running module's asynchronous Launcher queue.
/// Returns zero for invalid input or queue overflow. No MQTT connection is needed.
/// </para>
/// <para>
/// UTF-8 메시지를 로컬 기록 함수와 실행 중인 모듈의 런처 대기열에 전달합니다.
/// 입력 오류나 대기열 초과 시 0을 반환합니다. MQTT 연결은 필요하지 않습니다.
/// </para>
/// <example>
/// <code>
/// rl2_log(RL2_LOG_INFORMATION, 100, "Module ready");
/// </code>
/// </example>
/// </summary>
RL2_API int __cdecl rl2_log(rl2_log_level level, int event_id, const char *message);

/// <summary>
/// <para>Launcher ID used automatically for MQTT, control and logs. Returns an SDK-owned UTF-8 string, or NULL when standalone.</para>
/// <para>런처가 MQTT와 모듈 제어, 로그에 자동 적용하는 ID입니다. SDK가 소유하는 UTF-8 문자열이며 직접 실행하면 NULL입니다.</para>
/// <example>
/// <code>
/// const char *id = rl2_module_get_launcher_id();
/// if (id) rl2_log(RL2_LOG_INFORMATION, 101, id);
/// </code>
/// </example>
/// </summary>
RL2_API const char *__cdecl rl2_module_get_launcher_id(void);

/// <summary>
/// <para>
/// Initialize to zero, then set client_id for standalone use. Launcher supplies its ID automatically. TCP defaults to 127.0.0.1 and port 1883.
/// Set is_use_shared_memory to 1 for local Windows shared memory (default name reallink2).
/// </para>
/// <para>
/// 0으로 초기화한 뒤 직접 실행할 때 쓸 client_id를 지정하세요. 런처로 실행하면 등록한 ID가 적용됩니다.
/// 기본 TCP 주소는 127.0.0.1이고 포트는 1883입니다.
/// Windows 공유메모리로 연결하려면 is_use_shared_memory를 1로 지정하세요.
/// 기본 이름은 reallink2입니다.
/// </para>
/// <example>
/// <code>
/// rl2_config config = {0};
/// config.client_id = "vision-01";
/// config.is_use_shared_memory = 1;
/// </code>
/// </example>
/// </summary>
typedef struct rl2_config {
    const char *client_id;
    const char *ip_address;
    int port_no;
    int is_use_shared_memory;
    const char *shared_memory_name;
    int is_auto_reconnect;
} rl2_config;

/// <summary>
/// <para>Choose one creator. This one provides MQTT only. Strings only need to survive this call. NULL indicates failure.</para>
/// <para>생성 함수 하나만 선택하세요. 이 함수는 일반 앱용 MQTT 클라이언트를 만듭니다. 문자열은 함수가 반환될 때까지 유지하세요. 실패하면 NULL입니다.</para>
/// <example>
/// <code>
/// rl2_config config = {0};
/// config.client_id = "vision";
/// config.is_auto_reconnect = 1;
/// rl2_mqtt_client *client = rl2_mqtt_create(&amp;config);
/// </code>
/// </example>
/// </summary>
RL2_API rl2_mqtt_client *__cdecl rl2_mqtt_create(const rl2_config *config);

/// <summary>
/// <para>
/// Create a control module with all MQTT features of rl2_mqtt_create. Do not create a second client.
/// Use this handle for rl2_mqtt_* operations and pass it as the context to rl2_module_host_run.
/// For periodic samples use rl2_module_sampled_create instead. Both return NULL on failure.
/// </para>
/// <para>
/// rl2_mqtt_create의 MQTT 기능을 모두 포함한 제어 모듈을 만듭니다. 별도 MQTT 클라이언트를 만들 필요가 없습니다.
/// 같은 핸들로 rl2_mqtt_*를 호출하고 rl2_module_host_run의 콜백 컨텍스트로 전달하세요.
/// 주기 모듈은 rl2_module_sampled_create로 생성합니다. 실패하면 둘 다 NULL을 반환합니다.
/// </para>
/// <example>
/// <code>
/// rl2_mqtt_client *client = rl2_module_create(&amp;config);
/// if (!client) return 1;
/// /* Pass the client in the module callback context. */
/// rl2_mqtt_destroy(client);
/// </code>
/// </example>
/// </summary>
RL2_API rl2_mqtt_client *__cdecl rl2_module_create(const rl2_config *config);

/// <summary>
/// <para>Create one control module with the MQTT features of rl2_mqtt_create and local sampling. Do not call another creator.
/// Install the callbacks before connecting. Configuration is copied. Returns NULL on failure.</para>
/// <para>rl2_mqtt_create의 MQTT 기능과 로컬 샘플 처리를 포함한 제어 모듈을 만듭니다. 생성 함수는 하나만 호출하세요.
/// 연결 전에 콜백을 설정하세요. 설정은 복사되며 실패 시 NULL을 반환합니다.</para>
/// <example>
/// <code>
/// const char *inputs[] = { "stage/x", "stage/y" };
/// const char *outputs[] = { "stage/speed" };
/// rl2_module_sampled_config samples = { 0 };
/// samples.read_topics = inputs;
/// samples.read_topic_count = 2;
/// samples.write_topics = outputs;
/// samples.write_topic_count = 1;
/// samples.publish_interval_ms = 10;
/// samples.max_output_age_ms = 150;
/// rl2_mqtt_client *client = rl2_module_sampled_create(&amp;config, &amp;samples);
/// </code>
/// </example>
/// </summary>
RL2_API rl2_mqtt_client *__cdecl rl2_module_sampled_create(const rl2_config *config, const rl2_module_sampled_config *samples);

/// <summary>
/// <para>
/// Register before connecting. MQTT callbacks run asynchronously.
/// Copy borrowed UTF-8 topic and payload bytes before returning if you need to keep them.
/// </para>
/// <para>
/// 연결 전에 등록하세요. MQTT 콜백은 비동기로 실행됩니다.
/// UTF-8 토픽이나 페이로드를 보관하려면 콜백에서 반환하기 전에 복사하세요.
/// </para>
/// <example>
/// <code>
/// int registered = rl2_mqtt_set_callbacks(client, on_connected, on_message, context);
/// </code>
/// </example>
/// </summary>
RL2_API int __cdecl rl2_mqtt_set_callbacks(rl2_mqtt_client *client, rl2_mqtt_connected_fn connected,
    rl2_mqtt_message_fn message, void *context);

/// <summary>
/// <para>
/// Returns 1 if started, 0 on failure. MQTT approval is asynchronous.
/// Wait for the connection callback before publishing.
/// </para>
/// <para>시작하면 1, 실패하면 0을 반환합니다. MQTT 승인은 비동기이므로 연결 콜백을 확인한 뒤 발행하세요.</para>
/// <example>
/// <code>
/// int started = rl2_mqtt_connect(client);
/// </code>
/// </example>
/// </summary>
RL2_API int __cdecl rl2_mqtt_connect(rl2_mqtt_client *client);

/// <summary>
/// <para>Read the current MQTT state without waiting for a connection.</para>
/// <para>연결을 기다리지 않고 현재 MQTT 상태를 확인합니다.</para>
/// <example>
/// <code>
/// int online = rl2_mqtt_is_connected(client);
/// </code>
/// </example>
/// </summary>
RL2_API int __cdecl rl2_mqtt_is_connected(rl2_mqtt_client *client);
/// <summary>
/// <para>Request asynchronous disconnection outside callbacks. This also stops automatic retries.</para>
/// <para>콜백 밖에서 비동기로 연결 해제를 요청합니다. 자동 재시도도 중단됩니다.</para>
/// <example>
/// <code>
/// int accepted = rl2_mqtt_disconnect(client);
/// </code>
/// </example>
/// </summary>
RL2_API int __cdecl rl2_mqtt_disconnect(rl2_mqtt_client *client);

/// <summary>
/// <para>
/// Asynchronous. A return value of 1 means queued before SUBACK.
/// Use QoS 0, 1 or 2 and no_local=0 to receive your own messages.
/// </para>
/// <para>
/// 비동기로 구독합니다. 1은 승인 전 접수된 상태입니다.
/// QoS는 0, 1, 2이며 자신의 발행도 받으려면 no_local을 0으로 설정하세요.
/// </para>
/// <example>
/// <code language="text">
/// Filter ---- SUBSCRIBE ----&gt; MQTT broker
/// Client &lt;---- matching PUBLISH ---- broker
/// </code>
/// <code>
/// int queued = rl2_mqtt_subscribe(client, "vision/+/input", 1, 0);
/// </code>
/// </example>
/// </summary>
RL2_API int __cdecl rl2_mqtt_subscribe(rl2_mqtt_client *client, const char *filter, int qos, int no_local);

/// <summary>
/// <para>
/// Read a finite JSON number (1–64 bytes) from the local cache by exact topic, within max_age_ms.
/// Ordinary subscriptions cache up to 4096 numeric topics and 1 MiB of names. Connecting subscribes to read_topics.
/// These inputs use only live samples from this connection. Failure returns 0 without changing *value.
/// Subscribe to motion/x/position before publishing to motion/x/cmd. Poll the position from a UI timer.
/// Read state and result text in the message callback. The latest number can skip intermediate updates.
/// </para>
/// <para>
/// 모든 역할에서 정확한 토픽 이름으로 max_age_ms 이내의 로컬 숫자값을 읽습니다. 유한한 JSON 숫자(1~64바이트)를 사용하세요.
/// 일반 구독은 숫자 토픽 4096개, 이름 합계 1 MiB까지 보관합니다. read_topics는 연결 시 자동 구독합니다.
/// Sampled 입력은 현재 연결의 실시간 샘플만 사용합니다. 읽기 실패 시 0을 반환하고 *value를 변경하지 않습니다.
/// motion/x/position을 먼저 구독하고 motion/x/cmd에 발행하세요. 화면 타이머에서 위치를 읽고 상태와 결과 텍스트는
/// 수신 콜백에서 받습니다. 최신 숫자만 읽으면 중간값은 생략될 수 있습니다.
/// </para>
/// <example>
/// <code language="text">
/// MQTT broker ----&gt; worker ----&gt; local sample
/// Control loop ----&gt; read local value and check age
/// </code>
/// <code>
/// double value;
/// if (rl2_mqtt_try_read(client, "stage/position", 100, &amp;value)) consume(value);
/// </code>
/// </example>
/// </summary>
RL2_API int __cdecl rl2_mqtt_try_read(rl2_mqtt_client *client, const char *topic, int max_age_ms, double *value);

/// <summary>
/// <para>
/// Publish a finite double with QoS 0–2. Ordinary clients queue a JSON number for MQTT.
/// A sampled module stores write_topics locally (retain=0) and sends only direct_publish_topics directly.
/// Returns 1 on acceptance, 0 on rejection. Use only write_topics inside the loop. Intermediate values can be skipped.
/// </para>
/// <para>
/// 모든 역할에서 유한한 double을 QoS 0~2로 발행합니다. 일반 앱과 일반 모듈은 JSON 숫자로 전송을 요청합니다.
/// 주기 모듈은 write_topics에 로컬 저장하고(retain=0) direct_publish_topics만 직접 전송합니다.
/// 접수 시 1, 거부 시 0입니다. 루프에서는 write_topics만 사용하세요. 중간값은 생략될 수 있습니다.
/// </para>
/// <example>
/// <code language="text">
/// Control loop ----&gt; latest sample
/// Worker ----&gt; MQTT broker ----&gt; subscribers
/// </code>
/// <code>
/// int stored = rl2_mqtt_publish_double(client, "stage/speed", 12.5, 0, 0);
/// </code>
/// </example>
/// </summary>
RL2_API int __cdecl rl2_mqtt_publish_double(rl2_mqtt_client *client, const char *topic, double value, int qos, int retain);

/// <summary>
/// <para>
/// Send bytes as supplied. Use rl2_mqtt_publish_json to check JSON and label it as application/json.
/// Returns 1 when queued for MQTT or stored locally for write_topics. Count embedded zero bytes.
/// Only direct_publish_topics bypass sampling on a sampled module. Local outputs require a finite JSON number and retain=0. In a loop use rl2_mqtt_publish_double.
/// Variable header and payload together must fit in 268,435,455 bytes and respect the peer packet limit.
/// </para>
/// <para>
/// 바이트를 그대로 보냅니다. JSON 문법을 검사하고 application/json으로 표시하려면 rl2_mqtt_publish_json을 쓰세요.
/// 1은 일반 토픽의 MQTT 송신 접수 또는 write_topics의 로컬 저장 성공입니다. 널 바이트도 길이에 포함하세요.
/// 주기 모듈에서 직접 발행은 direct_publish_topics만 가능합니다. 로컬 출력은 유한한 JSON 숫자와 retain=0을 사용합니다. 제어 루프에서는 rl2_mqtt_publish_double을 사용하세요.
/// 가변 헤더와 페이로드의 합은 268,435,455바이트 이하여야 하며 상대의 패킷 제한도 적용됩니다.
/// </para>
/// <example>
/// <code language="text">
/// Publisher ---- PUBLISH ----&gt; MQTT broker ----&gt; subscribers
/// </code>
/// <code>
/// const char data[] = "ready";
/// int queued = rl2_mqtt_publish(client, "vision/state", data, sizeof(data) - 1, 1, 0);
/// </code>
/// </example>
/// </summary>
RL2_API int __cdecl rl2_mqtt_publish(rl2_mqtt_client *client, const char *topic, const void *payload,
    int bytes, int qos, int retain);

/// <summary>
/// <para>
/// Register asynchronous callbacks before connecting. The table is copied.
/// Keep callbacks and context alive through destroy.
/// </para>
/// <para>연결 전에 비동기 콜백을 등록합니다. 표는 복사되며 함수와 컨텍스트는 해제 완료까지 유지하세요.</para>
/// <example>
/// <code>
/// rl2_mqtt_callbacks events = {0};
/// events.request = on_request;
/// events.context = client;
/// rl2_mqtt_set_handlers(client, &amp;events);
/// </code>
/// </example>
/// </summary>
RL2_API int __cdecl rl2_mqtt_set_handlers(rl2_mqtt_client *client, const rl2_mqtt_callbacks *events);

/// <summary>
/// <para>Queue an asynchronous connection with initial QoS 0 filters excluding self-published messages.</para>
/// <para>자기 발행을 제외하는 QoS 0 초기 필터로 비동기 연결을 요청합니다.</para>
/// <example>
/// <code>
/// const char *filters[] = { "vision/+" };
/// rl2_mqtt_connect_with_topics(client, filters, 1);
/// </code>
/// </example>
/// </summary>
RL2_API int __cdecl rl2_mqtt_connect_with_topics(rl2_mqtt_client *client, const char *const *filters, int count);

/// <summary>
/// <para>Request asynchronous reconnection. Wait for the connected callback before sending.</para>
/// <para>비동기 재접속을 요청합니다. 연결 콜백을 받은 뒤 송신하세요.</para>
/// <example>
/// <code>
/// int accepted = rl2_mqtt_reconnect(client);
/// </code>
/// </example>
/// </summary>
RL2_API int __cdecl rl2_mqtt_reconnect(rl2_mqtt_client *client);

/// <summary>
/// <para>Remove a filter locally and queue asynchronous removal when online. Success does not wait for UNSUBACK.</para>
/// <para>로컬 필터를 제거하고 연결 중이면 비동기 구독 해제를 요청합니다. 서버 확인은 기다리지 않습니다.</para>
/// <example>
/// <code>
/// rl2_mqtt_unsubscribe(client, "vision/+");
/// </code>
/// </example>
/// </summary>
RL2_API int __cdecl rl2_mqtt_unsubscribe(rl2_mqtt_client *client, const char *filter);

/// <summary>
/// <para>
/// Return the local count or -1 on failure. Copy only if all entries fit.
/// Topic pointers expire at the next snapshot on this thread or thread exit.
/// </para>
/// <para>
/// 로컬 구독 수를 반환하며 실패하면 -1입니다. 전체가 들어갈 때만 복사합니다.
/// 같은 스레드의 다음 조회 또는 종료 전에 이름을 복사하세요.
/// </para>
/// <example>
/// <code>
/// rl2_mqtt_subscription items[16];
/// int count = rl2_mqtt_get_subscriptions(client, items, 16);
/// </code>
/// </example>
/// </summary>
RL2_API int __cdecl rl2_mqtt_get_subscriptions(rl2_mqtt_client *client, rl2_mqtt_subscription *items, int capacity);

/// <summary>
/// <para>
/// For a JSON request use rl2_mqtt_request_json. This function accepts raw bytes.
/// Block outside callbacks until a correlated reply, disconnect or timeout. NULL means failure.
/// Copy the bytes before the next request on this thread or thread exit. Never free the result.
/// Both response arguments are optional. Even a sampled module waits. Use a separate worker.
/// </para>
/// <para>
/// JSON 요청은 rl2_mqtt_request_json으로 보냅니다. 이 함수는 원본 바이트를 받습니다.
/// 콜백 밖에서 응답, 연결 종료 또는 시간 초과까지 대기합니다. 실패 시 NULL입니다.
/// 같은 스레드의 다음 요청이나 종료 전에 응답을 복사하고 직접 해제하지 마세요.
/// 응답 토픽과 길이 포인터는 생략 가능합니다. 주기 모듈도 대기하므로 별도 작업자에서 호출하세요.
/// </para>
/// <example>
/// <code language="text">
/// Caller ---- request ----&gt; MQTT broker ----&gt; handler
/// Caller &lt;---- correlated reply ---- MQTT broker &lt;---- handler
/// </code>
/// <code>
/// int bytes = 0;
/// const char *data = rl2_mqtt_request(client, "vision/read", "?", 1, NULL, 2000, 1, 0, &amp;bytes);
/// </code>
/// </example>
/// </summary>
RL2_API const char *__cdecl rl2_mqtt_request(rl2_mqtt_client *client, const char *topic, const void *payload,
    int bytes, const char *response_topic, int timeout_ms, int qos, int retain, int *response_bytes);

/// <summary>
/// <para>For JSON use rl2_mqtt_reply_json. Queue an asynchronous reply inside the request callback using its borrowed topic and ticket.</para>
/// <para>JSON은 rl2_mqtt_reply_json을 사용하세요. 요청 콜백 안에서 전달받은 응답 토픽과 티켓으로 비동기 회신을 요청합니다.</para>
/// <example>
/// <code language="text">
/// Handler ---- reply + correlation ----&gt; MQTT broker ----&gt; caller
/// </code>
/// <code>
/// rl2_mqtt_reply(client, response_topic, payload, bytes, ticket, 1, 0);
/// </code>
/// </example>
/// </summary>
RL2_API int __cdecl rl2_mqtt_reply(rl2_mqtt_client *client, const char *response_topic, const void *payload,
    int bytes, void *ticket, int qos, int retain);

/// <summary>
/// <para>
/// Check the JSON now and queue the send asynchronously. A return value of 1 does not confirm delivery.
/// Send one NUL-terminated UTF-8 JSON value with MQTT content type application/json.
/// Returns 1 when queued or stored locally, or 0 on invalid JSON or failure. The final NUL is not sent.
/// Use a direct_publish_topics entry on a sampled module. A write_topics entry accepts only a finite number with retain=0.
/// </para>
/// <para>
/// 문법 검사는 즉시 끝나고 발행은 비동기입니다. 1이 나와도 상대가 받았다는 뜻은 아닙니다.
/// 널로 끝나는 UTF-8 JSON 값 하나를 검사한 뒤 application/json으로 보냅니다. 마지막 널은 보내지 않습니다.
/// 송신 접수 또는 로컬 저장에 성공하면 1, JSON 형식이 잘못되거나 실패하면 0을 반환합니다.
/// 주기 모듈은 direct_publish_topics에 등록하세요. write_topics는 retain=0인 유한한 숫자만 로컬에 저장합니다.
/// </para>
/// <example>
/// <code language="text">
/// Sender ---- JSON ----&gt; MQTT broker ----&gt; subscribers
/// </code>
/// <code>
/// const char *json = "{\"station\":\"A\",\"ok\":true}";
/// if (!rl2_mqtt_publish_json(client, "demo/result", json, 1, 0))
///     puts("Check the JSON, connection and topic.");
/// </code>
/// </example>
/// </summary>
RL2_API int __cdecl rl2_mqtt_publish_json(rl2_mqtt_client *client, const char *topic, const char *json,
    int qos, int retain);

/// <summary>
/// <para>
/// For a short query, send NUL-terminated UTF-8 JSON. This blocks the calling thread. Keep it off UI threads, callbacks and control loops.
/// Publish long jobs as commands and subscribe to their state and result topics. A timeout leaves execution uncertain.
/// NULL for response_topic selects the automatic reply topic. Never free the reply.
/// Returns NULL on invalid JSON, failure or timeout. The reply can be any format. Copy response_bytes bytes before the next request on this thread.
/// </para>
/// <para>
/// 짧은 조회를 널로 끝나는 UTF-8 JSON으로 보냅니다. 호출 스레드를 차단하므로 화면 스레드, 콜백, 제어 루프 밖에서 호출하세요.
/// 긴 작업은 명령을 발행하고 상태와 결과 토픽을 구독하세요. 시간 초과만으로 실행 여부를 판단할 수 없습니다.
/// response_topic이 NULL이면 응답 토픽을 자동으로 정합니다. 받은 포인터를 직접 해제하지 마세요.
/// JSON 오류, 통신 실패, 시간 초과 시 NULL입니다. 응답 형식은 상대가 정합니다. 같은 스레드에서 다음 요청 전까지 response_bytes만큼 복사하세요.
/// </para>
/// <example>
/// <code language="text">
/// Caller ---- JSON ----&gt; MQTT broker ----&gt; handler
/// Caller &lt;---- answer ---- MQTT broker &lt;---- handler
/// </code>
/// <code>
/// int bytes = 0;
/// const char *reply = rl2_mqtt_request_json(client, "demo/check", "{\"id\":7}", NULL, 2000, 1, 0, &amp;bytes);
/// if (reply) fwrite(reply, 1, bytes, stdout);
/// else puts("No reply");
/// </code>
/// </example>
/// </summary>
RL2_API const char *__cdecl rl2_mqtt_request_json(rl2_mqtt_client *client, const char *topic, const char *json,
    const char *response_topic, int timeout_ms, int qos, int retain, int *response_bytes);

/// <summary>
/// <para>
/// Reply inside the request callback using its response_topic and ticket. Supply a NUL-terminated UTF-8 JSON value.
/// The reply is asynchronous. Do not pass a borrowed, length-delimited input as a C string.
/// Returns 1 when queued and 0 for invalid JSON, an invalid ticket or a send failure.
/// </para>
/// <para>
/// 요청 콜백 안에서 받은 response_topic과 ticket을 그대로 사용해 널로 끝나는 UTF-8 JSON을 회신합니다.
/// 회신은 비동기입니다. 길이만 주어진 수신 버퍼를 널 종료 문자열로 가정하지 마세요.
/// 송신을 접수하면 1, JSON이나 티켓에 문제가 있거나 송신이 실패하면 0입니다.
/// </para>
/// <example>
/// <code language="text">
/// Handler ---- JSON + ticket ----&gt; MQTT broker ----&gt; caller
/// </code>
/// <code>
/// if (!rl2_mqtt_reply_json(client, response_topic, "{\"ok\":true}", ticket, 1, 0))
///     puts("Reply failed");
/// </code>
/// </example>
/// </summary>
RL2_API int __cdecl rl2_mqtt_reply_json(rl2_mqtt_client *client, const char *response_topic, const char *json,
    void *ticket, int qos, int retain);

/// <summary>
/// <para>
/// Call once outside callbacks after all other calls finish.
/// Keep callbacks and their context alive until return.
/// </para>
/// <para>다른 호출이 끝나면 콜백 밖에서 한 번만 해제하세요. 반환될 때까지 콜백과 컨텍스트를 유지하세요.</para>
/// <example>
/// <code>
/// rl2_mqtt_destroy(client);
/// client = NULL;
/// </code>
/// </example>
/// </summary>
RL2_API void __cdecl rl2_mqtt_destroy(rl2_mqtt_client *client);

/// <summary>
/// <para>Lifecycle actions dispatched in order by the host.</para>
/// <para>호스트가 순서대로 호출하는 수명 주기 명령입니다.</para>
/// </summary>
typedef enum rl2_module_action {
    RL2_INITIALIZE, RL2_START, RL2_STOP, RL2_RESET, RL2_CONNECTED, RL2_RELEASE
} rl2_module_action;
/// <summary>
/// <para>Return 1 on success or 0 on failure. For RL2_CONNECTED return the MQTT connection state.</para>
/// <para>성공하면 1, 실패하면 0을 반환하세요. RL2_CONNECTED는 MQTT 연결 상태를 반환합니다.</para>
/// </summary>
typedef int (__cdecl *rl2_module_fn)(rl2_module_action action, void *context);

/// <summary>
/// <para>Use the same client_id as rl2_config. Zero-initialize reserved. Launcher applies its ID to the host and MQTT. Keep UTF-8 strings alive until the host returns.</para>
/// <para>rl2_config의 client_id를 그대로 사용하세요. reserved는 0으로 초기화하세요. 런처는 호스트와 MQTT에 같은 ID를 적용합니다. 호스트가 반환할 때까지 UTF-8 문자열을 유지하세요.</para>
/// </summary>
typedef struct rl2_module_info {
    const char *project;
    const void *reserved[2];
    const char *description;
    const char *client_id;
} rl2_module_info;

/// <summary>
/// <para>
/// Low-level ABI for bindings. For new modules use rl2_module_host_run.
/// Serve launcher commands until a Windows stop event (optional HANDLE) or an owned exit.
/// Pass UTF-8 project and ID for standalone use. The launcher supplies both when it starts the EXE.
/// Return the live MQTT state for RL2_CONNECTED. Reset runs after Stop and leaves the module ready.
/// Keep the callback and context alive until this blocking call returns (1 on clean shutdown).
/// </para>
/// <para>
/// 바인딩용 저수준 ABI입니다.
/// 새 모듈에는 rl2_module_host_run을 사용하세요.
/// 런처 종료 요청 또는 선택적 Windows 이벤트까지 호출 스레드를 사용합니다.
/// 직접 실행할 때는 프로젝트와 ID를 UTF-8로 전달합니다. 런처가 실행하면 등록값이 우선합니다.
/// RL2_CONNECTED는 실제 MQTT 상태를 반환합니다. 리셋은 중지 후 준비 상태로 돌아갑니다.
/// 정상 종료 시 1을 반환하며, 반환 전까지 콜백과 컨텍스트를 유지하세요.
/// </para>
/// <example>
/// <code>
/// rl2_module_info info = { "default", {0}, "Top inspection", config.client_id };
/// int ok = rl2_module_run_callback(&amp;info, on_module, context, stop_event);
/// </code>
/// </example>
/// </summary>
RL2_API int __cdecl rl2_module_run_callback(const rl2_module_info *info,
    rl2_module_fn callback, void *context, void *stop_event);

/// <summary>
/// <para>
/// A synchronous lifecycle hook. Return 1 on success, 0 on failure.
/// For is_connected return the current MQTT state.
/// </para>
/// <para>
/// 동기식 수명 주기 함수입니다. 성공은 1, 실패는 0을 반환합니다.
/// is_connected는 현재 MQTT 연결 여부를 반환합니다.
/// </para>
/// </summary>
typedef int (__cdecl *rl2_module_hook)(void *context);

/// <summary>
/// <para>
/// Return a borrowed UTF-8 message or NULL. Keep it valid until the next host callback.
/// The host copies at most 4096 bytes. Do not block or return a temporary string.
/// </para>
/// <para>
/// UTF-8 메시지 또는 NULL을 반환하세요.
/// 다음 호스트 콜백까지 유효해야 하며 최대 4096바이트를 복사합니다.
/// 이 콜백에서는 대기하거나 임시 문자열을 반환하지 마세요.
/// </para>
/// </summary>
typedef const char *(__cdecl *rl2_module_message_fn)(void *context);

/// <summary>
/// <para>
/// Zero-initialize this table and assign named hooks. Start and stop are required.
/// Keep context alive until the host returns.
/// The host serializes hooks, but MQTT callbacks run independently.
/// </para>
/// <para>
/// 구조체를 0으로 초기화하고 시작과 중지 함수를 지정하세요. 호스트가 반환될 때까지 context를 유지하세요.
/// 수명 주기 함수는 순서대로 실행되며 MQTT 콜백은 별도 스레드에서 실행됩니다.
/// </para>
/// </summary>
typedef struct rl2_module {
    /// <summary>
    /// <para>Borrowed user data.</para>
    /// <para>호출자가 소유하는 데이터입니다.</para>
    /// </summary>
    void *context;
    /// <summary>
    /// <para>Before first start and after reset.</para>
    /// <para>최초 시작 전과 리셋 후 초기화합니다.</para>
    /// </summary>
    rl2_module_hook on_initialize;
    /// <summary>
    /// <para>Return when ready.</para>
    /// <para>시작 준비가 끝나면 반환합니다.</para>
    /// </summary>
    rl2_module_hook on_starting;
    /// <summary>
    /// <para>Also clean up partial starts.</para>
    /// <para>시작 중 실패한 자원도 정리합니다.</para>
    /// </summary>
    rl2_module_hook on_stopping;
    /// <summary>
    /// <para>Clear state after stop.</para>
    /// <para>중지 후 상태를 비웁니다.</para>
    /// </summary>
    rl2_module_hook on_reset;
    /// <summary>
    /// <para>Optional, defaults to offline.</para>
    /// <para>생략하면 연결 안 됨으로 표시합니다.</para>
    /// </summary>
    rl2_module_hook is_connected;
    /// <summary>
    /// <para>Final cleanup, result ignored.</para>
    /// <para>마지막 정리이며 반환값은 무시합니다.</para>
    /// </summary>
    rl2_module_hook on_release;
    /// <summary>
    /// <para>Running with a warning.</para>
    /// <para>실행을 계속할 수 있는 경고입니다.</para>
    /// </summary>
    rl2_module_message_fn warning_message;
    /// <summary>
    /// <para>Reason a lifecycle hook failed.</para>
    /// <para>수명 주기 함수의 실패 원인입니다.</para>
    /// </summary>
    rl2_module_message_fn error_message;
} rl2_module;

/// <summary>
/// <para>Report a completed cycle to Launcher using the same table address passed to rl2_module_host_run.
/// The first call enables monitoring. Use a positive target period and an optional UTF-8 message (up to 512 bytes).
/// Returns 1 if recorded, 0 for an invalid period or inactive host. No network or pipe I/O.</para>
/// <para>rl2_module_host_run에 넘긴 구조체의 같은 주소로 실제 주기 완료를 알립니다.
/// 첫 호출부터 감시합니다. 목표 주기는 양수이며 UTF-8 메시지(최대 512바이트)는 생략할 수 있습니다.
/// 기록하면 1, 주기가 잘못되었거나 호스트가 없으면 0입니다. 통신을 기다리지 않습니다.</para>
/// <example>
/// <code>
/// rl2_module_report_cycle(&amp;module, 5.0, "Inspecting");
/// </code>
/// </example>
/// </summary>
RL2_API int __cdecl rl2_module_report_cycle(const rl2_module *module, double expected_ms, const char *message);

/// <summary>
/// <para>
/// Start and handle commands on this thread until an owned exit or a signaled Windows event (NULL for none).
/// Returns 1 on clean shutdown and 0 on host failure. Launcher reports individual hook failures.
/// Reset stops, clears and initializes the module without restarting it.
/// </para>
/// <para>
/// 시작 후 런처의 종료 요청 또는 Windows 이벤트 신호까지 현재 스레드에서 명령을 처리합니다.
/// 이벤트가 없으면 NULL을 전달하세요. 정상 종료는 1, 호스트 실패는 0이며 개별 오류는 런처에 표시됩니다.
/// 리셋은 중지, 상태 정리, 초기화 후 다음 시작을 기다립니다.
/// </para>
/// <example>
/// <code>
/// rl2_module module = {0};
/// module.context = &amp;camera;
/// module.on_starting = start_camera;
/// module.on_stopping = stop_camera;
/// module.is_connected = camera_connected;
/// module.warning_message = camera_warning;
/// module.error_message = camera_error;
/// int ok = rl2_module_host_run(&amp;module, &amp;info, NULL);
/// </code>
/// </example>
/// </summary>
RL2_API int __cdecl rl2_module_host_run(const rl2_module *module, const rl2_module_info *info, void *stop_event);

#pragma pack(pop)

#ifdef __cplusplus
}
#endif
