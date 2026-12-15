#pragma once

#include <string.h>
#include <mutex>

namespace reallink2demo
{
    constexpr char value_topic[] = "a/test";

    // Keep the byte count so an embedded zero is part of the payload.
    // 데이터 중간에 0이 있어도 전체를 읽을 수 있도록 바이트 수를 보관합니다.
    struct topic_text
    {
        static constexpr int capacity = 16 * 1024;
        char bytes[capacity + 1];
        int length = 0;
    };

    // Copy the ordinary publish while its callback data is valid. The UI can read the latest copy later.
    // 일반 메시지의 콜백 데이터가 유효할 때 복사합니다. 화면에서는 나중에 최신 복사본을 읽을 수 있습니다.
    class latest_topic_value
    {
    public:
        void capture(const char* topic, const void* payload, int length)
        {
            if (!topic || strcmp(topic, value_topic) || length < 0 || length > topic_text::capacity || (length && !payload))
                return;
            std::lock_guard<std::mutex> lock(gate_);
            if (length)
                memcpy(text_.bytes, payload, length);
            text_.bytes[length] = '\0';
            text_.length = length;
            available_ = true;
        }

        void clear()
        {
            std::lock_guard<std::mutex> lock(gate_);
            available_ = false;
        }

        bool try_read(topic_text& text)
        {
            std::lock_guard<std::mutex> lock(gate_);
            if (!available_)
                return false;
            memcpy(text.bytes, text_.bytes, text_.length + 1);
            text.length = text_.length;
            return true;
        }

    private:
        std::mutex gate_;
        topic_text text_;
        bool available_ = false;
    };
}
