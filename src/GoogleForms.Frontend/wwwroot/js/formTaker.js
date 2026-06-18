/* =====================================================
   DGA Forms — Form Taker client-side validation
   ===================================================== */
"use strict";

document.addEventListener("DOMContentLoaded", () => {
  const form = document.getElementById("form-taker");
  if (!form) return;

  form.addEventListener("submit", e => {
    let valid = true;

    // Clear previous errors
    form.querySelectorAll(".val-msg").forEach(el => el.classList.add("hidden"));
    form.querySelectorAll("textarea, input[type=radio], input[type=checkbox]")
        .forEach(el => el.classList.remove("border-red-400"));

    // Find each question block
    form.querySelectorAll("div.bg-white.rounded-xl").forEach(block => {
      const reqInput  = block.querySelector("[required]");
      const textArea  = block.querySelector("textarea[required]");
      const radios    = block.querySelectorAll("input[type=radio][required]");
      const valMsg    = block.querySelector(".val-msg");

      if (textArea) {
        if (!textArea.value.trim()) {
          textArea.classList.add("border-red-400");
          valMsg?.classList.remove("hidden");
          valid = false;
        }
      } else if (radios.length > 0) {
        const checked = [...radios].some(r => r.checked);
        if (!checked) {
          valMsg?.classList.remove("hidden");
          valid = false;
        }
      }
    });

    if (!valid) e.preventDefault();
  });

  // Remove error styling on interaction
  form.querySelectorAll("textarea, input").forEach(el => {
    el.addEventListener("input",  () => clearError(el));
    el.addEventListener("change", () => clearError(el));
  });

  function clearError(el) {
    const block = el.closest("div.bg-white.rounded-xl");
    if (!block) return;
    block.querySelectorAll(".val-msg").forEach(m => m.classList.add("hidden"));
    el.classList.remove("border-red-400");
  }
});
