function element(id) {
  return document.getElementById(id);
}

let latest = [];
let selected = "motion/x/result";
let filterStamp = "";
let topicStamp = "";
let pending = false;
let refreshGeneration = 0;
let searchTimer;

async function request(path, method = "GET", body) {
  const response = await fetch(path, {
    method,
    headers: body === undefined ? undefined : { "Content-Type": "application/json" },
    body: body === undefined ? undefined : JSON.stringify(body)
  });
  if (response.status === 204) return null;
  const result = await response.json().catch(() => ({}));
  if (!response.ok) throw new Error(result.error || `Request failed (${response.status}).`);
  return result;
}

async function action(path, method, body) {
  if (pending) return false;
  pending = true;
  element("error").hidden = true;
  element("disconnect").disabled = true;
  try {
    if (path) await request(path, method, body);
    await refresh().catch(showUnavailable);
    return true;
  } catch (error) {
    element("error").textContent = error.message;
    element("error").hidden = false;
  } finally {
    pending = false;
    element("disconnect").disabled = false;
  }
}

function renderFilters(filters) {
  const stamp = JSON.stringify(filters);
  if (stamp === filterStamp) return;
  filterStamp = stamp;
  const list = element("filters");
  list.replaceChildren();
  for (const filter of filters) {
    const item = document.createElement("li");
    const text = document.createElement("span");
    text.textContent = filter;
    const button = document.createElement("button");
    button.type = "button";
    button.className = "secondary";
    button.textContent = "Remove";
    button.setAttribute("aria-label", `Remove ${filter}`);
    button.onclick = function () {
      action("/api/watch?filter=" + encodeURIComponent(filter), "DELETE");
    };
    item.append(text, button);
    list.append(item);
  }
}

function renderTopics() {
  const stamp = JSON.stringify([selected, element("search").value, latest.map(item => item.topic)]);
  if (stamp === topicStamp) return;
  topicStamp = stamp;
  element("empty").hidden = latest.length !== 0;
  element("empty").textContent = element("search").value.trim() ? "No matching topics." : "No messages received yet.";
  const list = element("latest");
  list.replaceChildren();
  for (const entry of latest) {
    const topic = entry.topic;
    const item = document.createElement("li");
    const button = document.createElement("button");
    button.type = "button";
    button.className = "secondary";
    button.textContent = topic;
    button.setAttribute("aria-pressed", topic === selected);
    button.onclick = function () {
      selected = topic;
      renderTopics();
      refresh().catch(showUnavailable);
    };
    item.append(button);
    list.append(item);
  }
}

function renderValue(value) {
  element("selection").textContent = selected || "Payload";
  if (!value) {
    element("value").textContent = selected ? "No cached value for this topic." : "Select a topic or use Read to inspect its payload.";
    return;
  }
  let payload = value.text;
  try { payload = JSON.stringify(JSON.parse(payload), null, 2); } catch { /* Display plain text. */ }
  element("value").textContent = payload;
}

async function refresh() {
  const generation = ++refreshGeneration;
  const query = new URLSearchParams({ search: element("search").value, selected });
  const state = await request("/api/state?" + query);
  if (generation !== refreshGeneration) return;
  element("state").textContent = state.isConnected ? "Connected" : "Disconnected";
  element("endpoint").textContent = state.endpoint;
  element("connect").disabled = state.isConnected;
  // Leave Disconnect available during automatic retries. / 재연결 대기 중에도 연결을 끊을 수 있습니다.
  element("watch").querySelector("button").disabled = !state.isConnected;
  element("publish").querySelector("button").disabled = !state.isConnected;
  element("rpc").querySelector("button").disabled = !state.isConnected || requesting;
  renderFilters(state.filters);
  latest = state.latest;
  renderTopics();
  renderValue(state.value);
}

function showUnavailable() {
  element("state").textContent = "Web demo unavailable";
}

element("connect").onclick = function () {
  action("/api/connect", "POST");
};
element("disconnect").onclick = function () {
  action("/api/disconnect", "POST");
};
element("search").oninput = function () {
  clearTimeout(searchTimer);
  searchTimer = setTimeout(() => refresh().catch(showUnavailable), 180);
};
element("watch").onsubmit = function (event) {
  event.preventDefault();
  const filters = element("filter").value.split(/\r?\n/).filter(line => line.length > 0);
  action("/api/watch", "POST", { filters: filters });
};
// Reloading the page must not reuse the previous command ID.
// 페이지를 새로 열어도 이전 명령 ID를 재사용하지 않습니다.
function newId() {
  return "web-" + (window.crypto.randomUUID ? window.crypto.randomUUID() : Date.now());
}

element("payload").value = JSON.stringify({ id: newId(), command: "Move", position: 100 });
element("publish").onsubmit = async function (event) {
  event.preventDefault();
  try {
    const topic = element("topic").value;
    const payload = JSON.parse(element("payload").value);
    if (pending) return;
    const sent = await action("/api/publish", "POST", {
      topic: topic,
      payload: payload,
      retain: element("retain").checked
    });
    // Prepare a distinct ID for the next move without changing the sent command.
    // 방금 보낸 명령은 그대로 두고 다음 명령의 ID만 새로 준비합니다.
    if (sent && topic === "motion/x/cmd" && payload && payload.id) {
      element("sentCommand").textContent = "Last published ID · " + payload.id;
      if (element("topic").value === topic) {
        let next;
        try { next = JSON.parse(element("payload").value); } catch { return; }
        if (next && next.id === payload.id) {
          next.id = newId();
          element("payload").value = JSON.stringify(next);
        }
      }
    }
  } catch (error) {
    element("error").textContent = error.message;
    element("error").hidden = false;
  }
};
element("read").onclick = function () {
  const topic = element("readTopic");
  if (!topic.value || !topic.reportValidity()) return;
  if (pending) return;
  selected = topic.value;
  action();
};

let requesting = false;
element("rpc").onsubmit = async function (event) {
  event.preventDefault();
  if (requesting) return;
  requesting = true;
  const button = element("rpc").querySelector("button");
  const output = element("reply");
  button.disabled = true;
  output.textContent = "Waiting for reply…";
  try {
    const reply = await request("/api/request", "POST", {
      topic: element("requestTopic").value,
      payload: JSON.parse(element("requestBody").value)
    });
    try { output.textContent = JSON.stringify(JSON.parse(reply.text), null, 2); }
    catch { output.textContent = reply.text || "(Empty reply)"; }
  } catch (error) {
    output.textContent = error.message;
  } finally {
    requesting = false;
    refresh().catch(showUnavailable);
  }
};

async function poll() {
  if (!pending) await refresh().catch(showUnavailable);
  setTimeout(poll, 1000);
}

poll();
