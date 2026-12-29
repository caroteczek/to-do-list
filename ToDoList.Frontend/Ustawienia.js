const baseApiUrl = "https://localhost:7232/api/ToDoList";

async function fetchTasks(hideCompleted) {
  // Jeśli ukrywamy zrobione (true), pobieramy completed=false; w przeciwnym razie completed=true
  const completedParam = !hideCompleted;
  const url = `${baseApiUrl}?completed=${completedParam}`;

  try {
    const response = await fetch(url);
    if (!response.ok) {
      throw new Error(`Błąd HTTP: ${response.status}`);
    }

    const tasks = await response.json();
    console.log("Pobrane zadania:", tasks);
    renderTasks(tasks);
  } catch (error) {
    console.error("Nie udało się pobrać zadań z API:", error);
  }
}

function renderTasks(tasks) {
  const listEl = document.getElementById("todo-list");
  if (!listEl) return;

  listEl.innerHTML = "";
  tasks.forEach((task) => {
    const li = document.createElement("li");
    li.textContent = task.title ?? task.name ?? JSON.stringify(task);
    listEl.appendChild(li);
  });
}

function loadSettings() {
  const hideCompletedInput = document.getElementById("completed-tasks");
  if (!hideCompletedInput) return false;

  const savedValue = localStorage.getItem("hideCompletedTasks");
  if (savedValue !== null) {
    hideCompletedInput.checked = savedValue === "true";
  }

  return hideCompletedInput.checked;
}

document.addEventListener("DOMContentLoaded", () => {
  const hideCompletedInput = document.getElementById("completed-tasks");
  if (!hideCompletedInput) return;

  const initialHideCompleted = loadSettings();
  fetchTasks(initialHideCompleted);

  hideCompletedInput.addEventListener("change", () => {
    const isChecked = hideCompletedInput.checked;
    localStorage.setItem("hideCompletedTasks", String(isChecked));
    fetchTasks(isChecked);
  });
});
