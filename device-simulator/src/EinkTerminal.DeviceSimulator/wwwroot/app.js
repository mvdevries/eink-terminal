"use strict";

const POLL_INTERVAL_MS = 1000;
const COUNTDOWN_INTERVAL_MS = 250;
const SHOWN_HEADERS = ["ID", "Access-Token", "Update-Source", "Refresh-Rate", "Battery-Voltage", "RSSI", "FW-Version", "Width", "Height", "Model"];

const state = {
  status: null,
  imageVersion: -1,
  requestsKey: "",
  openRequests: new Set(),
  settingsLoaded: false,
};

const byId = (id) => document.getElementById(id);

function setText(id, value) {
  byId(id).textContent = value === null || value === undefined || value === "" ? "–" : String(value);
}

function formatTime(iso) {
  return iso ? new Date(iso).toLocaleTimeString() : "";
}

function formatDuration(totalSeconds) {
  const seconds = Math.max(0, Math.round(totalSeconds));
  const minutes = Math.floor(seconds / 60);
  const rest = seconds % 60;
  return minutes > 0 ? `${minutes}m ${String(rest).padStart(2, "0")}s` : `${rest}s`;
}

function describeImage(image, skipped) {
  if (!image) {
    return "";
  }
  const size = image.width && image.height ? `${image.width}×${image.height}` : "unknown size";
  const depth = image.bitDepth ? `, ${image.bitDepth}-bit` : "";
  const color = image.colorType ? ` ${image.colorType}` : "";
  const reused = skipped ? " · reused (same filename)" : "";
  return `${image.format} ${size}${depth}${color}, ${image.sizeBytes} bytes${reused}`;
}

function describeWake(wake) {
  return wake ? `${formatTime(wake.at)} · ${wake.reason} (${wake.updateSource})` : "";
}

function renderRegistration(registration) {
  const badge = byId("registration");
  badge.textContent = registration ? registration.toLowerCase() : "–";
  badge.className = `badge ${registration ? registration.toLowerCase() : ""}`;
}

function renderStatus(status) {
  setText("phase", status.phase);
  renderRegistration(status.registration);
  setText("friendly-id", status.friendlyId);
  setText("access-token", status.accessToken);
  setText("last-wake", describeWake(status.lastWake));
  setText("refresh-rate", `${status.refreshRateSeconds}s (speed ×${status.settings.speedFactor})`);
  setText("filename", status.filename);
  setText("image-info", describeImage(status.image, status.lastDownloadSkipped));
  setText("battery", `${Number(status.settings.batteryVoltage).toFixed(2)} V`);
  setText("rssi", `${status.settings.rssi} dBm`);
  renderError(status.lastError);
  renderCountdown();
}

function renderError(message) {
  const element = byId("last-error");
  element.hidden = !message;
  element.textContent = message || "";
}

function renderCountdown() {
  const status = state.status;
  if (!status || !status.nextWakeAt || status.phase !== "Sleeping") {
    setText("next-wake", status ? "awake" : "");
    return;
  }
  const remaining = (new Date(status.nextWakeAt).getTime() - Date.now()) / 1000;
  setText("next-wake", `${formatTime(status.nextWakeAt)} · in ${formatDuration(remaining)}`);
}

function renderImage(version) {
  if (version === state.imageVersion) {
    return;
  }
  state.imageVersion = version;
  const image = byId("screen-image");
  const hasImage = Number.isInteger(version) && version > 0;
  image.hidden = !hasImage;
  byId("screen-empty").hidden = hasImage;
  if (hasImage) {
    image.src = `/sim/image?v=${version}`;
  }
}

function headerName(header) {
  return header.key ?? header.Key ?? "";
}

function headerValue(header) {
  return header.value ?? header.Value ?? "";
}

function requestKey(request) {
  return `${request.at}|${request.method}|${request.path}`;
}

function createElement(tag, className, text) {
  const element = document.createElement(tag);
  if (className) {
    element.className = className;
  }
  if (text !== undefined && text !== null) {
    element.textContent = String(text);
  }
  return element;
}

function describeHeaders(headers) {
  return headers
    .filter((header) => SHOWN_HEADERS.some((name) => name.toLowerCase() === headerName(header).toLowerCase()))
    .map((header) => `${headerName(header)}: ${headerValue(header)}`)
    .join("\n");
}

function createSummary(request) {
  const summary = createElement("summary");
  const succeeded = request.statusCode >= 200 && request.statusCode < 300 && !request.failure;
  summary.append(
    createElement("span", "time", formatTime(request.at)),
    createElement("span", "method", request.method),
    createElement("span", "path", request.path),
    createElement("span", `status ${succeeded ? "ok" : "fail"}`, request.statusCode || "no response"),
  );
  return summary;
}

function createSection(title, content) {
  const fragment = document.createDocumentFragment();
  fragment.append(createElement("h2", null, title), createElement("pre", null, content));
  return fragment;
}

function createRequestItem(request) {
  const key = requestKey(request);
  const details = createElement("details", "request");
  details.open = state.openRequests.has(key);
  details.addEventListener("toggle", () => {
    if (details.open) {
      state.openRequests.add(key);
    } else {
      state.openRequests.delete(key);
    }
  });

  const body = createElement("div", "body");
  const headers = describeHeaders(request.requestHeaders || []);
  if (headers) {
    body.append(createSection("Request headers", headers));
  }
  if (request.requestBody) {
    body.append(createSection("Request body", request.requestBody));
  }
  if (request.failure) {
    body.append(createSection("Failure", request.failure));
  }
  if (request.responseBody) {
    body.append(createSection("Response", request.responseBody));
  }

  details.append(createSummary(request), body);
  const item = createElement("li");
  item.append(details);
  return item;
}

function renderRequests(requests) {
  const key = requests.length > 0 ? `${requests.length}|${requestKey(requests[0])}` : "empty";
  if (key === state.requestsKey) {
    return;
  }
  state.requestsKey = key;
  byId("requests").replaceChildren(...requests.map(createRequestItem));
}

function fillSettings(settings) {
  const form = byId("settings");
  form.elements.serverUrl.value = settings.serverUrl;
  form.elements.macAddress.value = settings.macAddress;
  form.elements.firmwareVersion.value = settings.firmwareVersion;
  form.elements.batteryVoltage.value = settings.batteryVoltage;
  form.elements.rssi.value = settings.rssi;
  form.elements.speedFactor.value = settings.speedFactor;
  form.elements.setupRetrySeconds.value = settings.setupRetrySeconds;
  form.elements.simulateBatteryDrain.checked = settings.simulateBatteryDrain;
}

function readSettings() {
  const form = byId("settings");
  return {
    serverUrl: form.elements.serverUrl.value.trim(),
    macAddress: form.elements.macAddress.value.trim(),
    firmwareVersion: form.elements.firmwareVersion.value.trim(),
    batteryVoltage: Number(form.elements.batteryVoltage.value),
    rssi: Number(form.elements.rssi.value),
    speedFactor: Number(form.elements.speedFactor.value),
    setupRetrySeconds: Number(form.elements.setupRetrySeconds.value),
    simulateBatteryDrain: form.elements.simulateBatteryDrain.checked,
  };
}

function showSettingsMessage(message, isError) {
  const element = byId("settings-message");
  element.hidden = !message;
  element.textContent = message || "";
  element.className = isError ? "hint error" : "hint";
}

function describeValidationErrors(problem) {
  const errors = problem && problem.errors ? problem.errors : {};
  const messages = Object.entries(errors).map(([field, values]) => `${field}: ${[].concat(values).join(" ")}`);
  return messages.length > 0 ? messages.join("\n") : "The settings could not be saved.";
}

function applyStatus(status) {
  state.status = status;
  renderStatus(status);
  renderImage(status.imageVersion);
  renderRequests(status.requests || []);
  if (!state.settingsLoaded) {
    fillSettings(status.settings);
    state.settingsLoaded = true;
  }
}

async function fetchStatus() {
  try {
    const response = await fetch("/sim/status", { cache: "no-store" });
    if (response.ok) {
      applyStatus(await response.json());
    }
  } catch {
    renderError("The simulator is not reachable.");
  }
}

async function sendCommand(method, path) {
  try {
    await fetch(path, { method });
  } finally {
    await fetchStatus();
  }
}

async function saveSettings(event) {
  event.preventDefault();
  try {
    const response = await fetch("/sim/settings", {
      method: "PUT",
      headers: { "Content-Type": "application/json" },
      body: JSON.stringify(readSettings()),
    });
    if (response.ok) {
      const status = await response.json();
      fillSettings(status.settings);
      applyStatus(status);
      showSettingsMessage("Settings saved.", false);
    } else {
      showSettingsMessage(describeValidationErrors(await response.json().catch(() => null)), true);
    }
  } catch {
    showSettingsMessage("The simulator is not reachable.", true);
  }
}

function bindControls() {
  byId("button").addEventListener("click", () => sendCommand("POST", "/sim/button"));
  byId("restart").addEventListener("click", () => sendCommand("POST", "/sim/restart"));
  byId("wake").addEventListener("click", () => sendCommand("POST", "/sim/wake"));
  byId("forget").addEventListener("click", () => sendCommand("DELETE", "/sim/registration"));
  byId("settings").addEventListener("submit", saveSettings);
}

function start() {
  bindControls();
  fetchStatus();
  setInterval(fetchStatus, POLL_INTERVAL_MS);
  setInterval(renderCountdown, COUNTDOWN_INTERVAL_MS);
}

document.addEventListener("DOMContentLoaded", start);
