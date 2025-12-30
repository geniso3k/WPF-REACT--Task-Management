import { useEffect, useState } from "react";
import AjouterTache from "./Components/AjouterTache";
import TouteTaches from "./Components/TouteTaches";

function App() {

  const [tasks, setTasks] = useState([]);
  function demander(type, texte = null) {
  window.chrome.webview.postMessage({
    Type: type,
    Texte: texte
  });
}

useEffect(() => {
  demander("LoadTasks");

  const event = (event) => {
    const message = event.data;

    switch (message.Type) {
      case "LoadTasks":
        setTasks(message.Texte);
        break;

      case "ERROR":
        alert(message.Texte);
        break;
    }

  };

  window.chrome.webview.addEventListener("message", event);

  return () => {
    window.chrome.webview.removeEventListener("message", event);
  }

}, []);




  return (
    <div style={{ padding: 40 }}>
      <h1>React UI</h1>
      <AjouterTache demander={demander} />
      <TouteTaches tasks = {tasks} demander = {demander}/>

    </div>
  );
}

export default App;
