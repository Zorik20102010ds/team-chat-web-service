"use strict";

const REFRESH_INTERVAL_MS = 3000;

const state = {
  activeUserId: null,
  activeUserName: null,
  activeRoomId: null,
  activeRoomName: null,
};

const el = {
  userForm: document.getElementById("user-form"),
  userInput: document.getElementById("user-input"),
  userList: document.getElementById("user-list"),
  roomForm: document.getElementById("room-form"),
  roomInput: document.getElementById("room-input"),
  roomList: document.getElementById("room-list"),
  messageForm: document.getElementById("message-form"),
  messageInput: document.getElementById("message-input"),
  sendButton: document.getElementById("send-button"),
  messages: document.getElementById("messages"),
  roomTitle: document.getElementById("room-title"),
  chatStatus: document.getElementById("chat-status"),
  activeUserLabel: document.getElementById("active-user-label"),
  toast: document.getElementById("toast"),
};

let toastTimer = null;

function showError(message) {
  el.toast.textContent = message;
  el.toast.classList.add("show");
  clearTimeout(toastTimer);
  toastTimer = setTimeout(() => el.toast.classList.remove("show"), 3500);
}

async function api(path, options = {}) {
  const response = await fetch(path, {
    headers: { "Content-Type": "application/json" },
    ...options,
  });

  if (!response.ok) {
    let detail = `Request failed (${response.status})`;
    try {
      const body = await response.json();
      if (body && body.error) detail = body.error;
      else if (body && body.title) detail = body.title;
    } catch {
      /* non-JSON error body */
    }
    throw new Error(detail);
  }

  if (response.status === 204) return null;
  return response.json();
}

function formatTime(isoString) {
  const date = new Date(isoString);
  return date.toLocaleString([], {
    day: "2-digit",
    month: "2-digit",
    hour: "2-digit",
    minute: "2-digit",
  });
}

function renderList(listEl, items, activeId, emptyText, onSelect) {
  listEl.innerHTML = "";

  if (items.length === 0) {
    const li = document.createElement("li");
    li.className = "empty";
    li.textContent = emptyText;
    listEl.appendChild(li);
    return;
  }

  for (const item of items) {
    const li = document.createElement("li");
    li.textContent = item.username ?? item.name;
    if (item.id === activeId) li.classList.add("active");
    li.addEventListener("click", () => onSelect(item));
    listEl.appendChild(li);
  }
}

async function loadUsers() {
  const users = await api("/api/users");
  renderList(el.userList, users, state.activeUserId, "No users yet", (user) => {
    state.activeUserId = user.id;
    state.activeUserName = user.username;
    el.activeUserLabel.textContent = `Chatting as ${user.username}`;
    el.activeUserLabel.classList.add("selected");
    updateComposerState();
    loadUsers().catch(() => {});
    refreshMessages(true).catch(() => {});
  });
}

async function loadRooms() {
  const rooms = await api("/api/rooms");
  renderList(el.roomList, rooms, state.activeRoomId, "No rooms yet", (room) => {
    state.activeRoomId = room.id;
    state.activeRoomName = room.name;
    el.roomTitle.textContent = `# ${room.name}`;
    updateComposerState();
    loadRooms().catch(() => {});
    refreshMessages(true).catch(() => {});
  });
}

function updateComposerState() {
  const ready = state.activeUserId !== null && state.activeRoomId !== null;
  el.messageInput.disabled = !ready;
  el.sendButton.disabled = !ready;
  el.chatStatus.textContent = ready
    ? `Auto-refresh every ${REFRESH_INTERVAL_MS / 1000}s`
    : "Pick a user and a room to start";
}

function renderMessages(messages) {
  el.messages.innerHTML = "";

  if (messages.length === 0) {
    const placeholder = document.createElement("div");
    placeholder.className = "placeholder";
    placeholder.textContent = "No messages yet. Say hello!";
    el.messages.appendChild(placeholder);
    return;
  }

  for (const message of messages) {
    const wrapper = document.createElement("div");
    wrapper.className = "message";
    if (message.userId === state.activeUserId) wrapper.classList.add("own");

    const meta = document.createElement("div");
    meta.className = "meta";

    const author = document.createElement("span");
    author.className = "author";
    author.textContent = message.username;

    const time = document.createElement("span");
    time.className = "time";
    time.textContent = formatTime(message.sentAt);

    const text = document.createElement("div");
    text.className = "text";
    text.textContent = message.text;

    meta.append(author, time);
    wrapper.append(meta, text);
    el.messages.appendChild(wrapper);
  }

  el.messages.scrollTop = el.messages.scrollHeight;
}

async function refreshMessages(force = false) {
  if (state.activeRoomId === null) return;
  const roomId = state.activeRoomId;
  const messages = await api(`/api/rooms/${roomId}/messages`);
  // Ignore stale responses if the user switched rooms mid-request.
  if (roomId !== state.activeRoomId && !force) return;
  renderMessages(messages);
}

el.userForm.addEventListener("submit", async (event) => {
  event.preventDefault();
  const username = el.userInput.value.trim();
  if (!username) return;

  try {
    await api("/api/users", {
      method: "POST",
      body: JSON.stringify({ username }),
    });
    el.userInput.value = "";
    await loadUsers();
  } catch (error) {
    showError(error.message);
  }
});

el.roomForm.addEventListener("submit", async (event) => {
  event.preventDefault();
  const name = el.roomInput.value.trim();
  if (!name) return;

  try {
    await api("/api/rooms", {
      method: "POST",
      body: JSON.stringify({ name }),
    });
    el.roomInput.value = "";
    await loadRooms();
  } catch (error) {
    showError(error.message);
  }
});

el.messageForm.addEventListener("submit", async (event) => {
  event.preventDefault();
  const text = el.messageInput.value.trim();
  if (!text || state.activeUserId === null || state.activeRoomId === null) return;

  try {
    await api(`/api/rooms/${state.activeRoomId}/messages`, {
      method: "POST",
      body: JSON.stringify({ userId: state.activeUserId, text }),
    });
    el.messageInput.value = "";
    await refreshMessages(true);
  } catch (error) {
    showError(error.message);
  }
});

async function init() {
  updateComposerState();
  try {
    await Promise.all([loadUsers(), loadRooms()]);
  } catch (error) {
    showError(error.message);
  }

  setInterval(() => {
    refreshMessages().catch(() => {});
  }, REFRESH_INTERVAL_MS);
}

init();
