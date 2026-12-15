#pragma once
#include <windows.h>
#include <timeapi.h>
#pragma comment(lib, "winmm.lib")
#include <process.h>
#include "reallink2_c.h"

// Signal the host on Ctrl+C. Leave MQTT cleanup to the module's stop callback.
// Ctrl+C에서는 종료 신호만 보냅니다. MQTT 연결은 모듈의 중지 콜백에서 정리합니다.
static HANDLE stop_event;

static BOOL WINAPI signal_stop(DWORD reason)
{
    if (reason != CTRL_C_EVENT && reason != CTRL_BREAK_EVENT) return FALSE;
    return SetEvent(stop_event);
}

// One host per console. Only the main thread runs the equipment loop.
// 콘솔마다 호스트 하나를 사용합니다. 제어 루프는 메인 스레드에서만 실행합니다.
static HANDLE host_thread;
static const rl2_module *hooks;
static const rl2_module_info *identity;
static volatile LONG running;
static LARGE_INTEGER frequency;
static int timer_requested;

static unsigned __stdcall run_host(void *unused)
{
    (void)unused;
    return rl2_module_host_run(hooks, identity, stop_event) ? 0 : 1;
}

static int start_console_host(const rl2_module *module, const rl2_module_info *info)
{
    hooks = module;
    identity = info;
    QueryPerformanceFrequency(&frequency);
    stop_event = CreateEventW(NULL, TRUE, FALSE, NULL);
    if (!stop_event) return 0;
    if (SetConsoleCtrlHandler(signal_stop, TRUE)) {
        host_thread = (HANDLE)_beginthreadex(NULL, 0, run_host, NULL, 0, NULL);
        if (host_thread) {
            // Request finer Sleep timing while the demo runs. Wake-up time still varies.
            // 데모가 실행되는 동안 타이머 해상도를 높여도 실제 대기 시간은 달라질 수 있습니다.
            timer_requested = timeBeginPeriod(1) == TIMERR_NOERROR;
            return 1;
        }
        SetConsoleCtrlHandler(signal_stop, FALSE);
    }
    CloseHandle(stop_event);
    return 0;
}

// A monotonic clock avoids jumps when the system time changes.
// 시스템 시각 조정에 영향을 받지 않는 경과 시간을 사용합니다.
static double elapsed_ms(void)
{
    LARGE_INTEGER now;
    QueryPerformanceCounter(&now);
    return (double)now.QuadPart * 1000.0 / (double)frequency.QuadPart;
}

// Wait only during startup. MQTT callbacks and control cycles never wait for a connection.
// 시작할 때만 연결을 기다립니다. MQTT 콜백과 제어 루프에서는 대기하지 않습니다.
static int wait_until_connected(rl2_mqtt_client *client)
{
    double deadline = elapsed_ms() + 4000;
    while (!rl2_mqtt_is_connected(client) && elapsed_ms() < deadline)
        Sleep(10);
    return rl2_mqtt_is_connected(client);
}

static int module_running(void)
{
    return InterlockedCompareExchange(&running, 0, 0) != 0;
}

static int stop(void *context)
{
    InterlockedExchange(&running, 0);
    return rl2_mqtt_disconnect((rl2_mqtt_client *)context);
}

static int connected(void *context)
{
    return rl2_mqtt_is_connected((rl2_mqtt_client *)context);
}

static int finish_console_host(void)
{
    DWORD code = 1;
    if (timer_requested) timeEndPeriod(1);
    SetEvent(stop_event);
    WaitForSingleObject(host_thread, INFINITE);
    GetExitCodeThread(host_thread, &code);
    SetConsoleCtrlHandler(signal_stop, FALSE);
    CloseHandle(host_thread);
    CloseHandle(stop_event);
    return (int)code;
}
