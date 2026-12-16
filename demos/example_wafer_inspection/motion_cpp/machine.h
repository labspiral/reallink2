#pragma once
#include <windows.h>
#include <objbase.h>
#include <stdio.h>
#include <math.h>
#pragma comment(lib, "ole32.lib")

// Use the same JSON keys as Inspection.cs. Only the motion loop changes machine state.
// Inspection.cs와 같은 JSON 키를 사용합니다. 장비 상태는 모션 루프에서만 변경합니다.
struct frame {
    char CaptureId[33], WaferId[24];
    int Number, Row, Column, Xmm, Ymm, Bin;
    bool DropFrame;
};

enum input { control, output, simulate, camera };
struct message {
    input source;
    char Id[65], Name[33];
    bool Value, has_value;
    frame result;
};

static bool same(const char* a, const char* b) { return strcmp(a, b) == 0; }

struct machine {
    const char* phase = "Ready";
    const char* step = "Idle";
    const char* error = nullptr;
    bool door = true, wafer = true, low_light = false, ready = false;
    bool vacuum = false, clamp = false, light = false, drop = false, timeout = false;
    double x = 0, y = 0, from_x = 0, from_y = 0;
    int target_x = 0, target_y = 0, duration = 0;
    ULONGLONG since = 0;
    int wafer_no = 1, count = 0, bins[5] = {};
    static const int total = 221;
    char wafer_id[24] = "W-0001", map[total + 1] = {};
    frame exposure = {}, last = {};

    bool moving() const { return same(phase, "Running") || same(phase, "Homing"); }
    bool can_change() const { return !moving() && !clamp && !vacuum && !same(phase, "Paused") && !error; }
    bool can_drop() const { return same(phase, "Running") && !drop && (count < total - 1 || !exposure.Number); }
    const char* warning() const
    {
        if (!door) return "W101 · Close the access door.";
        if (!wafer) return "W102 · Load a wafer.";
        if (low_light) return "W201 · Low illumination. Check the ring light.";
        return nullptr;
    }

    const char* start_block() const
    {
        if (error) return "Clear the fault and reset first.";
        if (moving()) return "Already moving.";
        if (!ready) return "Start the vision module first.";
        if (same(phase, "Complete")) return "Reset for a new wafer.";
        if (!door || !wafer) return "Check the door and wafer.";
        return nullptr;
    }

    void pause(const char* fault = nullptr)
    {
        if (!moving()) return;
        error = fault;
        phase = fault ? "Fault" : "Paused";
        step = "Idle";
        light = drop = false;
        exposure = {};
    }

    // Serpentine scan on a 16 mm pitch. Skip sites outside the wafer.
    // 16 mm 간격으로 왕복하며 웨이퍼 밖에 있는 위치는 건너뜁니다.
    void begin_move()
    {
        from_x = x;
        from_y = y;
        since = GetTickCount64();
        step = "Moving";
        if (same(phase, "Homing")) {
            target_x = target_y = 0;
            duration = 900;
            return;
        }
        duration = count == 0 ? 1200 : 200;
        int index = 0;
        for (int row = -8; row <= 8; ++row) {
            for (int col = -8; col <= 8; ++col) {
                if (row * row + col * col > 68) continue;
                if (index++ == count) {
                    target_x = (row % 2 == 0 ? col : -col) * 16;
                    target_y = -row * 16;
                    return;
                }
            }
        }
    }

    // Reset releases the outputs but cannot close the door or load a wafer.
    // 리셋은 출력을 해제하지만 실제 입력과 현재 축 위치는 바꾸지 않습니다.
    void reset()
    {
        sprintf_s(wafer_id, "W-%04d", ++wafer_no);
        count = 0;
        map[0] = 0;
        memset(bins, 0, sizeof(bins));
        last = exposure = {};
        vacuum = clamp = light = timeout = drop = false;
        error = nullptr;
        phase = "Ready";
        step = "Idle";
        if (x != 0 || y != 0) {
            phase = "Homing";
            begin_move();
        }
    }

    const char* apply(const message& cmd)
    {
        const char* name = cmd.Name;
        bool on = cmd.Value;
        if (cmd.source == control) {
            if (same(name, "Start")) {
                if (start_block()) return start_block();
                phase = "Running";
                vacuum = true;
                step = "Securing";
                since = GetTickCount64();
            } else if (same(name, "Stop")) pause();
            else if (same(name, "Reset")) {
                if (moving()) return "Stop before resetting.";
                if (!door) return "Close the door before resetting.";
                reset();
            } else return "Unknown control command.";
            return nullptr;
        }
        if (!cmd.has_value) return "A Boolean Value is required.";
        if (cmd.source == output) {
            if (moving() || error) return "Manual outputs are locked.";
            if (on && !door) return "Close the door first.";
            if (same(name, "Vacuum")) {
                if (on && !wafer) return "Load a wafer first.";
                if (!on && clamp) return "Release the clamp first.";
                vacuum = on;
            } else if (same(name, "Clamp")) {
                if (on && !vacuum) return "Turn vacuum on first.";
                clamp = on;
            } else if (same(name, "Light")) light = on;
            else return "Unknown output.";
        } else if (same(name, "DoorClosed")) {
            door = on;
            if (!door) {
                light = false;
                pause("E101 · Door opened during motion.");
            }
        } else if (same(name, "WaferPresent")) {
            if (!can_change()) return "Reset and release the wafer first.";
            wafer = on;
        } else if (same(name, "LowLight")) low_light = on;
        else if (same(name, "CameraFault")) {
            if (!on || !can_drop()) return "Simulate a dropped frame before the last trigger.";
            drop = true;
        } else return "Unknown input.";
        return nullptr;
    }

    // Advance without blocking so Stop and interlocks still work during travel and exposure.
    // 이동과 촬영 도중에도 정지와 인터록을 처리하도록 경과 시간으로 진행합니다.
    bool tick()
    {
        if (!moving()) return false;
        ULONGLONG elapsed = GetTickCount64() - since;
        if (same(step, "Securing")) {
            if (elapsed >= 500) {
                clamp = light = true;
                begin_move();
            }
        } else if (same(step, "Moving")) {
            double t = fmin(1.0, (double)elapsed / duration);
            double fraction = t * t * (3 - 2 * t);
            x = round(100 * (from_x + (target_x - from_x) * fraction)) / 100;
            y = round(100 * (from_y + (target_y - from_y) * fraction)) / 100;
            if (t < 1) return false;
            if (same(phase, "Homing")) {
                phase = "Ready";
                step = "Idle";
                return false;
            }
            GUID id;
            if (FAILED(CoCreateGuid(&id))) {
                pause("E202 · Cannot create capture ID.");
                return false;
            }
            for (int i = 0; i < 16; ++i)
                sprintf_s(exposure.CaptureId + 2 * i, 3, "%02x", ((unsigned char*)&id)[i]);
            strcpy_s(exposure.WaferId, wafer_id);
            exposure.Number = count + 1;
            exposure.Row = 9 - target_y / 16;
            exposure.Column = 9 + target_x / 16;
            exposure.Xmm = target_x;
            exposure.Ymm = target_y;
            exposure.DropFrame = drop;
            drop = false;
            since = GetTickCount64();
            step = "Exposing";
            return true;
        } else if (elapsed >= 1500) {
            timeout = true;
            pause("E201 · Camera timeout. Check vision and reset.");
        }
        return false;
    }

    // Reject stale, duplicate or mismatched frames before updating the map.
    // 지연, 중복, 위치 불일치 응답은 맵에 넣지 않습니다.
    bool accept(const frame& f)
    {
        if (!exposure.Number || !same(f.CaptureId, exposure.CaptureId) || !same(f.WaferId, wafer_id) ||
            f.Number != exposure.Number || f.Row != exposure.Row || f.Column != exposure.Column ||
            f.Xmm != target_x || f.Ymm != target_y || f.Bin < 1 || f.Bin > 4 ||
            GetTickCount64() - since >= 1500) return false;
        last = f;
        exposure = {};
        ++bins[f.Bin];
        map[count++] = (char)('0' + f.Bin);
        map[count] = 0;
        if (count == total) {
            phase = "Complete";
            step = "Idle";
            light = false;
        } else begin_move();
        return true;
    }
};
