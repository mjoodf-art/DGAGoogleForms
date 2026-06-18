/* =========================================================
   DGA Google-Forms Clone — Form Builder JS
   Handles: add/remove questions, options, drag-to-reorder,
   serialise to hidden JSON input, AR-text toggle, classification.
   ========================================================= */

"use strict";

// ── State ──────────────────────────────────────────────────
let questions = [];          // master array
let dragSrcIndex = null;

// ── Boot ───────────────────────────────────────────────────
document.addEventListener("DOMContentLoaded", () => {
  // Hydrate from pre-existing JSON (Edit mode)
  const seed = document.getElementById("QuestionsJson");
  if (seed && seed.value) {
    try {
      questions = JSON.parse(seed.value) || [];
    } catch (_) { questions = []; }
  }
  renderAll();

  document.getElementById("btn-add-text")?.addEventListener("click", () => addQuestion("Text"));
  document.getElementById("btn-add-mc")?.addEventListener("click",   () => addQuestion("MultipleChoice"));
  document.getElementById("btn-add-cb")?.addEventListener("click",   () => addQuestion("Checkbox"));
  document.getElementById("fb-form")?.addEventListener("submit", onSubmit);
});

// ── Helpers ────────────────────────────────────────────────
function uid() {
  return "q-" + Math.random().toString(36).slice(2, 9);
}

function defaultQuestion(type) {
  return {
    _uid: uid(),
    questionText: "",
    questionTextAR: "",
    questionType: type,
    isRequired: false,
    dataClassification: 0,   // Public
    options: type === "Text" ? [] : [{ textEN: "", textAR: "" }],
    order: questions.length,
  };
}

// ── CRUD ───────────────────────────────────────────────────
function addQuestion(type) {
  questions.push(defaultQuestion(type));
  renderAll();
  // scroll to new card
  const cards = document.querySelectorAll(".q-card");
  cards[cards.length - 1]?.scrollIntoView({ behavior: "smooth", block: "nearest" });
}

function removeQuestion(uid) {
  questions = questions.filter(q => q._uid !== uid);
  reorder();
  renderAll();
}

function moveUp(uid) {
  const i = questions.findIndex(q => q._uid === uid);
  if (i > 0) { [questions[i - 1], questions[i]] = [questions[i], questions[i - 1]]; reorder(); renderAll(); }
}

function moveDown(uid) {
  const i = questions.findIndex(q => q._uid === uid);
  if (i < questions.length - 1) { [questions[i], questions[i + 1]] = [questions[i + 1], questions[i]]; reorder(); renderAll(); }
}

function reorder() {
  questions.forEach((q, i) => q.order = i);
}

// ── Options ────────────────────────────────────────────────
function addOption(uid) {
  const q = questions.find(q => q._uid === uid);
  if (q) { q.options.push({ textEN: "", textAR: "" }); renderAll(); }
}

function removeOption(uid, idx) {
  const q = questions.find(q => q._uid === uid);
  if (q && q.options.length > 1) { q.options.splice(idx, 1); renderAll(); }
}

// ── Sync input → state (called on every input/change) ──────
function syncField(uid, field, value) {
  const q = questions.find(q => q._uid === uid);
  if (!q) return;
  if (field === "isRequired") q.isRequired = value === true || value === "true";
  else if (field === "dataClassification") q.dataClassification = parseInt(value, 10);
  else q[field] = value;
}

function syncOption(uid, idx, field, value) {
  const q = questions.find(q => q._uid === uid);
  if (q && q.options[idx]) q.options[idx][field] = value;
}

// ── Render ─────────────────────────────────────────────────
function renderAll() {
  const container = document.getElementById("questions-container");
  if (!container) return;

  container.innerHTML = "";

  if (questions.length === 0) {
    container.innerHTML = `
      <div class="text-center py-16 text-gray-400">
        <svg class="mx-auto mb-3 w-12 h-12 opacity-40" fill="none" stroke="currentColor" viewBox="0 0 24 24">
          <path stroke-linecap="round" stroke-linejoin="round" stroke-width="1.5"
            d="M9 12h6m-6 4h6m2 5H7a2 2 0 01-2-2V5a2 2 0 012-2h5.586a1 1 0 01.707.293l5.414 5.414a1 1 0 01.293.707V19a2 2 0 01-2 2z"/>
        </svg>
        <p class="text-sm">No questions yet — use the buttons on the left to add some.</p>
      </div>`;
    syncJson();
    return;
  }

  questions.forEach((q, i) => {
    const card = document.createElement("div");
    card.className = "q-card bg-white border border-gray-200 rounded-xl shadow-sm p-5 mb-4 transition-shadow hover:shadow-md";
    card.setAttribute("draggable", "true");
    card.dataset.uid = q._uid;

    card.addEventListener("dragstart", onDragStart);
    card.addEventListener("dragover",  onDragOver);
    card.addEventListener("drop",      onDrop);
    card.addEventListener("dragend",   onDragEnd);

    card.innerHTML = buildCardHTML(q, i);
    container.appendChild(card);
  });

  // re-attach live listeners
  container.querySelectorAll("[data-action]").forEach(el => {
    el.addEventListener(el.dataset.event || "input", handleAction);
  });

  syncJson();
}

function buildCardHTML(q, i) {
  const typeLabel = { Text: "Short Text", MultipleChoice: "Multiple Choice", Checkbox: "Checkboxes" }[q.questionType];
  const classOptions = [
    { v: 0, l: "Public" },
    { v: 1, l: "Internal" },
    { v: 2, l: "Confidential 🔒" },
    { v: 3, l: "Restricted 🔒🔒" },
  ].map(o => `<option value="${o.v}" ${q.dataClassification === o.v ? "selected" : ""}>${o.l}</option>`).join("");

  const optionsHTML = (q.questionType !== "Text") ? buildOptionsHTML(q) : "";

  return `
    <!-- Header row -->
    <div class="flex items-start justify-between mb-4 cursor-grab active:cursor-grabbing" title="Drag to reorder">
      <div class="flex items-center gap-2">
        <span class="inline-flex items-center justify-center w-7 h-7 rounded-full bg-dga-blue text-white text-xs font-bold">${i + 1}</span>
        <span class="text-xs font-medium text-blue-700 bg-blue-50 px-2 py-0.5 rounded-full">${typeLabel}</span>
      </div>
      <div class="flex gap-1">
        <button type="button" onclick="moveUp('${q._uid}')"
          class="p-1.5 rounded hover:bg-gray-100 text-gray-400 hover:text-gray-700 transition" title="Move up">
          ▲
        </button>
        <button type="button" onclick="moveDown('${q._uid}')"
          class="p-1.5 rounded hover:bg-gray-100 text-gray-400 hover:text-gray-700 transition" title="Move down">
          ▼
        </button>
        <button type="button" onclick="removeQuestion('${q._uid}')"
          class="p-1.5 rounded hover:bg-red-50 text-gray-400 hover:text-red-500 transition" title="Delete question">
          ✕
        </button>
      </div>
    </div>

    <!-- English question text -->
    <div class="mb-3">
      <label class="block text-xs font-semibold text-gray-500 mb-1">Question Text (EN)</label>
      <input type="text" placeholder="Enter question in English…"
        value="${escHtml(q.questionText)}"
        class="w-full border border-gray-300 rounded-lg px-3 py-2 text-sm focus:outline-none focus:ring-2 focus:ring-dga-blue/40 focus:border-dga-blue"
        data-action="syncField" data-uid="${q._uid}" data-field="questionText" data-event="input">
    </div>

    <!-- Arabic question text -->
    <div class="mb-3">
      <label class="block text-xs font-semibold text-gray-500 mb-1">نص السؤال (AR)</label>
      <input type="text" dir="rtl" placeholder="أدخل السؤال بالعربية…"
        value="${escHtml(q.questionTextAR)}"
        class="w-full border border-gray-300 rounded-lg px-3 py-2 text-sm font-cairo focus:outline-none focus:ring-2 focus:ring-dga-blue/40 focus:border-dga-blue"
        data-action="syncField" data-uid="${q._uid}" data-field="questionTextAR" data-event="input">
    </div>

    ${optionsHTML}

    <!-- Footer: Required toggle + Classification -->
    <div class="flex flex-wrap items-center justify-between mt-4 pt-4 border-t border-gray-100 gap-3">
      <label class="flex items-center gap-2 cursor-pointer select-none text-sm text-gray-600">
        <div class="relative">
          <input type="checkbox" class="sr-only peer" ${q.isRequired ? "checked" : ""}
            data-action="syncFieldCheck" data-uid="${q._uid}" data-field="isRequired" data-event="change">
          <div class="w-9 h-5 bg-gray-200 rounded-full peer peer-checked:bg-dga-blue transition"></div>
          <div class="absolute left-0.5 top-0.5 w-4 h-4 bg-white rounded-full shadow transition peer-checked:translate-x-4"></div>
        </div>
        Required
      </label>
      <div class="flex items-center gap-2">
        <label class="text-xs text-gray-500 font-medium">Classification</label>
        <select class="border border-gray-300 rounded-lg px-2 py-1.5 text-xs focus:outline-none focus:ring-2 focus:ring-dga-blue/40"
          data-action="syncFieldSelect" data-uid="${q._uid}" data-field="dataClassification" data-event="change">
          ${classOptions}
        </select>
      </div>
    </div>
  `;
}

function buildOptionsHTML(q) {
  const rows = q.options.map((opt, idx) => `
    <div class="flex gap-2 mb-2 items-start" data-opt-idx="${idx}">
      <div class="flex-1 flex gap-2">
        <input type="text" placeholder="Option (EN)" value="${escHtml(opt.textEN)}"
          class="flex-1 border border-gray-200 rounded-lg px-3 py-1.5 text-sm focus:outline-none focus:ring-1 focus:ring-dga-blue/40"
          data-action="syncOption" data-uid="${q._uid}" data-idx="${idx}" data-field="textEN" data-event="input">
        <input type="text" dir="rtl" placeholder="الخيار (AR)" value="${escHtml(opt.textAR)}"
          class="flex-1 border border-gray-200 rounded-lg px-3 py-1.5 text-sm font-cairo focus:outline-none focus:ring-1 focus:ring-dga-blue/40"
          data-action="syncOption" data-uid="${q._uid}" data-idx="${idx}" data-field="textAR" data-event="input">
      </div>
      <button type="button" onclick="removeOption('${q._uid}', ${idx})"
        class="mt-1.5 text-gray-300 hover:text-red-400 transition text-sm" title="Remove option">✕</button>
    </div>
  `).join("");

  return `
    <div class="mt-3 mb-2">
      <label class="block text-xs font-semibold text-gray-500 mb-2">Options</label>
      <div id="opts-${q._uid}">${rows}</div>
      <button type="button" onclick="addOption('${q._uid}')"
        class="mt-1 flex items-center gap-1 text-xs text-dga-blue hover:underline font-medium">
        <span class="text-base leading-none">+</span> Add Option
      </button>
    </div>
  `;
}

// ── Generic delegated event handler ────────────────────────
function handleAction(e) {
  const el = e.currentTarget;
  const action = el.dataset.action;
  const uid    = el.dataset.uid;
  const field  = el.dataset.field;
  const idx    = el.dataset.idx !== undefined ? parseInt(el.dataset.idx, 10) : null;

  if (action === "syncField")       syncField(uid, field, el.value);
  if (action === "syncFieldCheck")  syncField(uid, field, el.checked);
  if (action === "syncFieldSelect") syncField(uid, field, el.value);
  if (action === "syncOption")      syncOption(uid, idx, field, el.value);

  syncJson();
}

// ── JSON hidden-input serialization ────────────────────────
function syncJson() {
  const el = document.getElementById("QuestionsJson");
  if (!el) return;
  // Strip internal _uid before sending
  const payload = questions.map(({ _uid, ...rest }) => rest);
  el.value = JSON.stringify(payload);
}

// ── Form submit guard ───────────────────────────────────────
function onSubmit(e) {
  syncJson();
  if (questions.length === 0) {
    e.preventDefault();
    showToast("Please add at least one question before saving.", "error");
    return false;
  }
  const invalid = questions.find(q => !q.questionText.trim());
  if (invalid) {
    e.preventDefault();
    showToast("All questions must have an English text.", "error");
    return false;
  }
}

// ── Drag-and-drop reorder ───────────────────────────────────
function onDragStart(e) {
  dragSrcIndex = [...e.currentTarget.parentNode.children].indexOf(e.currentTarget);
  e.dataTransfer.effectAllowed = "move";
  e.currentTarget.classList.add("opacity-50", "ring-2", "ring-dga-blue");
}

function onDragOver(e) {
  e.preventDefault();
  e.dataTransfer.dropEffect = "move";
  e.currentTarget.classList.add("border-dga-blue");
}

function onDrop(e) {
  e.preventDefault();
  const targetIndex = [...e.currentTarget.parentNode.children].indexOf(e.currentTarget);
  if (dragSrcIndex === null || dragSrcIndex === targetIndex) return;
  const [moved] = questions.splice(dragSrcIndex, 1);
  questions.splice(targetIndex, 0, moved);
  reorder();
  renderAll();
  dragSrcIndex = null;
}

function onDragEnd(e) {
  e.currentTarget.classList.remove("opacity-50", "ring-2", "ring-dga-blue");
  document.querySelectorAll(".q-card").forEach(c => c.classList.remove("border-dga-blue"));
}

// ── Toast notification ──────────────────────────────────────
function showToast(message, type = "info") {
  const existing = document.getElementById("fb-toast");
  if (existing) existing.remove();

  const colors = { info: "bg-blue-600", error: "bg-red-600", success: "bg-green-600" };
  const toast = document.createElement("div");
  toast.id = "fb-toast";
  toast.className = `fixed bottom-6 right-6 z-50 ${colors[type] || colors.info} text-white px-5 py-3 rounded-xl shadow-lg text-sm font-medium transition-opacity duration-300`;
  toast.textContent = message;
  document.body.appendChild(toast);
  setTimeout(() => { toast.style.opacity = "0"; setTimeout(() => toast.remove(), 300); }, 3500);
}

// ── Utility ─────────────────────────────────────────────────
function escHtml(str) {
  return String(str || "")
    .replace(/&/g, "&amp;")
    .replace(/</g, "&lt;")
    .replace(/>/g, "&gt;")
    .replace(/"/g, "&quot;");
}
