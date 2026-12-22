const apiUrl = "https://localhost:7232/api/ToDoList?completed=true";

async function loadHistory() {
  const status = document.getElementById("historyStatus");
  const list = document.getElementById("historyList");

  status.textContent = "Ładowanie...";
  list.innerHTML = "";

  try {
    const response = await fetch(apiUrl);

    if (!response.ok) {
      status.textContent = `Błąd pobierania danych (HTTP ${response.status}).`;
      return;
    }

    const tasks = await response.json();

    if (tasks.length === 0) {
      status.textContent = "Brak zrobionych zadań w historii.";
      return;
    }

    status.textContent = `Znaleziono zrobionych zadań: ${tasks.length}`;

    tasks.forEach((task) => {
      const li = document.createElement("li");

      let priorityText = "Brak priorytetu";
      if (task.priority === 1) priorityText = "Niski";
      else if (task.priority === 2) priorityText = "Średni";
      else if (task.priority === 3) priorityText = "Wysoki";

      li.textContent = `${task.nazwa} (Priorytet: ${priorityText})`;
      list.appendChild(li);
    });
  } catch (error) {
    status.textContent = "Nie udało się połączyć z API.";
    console.error(error);
  }
}