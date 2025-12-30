export default function AjouterTache({demander}) {
    function toucheClick(){
        const texte = document.getElementById("task").value;
        demander("addTasks", texte);
    }
  return (
    <div>
      <input id="task" placeholder="Nouvelle tâche" />
      <button onClick={toucheClick}>Ajouter</button>
    </div>
  );
}
