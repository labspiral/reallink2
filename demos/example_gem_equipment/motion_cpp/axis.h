#pragma once
#include "ConsoleModuleHost.h"
#include <math.h>
#include <stdio.h>

static int start(void* context)
{
    rl2_mqtt_client* client = (rl2_mqtt_client*)context;
    if (!rl2_mqtt_connect(client) || !wait_until_connected(client)) return 0;
    rl2_log(RL2_LOG_INFORMATION, 101, "Sampled motion ready");
    InterlockedExchange(&running, 1);
    return 1;
}

// The controller chooses the destination. This axis owns limits, speed and actual feedback.
// 스케줄러가 목적지를 지정하고 축 모듈이 이동 한계와 속도, 실제 위치를 관리합니다.
static void run_cycle(rl2_mqtt_client* client)
{
    // Begin at an unknown offset. A fresh home order is required before indexing.
    // 가상의 원점 이탈 상태로 시작합니다. 원점 복귀 후에만 이동 지령을 받습니다.
    double position = HOME_MM + SPEED_MM_S * 0.7;
    bool homed = false;
    double last = elapsed_ms();
    for (;;) {
        if (WaitForSingleObject(host_thread, 0) != WAIT_TIMEOUT) break;
        double now = elapsed_ms();
        double dt = (now - last) / 1000.0;
        last = now;
        if (module_running()) {
            // Missing or expired setpoint means hold position. Limit a delayed tick to 20 ms.
            // 목표값이 없거나 만료되면 현재 위치를 유지합니다. 지연된 주기도 최대 20ms만 반영합니다.
            double order, completed = 0;
            // Read the local sample. The last three digits give mm or 999 for Home. A new prefix means a new move.
            // 로컬 샘플의 끝 세 자리는 위치(mm) 또는 원점 복귀(999)입니다. 앞자리는 이동마다 바뀌는 번호입니다.
            bool fresh = rl2_mqtt_try_read(client, AXIS "order", 350, &order) != 0;
            if (fresh && order == -1) homed = false;
            if (fresh && order >= 1000 && order <= 2147483647.0 && floor(order) == order) {
                int target = (int)order % 1000;
                bool home = target == 999;
                if (home) target = (int)HOME_MM;
                if (home || (homed && valid_target(target))) {
                    double distance = target - position;
                    double step = SPEED_MM_S * (dt > 0.02 ? 0.02 : dt);
                    if (fabs(distance) <= step) {
                        position = target;
                        completed = order;
                        if (home) homed = true;
                    } else {
                        position += distance > 0 ? step : -step;
                    }
                }
            }
            // These are local numeric writes. The SDK publishes them outside this loop.
            // 숫자만 로컬에 저장합니다. 통신 작업자가 루프 밖에서 발행합니다.
            rl2_mqtt_publish_double(client, AXIS "position", position, 0, 0);
            rl2_mqtt_publish_double(client, AXIS "done", completed, 0, 0);
            rl2_mqtt_publish_double(client, AXIS "homed", homed ? 1 : 0, 0, 0);
            rl2_mqtt_publish_double(client, AXIS "ready", 1, 0, 0);
        }
        Sleep(1);
    }
}
